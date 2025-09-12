using ControlDiesel.API.Data;
using ControlDiesel.API.Models;
using ControlDiesel.API.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ControlDiesel.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OperationController : ControllerBase
    {
        private readonly ILogger<OperationController> _logger;
        private readonly ControlDieselContext _context;

        // Ajusta estos valores si tu ContId para tanques cambia
        private const int CONTID_TANQUE_SECUNDARIO = 2;
        private const int CONTID_TANQUE_MOVIL = 3;

        public OperationController(ILogger<OperationController> logger, ControlDieselContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PostData(OperationViewModel data)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Validaciones mínimas
                if (data is null) return BadRequest("Payload inválido.");
                if (data.Machid is null || data.Machid <= 0) return BadRequest("La maquinaria seleccionada no es válida.");
                if (data.OperatorId is null || data.OperatorId <= 0) return BadRequest("El operador seleccionado no es válido.");
                if (data.TankId is < 1 or > 3) return BadRequest("TankId inválido. Debe ser 1=Principal, 2=Secundario, 3=Móvil.");

                var machine = await _context.MdMachines
                    .FirstOrDefaultAsync(f => f.Machid == data.Machid);

                if (machine == null)
                    return BadRequest("La maquinaria seleccionada no existe.");

                // Info de tanques
                var tankInformation = await _context.OpTankInformations
                    .AsNoTracking()
                    .OrderByDescending(o => o.Tankid)
                    .FirstOrDefaultAsync();

                var tankSecondary = await _context.MdMachines
                    .FirstOrDefaultAsync(w => w.Contid == CONTID_TANQUE_SECUNDARIO);

                var tankMobile = await _context.MdMachines
                    .FirstOrDefaultAsync(w => w.Contid == CONTID_TANQUE_MOVIL);

                if (data.TankId == 1 && tankInformation == null)
                    return BadRequest("No existe información de carga del tanque principal.");

                // Último registro del MISMO tanque
                var lastRegister = await _context.OpRecordsOfLoads
                    .AsNoTracking()
                    .Where(w => w.TankId == data.TankId)
                    .OrderByDescending(o => o.Recid)
                    .FirstOrDefaultAsync();

                // Siguiente PK (si la tabla no es identidad)
                var lastPk = await _context.OpRecordsOfLoads
                    .Select(o => (int?)o.Recid)
                    .MaxAsync() ?? 0;
                var pk = lastPk + 1;

                // Fecha/hora CDMX (maneja DST)
                var tz = TimeZoneInfo.FindSystemTimeZoneById("America/Mexico_City");
                DateTime recDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);

                // Balance del tanque antes (TANKSTOL)
                decimal tanksTol = data.TankId switch
                {
                    1 => tankInformation!.Tankbala.GetValueOrDefault(),
                    2 => tankSecondary?.Balance.GetValueOrDefault() ?? 0m,
                    3 => tankMobile?.Balance.GetValueOrDefault() ?? 0m,
                    _ => 0m
                };

                // RECCOOLD (contador anterior mostrado en el registro)
                decimal reccoold = (data.TankId == 1 && machine.Contid == CONTID_TANQUE_MOVIL)
                    ? (lastRegister?.Reccount ?? machine.Counter.GetValueOrDefault())
                    : machine.Counter.GetValueOrDefault();

                // Armar el registro
                var item = new OpRecordsOfLoad
                {
                    
                    Recdate = recDate,
                    Typeid = data.Typeid,
                    Typename = data.TypeName,
                    Operid = data.OperatorId,
                    Opername = data.OperatorName,
                    Machid = data.Machid,
                    Machname = data.Machname,
                    Recload = data.Liters,         // litros cargados
                    Reccoold = reccoold,            // contador anterior
                    Reccount = data.CurrentCount,   // contador actual
                    Recuom = data.MeasureUnit,    // unidad de medida
                    Reccolit = data.CountLiters,    // valor actual cuenta-litros
                    Tankstol = tanksTol,            // litros en tanque antes
                    Tankstat = null,                // se calcula abajo
                    TankId = data.TankId          // <- requiere propiedad en entidad
                };

                // RECCOLOL (contador litros previo) y RECCHECK (esperado tras carga)
                if (lastRegister != null)
                {
                    item.Reccolol = lastRegister.Reccolit;
                    item.Reccheck = lastRegister.Reccolit.GetValueOrDefault() + item.Recload.GetValueOrDefault();
                }
                else
                {
                    item.Reccolol = 0m;
                    item.Reccheck = item.Recload;
                }

                // Diferencia (absoluta)
                item.Recdiffe = Math.Abs(item.Reccheck.GetValueOrDefault() - item.Reccolit.GetValueOrDefault());

                // --- RECPERF (Rendimiento x litro) ---
                // 1) Si la app manda PerformancePerLiter, úsalo (validando > 0).
                // 2) Si no, calcula con la lógica existente (fallback), redondeando a 4 decimales.
                if (data.PerformancePerLiter.HasValue)
                {
                    if (data.PerformancePerLiter.Value <= 0m)
                        return BadRequest("PerformancePerLiter debe ser > 0.");

                    item.Recperf = Math.Round(data.PerformancePerLiter.Value, 4, MidpointRounding.AwayFromZero);
                }
                else
                {
                    if (string.Equals(item.Recuom, "Kilómetros", StringComparison.OrdinalIgnoreCase))
                    {
                        var divisor = item.Recload.GetValueOrDefault();
                        var perf = divisor > 0m
                            ? (item.Reccount.GetValueOrDefault() - machine.Counter.GetValueOrDefault()) / divisor
                            : 0m;

                        item.Recperf = Math.Round(perf, 4, MidpointRounding.AwayFromZero);
                    }
                    else if (string.Equals(item.Recuom, "Litros", StringComparison.OrdinalIgnoreCase))
                    {
                        item.Recperf = 0m;
                    }
                    else
                    {
                        var dividend = item.Reccount.GetValueOrDefault() - machine.Counter.GetValueOrDefault();
                        var perf = dividend > 0m
                            ? item.Recload.GetValueOrDefault() / dividend
                            : 0m;

                        item.Recperf = Math.Round(perf, 4, MidpointRounding.AwayFromZero);
                    }
                }

                // TANKSTAT (después de consumir)
                item.Tankstat = item.Tankstol.GetValueOrDefault() - item.Recload.GetValueOrDefault();

                // Guardar registro
                _context.OpRecordsOfLoads.Add(item);

                // Actualizar maquinaria consumidora
                if (machine.Contid == CONTID_TANQUE_MOVIL)
                {
                    // según tu regla, el "tanque móvil" acumula balance con lo cargado
                    machine.Balance = machine.Balance.GetValueOrDefault() + item.Recload.GetValueOrDefault();
                }
                machine.Lastoper = item.Operid;
                machine.Counter = data.CurrentCount;
                _context.MdMachines.Update(machine);

                // Actualizar tanque origen
                if (data.TankId == 1)
                {
                    tankInformation!.Tankbala = tankInformation.Tankbala.GetValueOrDefault() - item.Recload.GetValueOrDefault();
                    _context.OpTankInformations.Update(tankInformation);
                }
                else if (data.TankId == 2)
                {
                    if (tankSecondary == null) return BadRequest("No se encontró la máquina/tanque secundario.");
                    tankSecondary.Balance = tankSecondary.Balance.GetValueOrDefault() - item.Recload.GetValueOrDefault();
                    tankSecondary.Counter = tankSecondary.Counter.GetValueOrDefault() + item.Recload.GetValueOrDefault();
                    _context.MdMachines.Update(tankSecondary);
                }
                else if (data.TankId == 3)
                {
                    if (tankMobile == null) return BadRequest("No se encontró la máquina/tanque móvil.");
                    tankMobile.Balance = tankMobile.Balance.GetValueOrDefault() - item.Recload.GetValueOrDefault();
                    tankMobile.Counter = tankMobile.Counter.GetValueOrDefault() + item.Recload.GetValueOrDefault();
                    _context.MdMachines.Update(tankMobile);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return CreatedAtAction(nameof(PostData), new { id = item.Recid }, item);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(ex);
            }
        }

    }
}
