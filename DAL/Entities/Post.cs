using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class Post
{
    [Key]
    public int PostId { get; set; }

    public int? UserId { get; set; }

    [StringLength(200)]
    public string? Title { get; set; }

    public string? Content { get; set; }

    [StringLength(50)]
    public string? PostType { get; set; }

    public int? SportId { get; set; }

    [StringLength(100)]
    public string? Area { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Price { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    public bool? IsDeleted { get; set; }

    [InverseProperty("Post")]
    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    [ForeignKey("SportId")]
    [InverseProperty("Posts")]
    public virtual Sport? Sport { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("Posts")]
    public virtual User? User { get; set; }
}
