using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ControlDiesel.API.Models;

[Table("MD_MachineControlType")]
public partial class MdMachineControlType
{
    /// <summary>
    /// Machine Control ID
    /// </summary>
    [Key]
    [Column("CONTID")]
    public int Contid { get; set; }

    /// <summary>
    /// Machine Control Name
    /// </summary>
    [Column("CONNAME")]
    [StringLength(30)]
    public string Conname { get; set; } = null!;
}
