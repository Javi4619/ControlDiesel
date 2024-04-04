using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDiesel.APP.Models
{
    public class TankInformation
    {
        public int Tankid { get; set; }
        public DateTime? Tankdate { get; set; }
        public decimal? Tankload { get; set; }
        public decimal? Tankcoun { get; set; }
        public string Tankcomm { get; set; }
        public decimal? Tankbala { get; set; }
    }
}
