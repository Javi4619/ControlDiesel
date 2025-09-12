using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ControlDiesel.API.Models;

[Table("MD_Operators")]
public partial class MdOperator
{
    /// <summary>
    /// Operator ID
    /// </summary>
    [Key]
    [Column("OPERID")]
    public int Operid { get; set; }

    /// <summary>
    /// Operator Name
    /// </summary>
    [Column("OPERNAME")]
    [StringLength(30)]
    public string Opername { get; set; } = null!;

    /// <summary>
    /// Operator Last Name
    /// </summary>
    [Column("OPLASTNA")]
    [StringLength(30)]
    public string Oplastna { get; set; } = null!;

    /// <summary>
    /// Operator Second Last Name
    /// </summary>
    [Column("OPSELAST")]
    [StringLength(30)]
    public string Opselast { get; set; } = null!;

    /// <summary>
    /// NickName
    /// </summary>
    [Column("NICKNAME")]
    [StringLength(30)]
    public string NickName { get; set; } = null!;
}
