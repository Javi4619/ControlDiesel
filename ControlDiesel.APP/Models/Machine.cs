using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDiesel.APP.Models
{
    public class Machine
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal? Counter { get; set; }
        public string? CounterX { get; set; }
        public int? TypeId { get; set; }
        public string? TypeName { get; set; }
        public int? LastOperatorId { get; set; }
        public string? LastOperatorName { get; set; }
        public int? ContId { get; set; }
        public string? ContName { get; set; }
        public decimal? Balance { get; set; }
        public OpRecordsOfLoad LastRegister { get; set; }
    }
}
