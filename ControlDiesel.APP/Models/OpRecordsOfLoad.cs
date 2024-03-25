using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlDiesel.APP.Models
{
    public class OpRecordsOfLoad
    {
        public int Recid { get; set; }

        public DateTime? Recdate { get; set; }

        public int? Typeid { get; set; }

        public string? Typename { get; set; }

        public int? Operid { get; set; }

        public string? Opername { get; set; }

        public int? Machid { get; set; }

        public string? Machname { get; set; }

        public decimal? Recload { get; set; }
        public decimal? Reccoold { get; set; }

        public decimal? Reccount { get; set; }

        public string? Recuom { get; set; }

        public decimal? Reccolol { get; set; }

        public decimal? Reccolit { get; set; }

        public decimal? Reccheck { get; set; }

        public decimal? Recdiffe { get; set; }

        public decimal? Recperf { get; set; }

        public decimal? Tankstol { get; set; }

        public decimal? Tankstat { get; set; }
    }
}
