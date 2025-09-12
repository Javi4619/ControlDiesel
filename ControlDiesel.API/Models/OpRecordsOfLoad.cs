using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;

namespace ControlDiesel.API.Models;

[Table("OP_RecordsOfLoad")]
public partial class OpRecordsOfLoad
{
    /// <summary>Record ID</summary>
    [Key]
    [Column("RECID")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // 👈 IMPORTANTE
    public int Recid { get; set; }

    /// <summary>Record date time</summary>
    [Column("RECDATE", TypeName = "datetime")]
    public DateTime? Recdate { get; set; }

    /// <summary>Machine Type ID</summary>
    [Column("TYPEID")]
    public int? Typeid { get; set; }

    /// <summary>Machine Type Name</summary>
    [Column("TYPENAME")]
    [StringLength(30)]
    public string? Typename { get; set; }

    /// <summary>Operator ID</summary>
    [Column("OPERID")]
    public int? Operid { get; set; }

    /// <summary>Operator Name</summary>
    [Column("OPERNAME")]
    [StringLength(90)]
    public string? Opername { get; set; }

    /// <summary>Machine ID</summary>
    [Column("MACHID")]
    public int? Machid { get; set; }

    /// <summary>Machine Name</summary>
    [Column("MACHNAME")]
    [StringLength(30)]
    public string? Machname { get; set; }

    /// <summary>Record Load Quantity</summary>
    [Column("RECLOAD", TypeName = "decimal(18, 2)")]
    public decimal? Recload { get; set; }

    /// <summary>Record old counter</summary>
    [Column("RECCOOLD", TypeName = "decimal(18, 2)")]
    public decimal? Reccoold { get; set; }

    /// <summary>Record counter</summary>
    [Column("RECCOUNT", TypeName = "decimal(18, 2)")]
    public decimal? Reccount { get; set; }

    /// <summary>Record unit of measure</summary>
    [Column("RECUOM")]
    [StringLength(10)]
    public string? Recuom { get; set; }

    /// <summary>Record old counter of liters</summary>
    [Column("RECCOLOL", TypeName = "decimal(18, 2)")]
    public decimal? Reccolol { get; set; }

    /// <summary>Record counter of liters</summary>
    [Column("RECCOLIT", TypeName = "decimal(18, 2)")]
    public decimal? Reccolit { get; set; }

    /// <summary>Record check or validation</summary>
    [Column("RECCHECK", TypeName = "decimal(18, 2)")]
    public decimal? Reccheck { get; set; }

    /// <summary>Record difference</summary>
    [Column("RECDIFFE", TypeName = "decimal(18, 2)")]
    public decimal? Recdiffe { get; set; }

    /// <summary>Record performance</summary>
    [Column("RECPERF", TypeName = "decimal(18, 2)")]
    public decimal? Recperf { get; set; }

    /// <summary>Tank status (old)</summary>
    [Column("TANKSTOL", TypeName = "decimal(18,  2)")]
    public decimal? Tankstol { get; set; }

    /// <summary>Tank status (current)</summary>
    [Column("TANKSTAT", TypeName = "decimal(18, 2)")]
    public decimal? Tankstat { get; set; }

    /// <summary>Tank Foreign Key (1=Principal, 2=Secundario, 3=Móvil)</summary>
    [Column("TANKID")]
    public byte TankId { get; set; }

    [Column("ISMAINTANK")]
    public bool IsMainTank { get; set; }  // BIT NOT NULL


    // Navegación
    [ForeignKey(nameof(TankId))]
    [InverseProperty(nameof(Tank.Records))]
    public virtual Tank Tank { get; set; } = null!;
}
