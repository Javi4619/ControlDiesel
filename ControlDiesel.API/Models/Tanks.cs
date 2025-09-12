using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace ControlDiesel.API.Models
{
    [Table("Tanks")]
    public partial class Tank
    {
        [Key]
        [Column("TankID")]
        public byte TankId { get; set; }

        [Column("TankName")]
        [StringLength(50)]
        public string TankName { get; set; } = null!;

        [InverseProperty(nameof(OpRecordsOfLoad.Tank))]
        public virtual ICollection<OpRecordsOfLoad> Records { get; set; } = new List<OpRecordsOfLoad>();
    }
}
