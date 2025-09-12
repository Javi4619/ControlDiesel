using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDiesel.APP.Models
{
    public class MachineType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        
    }

    public class PerfDto
    {
        public decimal? PerformancePerLiter { get; set; }
    }

}
