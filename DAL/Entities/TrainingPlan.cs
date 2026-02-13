using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class TrainingPlan
{
    [Key]
    public int PlanId { get; set; }

    public int? CoachId { get; set; }

    [StringLength(100)]
    public string? Title { get; set; }

    public string? Description { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Price { get; set; }

    [StringLength(50)]
    public string? PlanType { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [ForeignKey("CoachId")]
    [InverseProperty("TrainingPlans")]
    public virtual CoachProfile? Coach { get; set; }

    [InverseProperty("Plan")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
