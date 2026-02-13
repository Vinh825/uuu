using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class Sport
{
    [Key]
    public int SportId { get; set; }

    [StringLength(50)]
    public string? SportName { get; set; }

    [InverseProperty("Sport")]
    public virtual ICollection<Post> Posts { get; set; } = new List<Post>();

    [ForeignKey("SportId")]
    [InverseProperty("Sports")]
    public virtual ICollection<CoachProfile> Coaches { get; set; } = new List<CoachProfile>();
}
