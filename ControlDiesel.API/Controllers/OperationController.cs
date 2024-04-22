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
                var tankSecondary = await _context.MdMachines.Where(w => w.Contid.Equals(3)).FirstOrDefaultAsync();
                var machine = await _context.MdMachines.Where(f => f.Machid == data.Machid).FirstOrDefaultAsync();

                if (tankInformation == null)
                    return BadRequest("No existe información de carga");

                if (machine == null)
                {
                    return BadRequest("La maquinaria seleccionada no existe");
                }

                var lastRegister = operations.Where(w=>w.IsMainTank == data.IsMainTank).FirstOrDefault();
                int pk = 0;
                pk = operations.Count > 0 ? operations.First().Recid + 1 : 1;

                // Obtener la zona horaria de GMT-6 (UTC-6)
                TimeZoneInfo tz = TimeZoneInfo.CreateCustomTimeZone("GMT-6", new TimeSpan(-6, 0, 0), "GMT-6", "GMT-6");
                DateTime horaCiudadDeMexico = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz);

                var tanksTol = data.IsMainTank ? tankInformation.Tankbala.Value : tankSecondary.Balance.GetValueOrDefault();

                var reccoold = data.IsMainTank && machine.Contid.Equals(3) ? lastRegister.Reccount : machine.Counter;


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
                    Reccoold = reccoold,
                    Reccount = data.CurrentCount,
                    Recuom = data.MeasureUnit,
                    Reccolit = data.CountLiters,
                    Tankstol = tanksTol,
                    IsMainTank = data.IsMainTank,
                };

                if(lastRegister != null)
                {
                    item.Reccolol = lastRegister.Reccolit;
					item.Reccheck = lastRegister.Reccolit + item.Recload;
				}
                else
                {
                    item.Reccolol = 0;
					item.Reccheck = tankSecondary.Counter.GetValueOrDefault() + item.Recload;
				}
                
                item.Recdiffe = Math.Abs(item.Reccheck.Value - item.Reccolit.Value);

                if (item.Recuom.Equals("Kilómetros"))
                {
                    item.Recperf = (item.Reccount - machine.Counter) / item.Recload;
                }else if (item.Recuom.Equals("Litros"))
                {
                    item.Recperf = 0;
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
                if (machine.Contid.Equals(3))
                {
                    machine.Balance = machine.Balance.GetValueOrDefault() + item.Recload;
                }
                machine.Lastoper = item.Operid;
				machine.Counter = data.CurrentCount;
				_context.MdMachines.Update(machine);

                if (data.IsMainTank)
                {
                    //Actualizamos la información vigente en tanque
                    tankInformation.Tankbala = tankInformation.Tankbala.Value - item.Recload.Value;
                    _context.OpTankInformations.Update(tankInformation);
                }
                else
                {
                    tankSecondary.Balance = tankSecondary.Balance.Value - item.Recload.Value;
                    tankSecondary.Counter = tankSecondary.Counter.GetValueOrDefault() + item.Recload;
					_context.MdMachines.Update(tankSecondary);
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
