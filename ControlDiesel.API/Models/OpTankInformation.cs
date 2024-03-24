using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ControlDiesel.API.Models;

[Table("OP_TankInformation")]
public partial class OpTankInformation
{
    /// <summary>
    /// Tank record ID
    /// </summary>
    [Key]
    [Column("TANKID")]
    public int Tankid { get; set; }

    /// <summary>
    /// Tank load date
    /// </summary>
    [Column("TANKDATE", TypeName = "datetime")]
    public DateTime? Tankdate { get; set; }

    /// <summary>
    /// Tank loaded quantity
    /// </summary>
    [Column("TANKLOAD", TypeName = "decimal(18, 2)")]
    public decimal? Tankload { get; set; }

    /// <summary>
    /// Tank counter
    /// </summary>
    [Column("TANKCOUN", TypeName = "decimal(18, 2)")]
    public decimal? Tankcoun { get; set; }

    /// <summary>
    /// Tank load comment
    /// </summary>
    [Column("TANKCOMM", TypeName = "text")]
    public string? Tankcomm { get; set; }

    [Column("TANKBALA", TypeName = "decimal(18, 2)")]
    public decimal? Tankbala { get; set; }
}
