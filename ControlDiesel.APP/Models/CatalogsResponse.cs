using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDiesel.APP.Models
{
    public class CatalogsResponse
    {
        public CatalogsResponse()
        {
            TankInformation = new TankInformation();
        }
        public List<Operator> Operators { get; set; }
        public List<Machine> Machines { get; set; }
        public TankInformation TankInformation { get; set; }

        public List<MachineType> MachineType { get; set; } 
    }
}
