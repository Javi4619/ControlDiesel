using ControlDiesel.API.Data;
using ControlDiesel.API.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        [HttpGet]
        public async Task<IActionResult> GetData()
        {
            List<MachineViewModel> list = new List<MachineViewModel>();

            var lastLoadTank = await _context.OpTankInformations.AsNoTracking().OrderByDescending(o=>o.Tankid).FirstOrDefaultAsync();

            var operators = await _context.MdOperators
                .AsNoTracking()
                .Select(s=>new OperatorViewModel { Id= s.Operid, Name = $"{s.Opername.Trim()} {s.Oplastna.Trim()} {s.Opselast.Trim()}"})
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

            var operations = await _context.OpRecordsOfLoads.AsNoTracking().Where(w=>w.IsMainTank == true).OrderByDescending(o => o.Recdate).FirstOrDefaultAsync();
           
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
                item.LastOperatorName = operators.Where(w=>w.Id == item.LastOperatorId).Select(s=>s.Name.Trim()).FirstOrDefault();
                item.TypeName = machineTypes.Where(w=>w.Typeid == item.TypeId).Select(s=>s.Typename.Trim()).FirstOrDefault();
                item.ContName = machineControlType.Where(w=>w.Contid == item.ContId).Select(s=>s.Conname.Trim()).FirstOrDefault();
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

			var lastLoadMainTank = await _context.OpTankInformations.AsNoTracking().OrderByDescending(o => o.Tankid).FirstOrDefaultAsync();
            var lastLoadSecondaryTank = machines.Where(w => w.Contid == 3).FirstOrDefault();

			var operators = await _context.MdOperators
				.AsNoTracking()
				.Select(s => new OperatorViewModel { Id = s.Operid, Name = $"{s.Opername.Trim()} {s.Oplastna.Trim()} {s.Opselast.Trim()}" })
				.ToListAsync();

			var machineTypes = await _context.MdMachineTypes
				.AsNoTracking()
				.ToListAsync();

			var machineControlType = await _context.MdMachineControlTypes
				.AsNoTracking()
				.ToListAsync();

			

			var operations = await _context.OpRecordsOfLoads.AsNoTracking().OrderByDescending(o => o.Recdate).FirstOrDefaultAsync();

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
	}
}
