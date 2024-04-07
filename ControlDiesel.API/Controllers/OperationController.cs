using ControlDiesel.API.Data;
using ControlDiesel.API.Models;
using ControlDiesel.API.ViewModels;
using Microsoft.AspNetCore.Http;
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

        public OperationController(ILogger<OperationController> logger, ControlDieselContext context)
        {
            _logger = logger;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> PostData(OperationViewModel data)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var operations = await _context.OpRecordsOfLoads.AsNoTracking().OrderByDescending(o => o.Recid).ToListAsync();
                var tankInformation = await _context.OpTankInformations.AsNoTracking().OrderByDescending(o => o.Tankid).FirstOrDefaultAsync();
                var machine = await _context.MdMachines.Where(f => f.Machid == data.Machid).FirstOrDefaultAsync();

                if (tankInformation == null)
                    return BadRequest("No existe información de carga");

                if (machine == null)
                {
                    return BadRequest("La maquinaria seleccionada no existe");
                }

                var lastRegister = operations.FirstOrDefault();
                int pk = 0;
                pk = operations.Count > 0 ? operations.First().Recid + 1 : 1;

                // Obtener la zona horaria de GMT-6 (UTC-6)
                TimeZoneInfo tz = TimeZoneInfo.CreateCustomTimeZone("GMT-6", new TimeSpan(-6, 0, 0), "GMT-6", "GMT-6");
                DateTime horaCiudadDeMexico = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);

                var item = new OpRecordsOfLoad
                {
                    Recid = pk,
                    Recdate = horaCiudadDeMexico,
                    Typeid = data.Typeid,
                    Typename = data.TypeName,
                    Operid = data.OperatorId,
                    Opername = data.OperatorName,
                    Machid = data.Machid,
                    Machname = data.Machname,
                    Recload = data.Liters,
                    Reccoold = machine.Counter,
                    Reccount = data.CurrentCount,
                    Recuom = data.MeasureUnit,
                    Reccolit = data.CountLiters,
                    Tankstol = tankInformation.Tankbala.Value,
                };

                item.Reccolol = lastRegister.Reccolit;
                item.Reccheck = lastRegister.Reccolit + item.Recload;

                item.Recdiffe = Math.Abs(item.Reccheck.Value - item.Reccolit.Value);
                if (item.Recuom.Equals("Kilómetros"))
                {
                    item.Recperf = (item.Reccount - machine.Counter) / item.Recload;
                }
                else
                {
                    var dividend = item.Reccount - machine.Counter;
                    if (dividend > 0) {
                        item.Recperf = item.Recload / dividend;
                    }
                    else
                    {
                        item.Recperf = 0;
                    }
                }
                
                item.Tankstat = item.Tankstol - item.Recload;

                var add = _context.OpRecordsOfLoads.Add(item);

                //Actualizamos los datos de la maquinaria
                machine.Lastoper = item.Operid;
                machine.Counter = data.CurrentCount;
                _context.MdMachines.Update(machine);

                //Actualizamos la información vigente en tanque
                tankInformation.Tankbala = tankInformation.Tankbala.Value - item.Recload.Value;
                _context.OpTankInformations.Update(tankInformation);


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
