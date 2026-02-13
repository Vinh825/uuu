using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class CoachSubscription
{
    [Key]
    public int SubscriptionId { get; set; }

    public int? CoachId { get; set; }

    public int? PlanId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? PriceAtPurchase { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? StartDate { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    [StringLength(50)]
    public string? PaymentStatus { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [ForeignKey("CoachId")]
    [InverseProperty("CoachSubscriptions")]
    public virtual CoachProfile? Coach { get; set; }

    [ForeignKey("PlanId")]
    [InverseProperty("CoachSubscriptions")]
    public virtual CoachSubscriptionPlan? Plan { get; set; }
}
