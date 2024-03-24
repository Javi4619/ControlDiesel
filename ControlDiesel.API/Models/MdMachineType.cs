using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ControlDiesel.API.Models;

[Table("MD_MachineTypes")]
public partial class MdMachineType
{
    /// <summary>
    /// Machine Type ID
    /// </summary>
    [Key]
    [Column("TYPEID")]
    public int Typeid { get; set; }

    /// <summary>
    /// Machine Type Name
    /// </summary>
    [Column("TYPENAME")]
    [StringLength(30)]
    public string Typename { get; set; } = null!;
}
