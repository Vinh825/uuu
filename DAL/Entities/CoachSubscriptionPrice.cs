using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class CoachSubscriptionPrice
{
    [Key]
    public int PriceId { get; set; }

    public int? PlanId { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? Price { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EffectiveFrom { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? EffectiveTo { get; set; }

    [ForeignKey("PlanId")]
    [InverseProperty("CoachSubscriptionPrices")]
    public virtual CoachSubscriptionPlan? Plan { get; set; }
}
