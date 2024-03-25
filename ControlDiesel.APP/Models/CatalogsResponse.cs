using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDiesel.APP.Models
{
    public class CatalogsResponse
    {
        public List<Operator> Operators { get; set; }
        public List<Machine> Machines { get; set; }
    }
}
