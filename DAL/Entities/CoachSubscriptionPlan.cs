using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class CoachSubscriptionPlan
{
    [Key]
    public int PlanId { get; set; }

    [StringLength(100)]
    public string? PlanName { get; set; }

    [StringLength(255)]
    public string? Description { get; set; }

    public int? DurationDays { get; set; }

    public bool? IsActive { get; set; }

    [InverseProperty("Plan")]
    public virtual ICollection<CoachSubscriptionPrice> CoachSubscriptionPrices { get; set; } = new List<CoachSubscriptionPrice>();

    [InverseProperty("Plan")]
    public virtual ICollection<CoachSubscription> CoachSubscriptions { get; set; } = new List<CoachSubscription>();
}
