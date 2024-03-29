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
            var operations = await _context.OpRecordsOfLoads.AsNoTracking().OrderByDescending(o => o.Recid).ToListAsync();
            var lastRegister = operations.Where(w => w.Machid == data.Machid).FirstOrDefault();
            int pk = 0;
            pk = operations.Count > 0 ? operations.First().Recid + 1 : 1;

            var item = new OpRecordsOfLoad
            {
                Recid = pk,
                Recdate = data.Date,
                Typeid = data.Typeid,
                Typename = data.TypeName,
                Operid = data.OperatorId,
                Opername = data.OperatorName,
                Machid = data.Machid,
                Machname = data.Machname,
                Recload = data.Liters,
                Reccoold = lastRegister != null? lastRegister.Reccount : 0,
                Reccount = data.CurrentCount,
                Recuom = data.MeasureUnit,
                Reccolit = data.CountLiters,
                Reccheck = data.CountLiters,
                Tankstol = data.AfterCount,
            };

            item.Reccolol = item.Reccolit - item.Recload;
            item.Reccount = item.Reccoold + item.Recload;
            item.Recdiffe = item.Reccheck - item.Reccolit;
            item.Recperf = (item.Reccount - item.Reccoold) / item.Recload;
            item.Tankstat = item.Tankstol - item.Recload;

            var add = _context.OpRecordsOfLoads.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(PostData), new { id = item.Recid }, item);
        }
    }
}
