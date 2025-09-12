using ControlDiesel.API.Data;
using ControlDiesel.API.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ControlDiesel.API.Models;
using System.ComponentModel.DataAnnotations;

namespace ControlDiesel.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatalogController : ControllerBase
    {
        private readonly ILogger<CatalogController> _logger;
        private readonly ControlDieselContext _context;

        public CatalogController(ILogger<CatalogController> logger, ControlDieselContext context)
        {
            _logger = logger;
            _context = context;
        }

        // ============================
        // EXISTENTES (compatibilidad)
        // ============================

        [HttpGet]
        public async Task<IActionResult> GetData()
        {
            List<MachineViewModel> list = new List<MachineViewModel>();

            var lastLoadTank = await _context.OpTankInformations
                .AsNoTracking()
                .OrderByDescending(o => o.Tankid)
                .FirstOrDefaultAsync();

            var operators = await _context.MdOperators
                .AsNoTracking()
                .Select(s => new OperatorViewModel
                {
                    Id = s.Operid,
                    Name = $"{s.Opername.Trim()} {s.Oplastna.Trim()} {s.Opselast.Trim()} - {s.NickName.Trim()}"
                })
                .ToListAsync();

            var machineTypes = await _context.MdMachineTypes
                .AsNoTracking()
                .ToListAsync();

            var machineControlType = await _context.MdMachineControlTypes
                .AsNoTracking()
                .ToListAsync();

            var machines = await _context.MdMachines
                .AsNoTracking()
                .ToListAsync();

            var operations = await _context.OpRecordsOfLoads
                .AsNoTracking()
                .Where(w => w.TankId == (byte)TankType.Principal)
                .OrderByDescending(o => o.Recdate)
                .FirstOrDefaultAsync();

            machines.ForEach(f =>
            {
                var item = new MachineViewModel()
                {
                    Id = f.Machid,
                    ContId = f.Contid,
                    Name = f.Machname?.Trim(),
                    Counter = f.Counter.GetValueOrDefault(),
                    CounterX = f.Counterx?.Trim(),
                    TypeId = f.Typeid,
                    LastOperatorId = f.Lastoper,
                    Balance = f.Balance.GetValueOrDefault(),
                };
                item.LastOperatorName = operators.Where(w => w.Id == item.LastOperatorId).Select(s => s.Name.Trim()).FirstOrDefault();
                item.TypeName = machineTypes.Where(w => w.Typeid == item.TypeId).Select(s => s.Typename.Trim()).FirstOrDefault();
                item.ContName = machineControlType.Where(w => w.Contid == item.ContId).Select(s => s.Conname.Trim()).FirstOrDefault();
                item.LastRegister = operations;
                list.Add(item);
            });

            return Ok(new { operators, machines = list, tankInformation = lastLoadTank });
        }

        [HttpGet("GetDatabyMachine")]
        public async Task<IActionResult> GetDatabyMachine(int id)
        {
            List<MachineViewModel> list = new List<MachineViewModel>();

            var machines = await _context.MdMachines
                .AsNoTracking()
                .ToListAsync();

            var lastLoadMainTank = await _context.OpTankInformations
                .AsNoTracking()
                .OrderByDescending(o => o.Tankid)
                .FirstOrDefaultAsync();

            var lastLoadSecondaryTank = machines.Where(w => w.Contid == 3).FirstOrDefault();

            var operators = await _context.MdOperators
                .AsNoTracking()
                .Select(s => new OperatorViewModel
                {
                    Id = s.Operid,
                    Name = $"{s.Opername.Trim()} {s.Oplastna.Trim()} {s.Opselast.Trim()}"
                })
                .ToListAsync();

            var machineTypes = await _context.MdMachineTypes
                .AsNoTracking()
                .ToListAsync();

            var machineControlType = await _context.MdMachineControlTypes
                .AsNoTracking()
                .ToListAsync();

            var operations = await _context.OpRecordsOfLoads
                .AsNoTracking()
                .OrderByDescending(o => o.Recdate)
                .FirstOrDefaultAsync();

            machines.ForEach(f =>
            {
                var item = new MachineViewModel()
                {
                    Id = f.Machid,
                    ContId = f.Contid,
                    Name = f.Machname?.Trim(),
                    Counter = f.Counter.GetValueOrDefault(),
                    CounterX = f.Counterx?.Trim(),
                    TypeId = f.Typeid,
                    LastOperatorId = f.Lastoper,
                    Balance = f.Balance.GetValueOrDefault(),
                };
                item.LastOperatorName = operators.Where(w => w.Id == item.LastOperatorId).Select(s => s.Name.Trim()).FirstOrDefault();
                item.TypeName = machineTypes.Where(w => w.Typeid == item.TypeId).Select(s => s.Typename.Trim()).FirstOrDefault();
                item.ContName = machineControlType.Where(w => w.Contid == item.ContId).Select(s => s.Conname.Trim()).FirstOrDefault();
                item.LastRegister = operations;
                list.Add(item);
            });

            return Ok(new { operators, machines = list, tankInformation = lastLoadMainTank });
        }

        // ===================================
        // NUEVOS (para selects dependientes)
        // ===================================

        // DTOs ligeros para respuestas
        public record MachineTypeDto(
            [property: Required] int Id,
            [property: Required] string Name
        );

        public record MachineLiteDto(
            [property: Required] int Id,
            string? Name,
            int? TypeId,
            string? TypeName,
            int? ContId,
            string? ContName,
            decimal? Counter,
            decimal? Balance
        );

        // GET api/Catalog/machine-types
        [HttpGet("machine-types")]
        public async Task<ActionResult<IEnumerable<MachineTypeDto>>> GetMachineTypes()
        {
            var types = await _context.MdMachineTypes
                .AsNoTracking()
                .OrderBy(x => x.Typename)
                .Select(x => new MachineTypeDto(
                    x.Typeid,                         // Id
                    (x.Typename ?? string.Empty).Trim() // Name
                ))
                .ToListAsync();

            return Ok(types);
        }

        // GET api/Catalog/machines?typeId=#
        [HttpGet("machines")]
        // GET api/Catalog/machines?typeId=#  
        public async Task<ActionResult<IEnumerable<MachineLiteDto>>> GetMachines([FromQuery] int? typeId)
        {
            var query =
                from m in _context.MdMachines.AsNoTracking()
                join t in _context.MdMachineTypes.AsNoTracking()
                    on m.Typeid equals t.Typeid into mt
                from t in mt.DefaultIfEmpty() // LEFT JOIN a tipos
                join c in _context.MdMachineControlTypes.AsNoTracking()
                    on m.Contid equals c.Contid into mc
                from c in mc.DefaultIfEmpty() // LEFT JOIN a controles
                where !typeId.HasValue || m.Typeid == typeId
                orderby m.Machname
                select new MachineLiteDto(
                    m.Machid,                                       // Id
                    m.Machname,                                     // Name
                    m.Typeid,                                       // TypeId
                    t != null ? (t.Typename ?? "").Trim() : null,   // TypeName
                    m.Contid,                                       // ContId
                    c != null ? (c.Conname ?? "").Trim() : null,    // ContName
                    m.Counter,                                      // Counter
                    m.Balance                                       // Balance
                );

            var list = await query.ToListAsync();
            return Ok(list);
        }

    }
}
