using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class CoachProfile
{
    [Key]
    public int CoachId { get; set; }

    [StringLength(255)]
    public string? Experience { get; set; }

    [StringLength(255)]
    public string? Certificates { get; set; }

    [StringLength(50)]
    public string? TrainingType { get; set; }

    [StringLength(100)]
    public string? Area { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? PriceFrom { get; set; }

    public bool? IsApproved { get; set; }

    [ForeignKey("CoachId")]
    [InverseProperty("CoachProfile")]
    public virtual User Coach { get; set; } = null!;

    [InverseProperty("Coach")]
    public virtual CoachPaymentInfo? CoachPaymentInfo { get; set; }

    [InverseProperty("Coach")]
    public virtual ICollection<CoachSubscription> CoachSubscriptions { get; set; } = new List<CoachSubscription>();

    [InverseProperty("Coach")]
    public virtual ICollection<TrainingPlan> TrainingPlans { get; set; } = new List<TrainingPlan>();

    [ForeignKey("CoachId")]
    [InverseProperty("Coaches")]
    public virtual ICollection<Sport> Sports { get; set; } = new List<Sport>();
}
