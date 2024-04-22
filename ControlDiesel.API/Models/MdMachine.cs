using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ControlDiesel.API.Models;

[Table("MD_Machines")]
public partial class MdMachine
{
    /// <summary>
    /// Machine ID
    /// </summary>
    [Key]
    [Column("MACHID")]
    public int Machid { get; set; }

    /// <summary>
    /// Machine name
    /// </summary>
    [Column("MACHNAME")]
    [StringLength(30)]
    public string? Machname { get; set; }

    /// <summary>
    /// Machine type ID
    /// </summary>
    [Column("TYPEID")]
    public int? Typeid { get; set; }

    /// <summary>
    /// Control type ID
    /// </summary>
    [Column("CONTID")]
    public int? Contid { get; set; }

    /// <summary>
    /// Counter value
    /// </summary>
    [Column("COUNTER", TypeName = "decimal(18, 2)")]
    public decimal? Counter { get; set; }

    /// <summary>
    /// Las operator to use the machine
    /// </summary>
    [Column("LASTOPER")]
    public int? Lastoper { get; set; }

    [Column("COUNTERX")]
    [StringLength(1)]
    [Unicode(false)]
    public string? Counterx { get; set; }

	[Column("BALANCE", TypeName = "decimal(18, 2)")]
	public decimal? Balance { get; set; }
}
