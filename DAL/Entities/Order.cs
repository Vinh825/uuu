using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class Order
{
    [Key]
    public int OrderId { get; set; }

    public int? TraineeId { get; set; }

    public int? PlanId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? OrderDate { get; set; }

    [StringLength(50)]
    public string? OrderStatus { get; set; }

    [StringLength(50)]
    public string? PaymentStatus { get; set; }

    [StringLength(255)]
    public string? PaymentNote { get; set; }

    [ForeignKey("PlanId")]
    [InverseProperty("Orders")]
    public virtual TrainingPlan? Plan { get; set; }

    [ForeignKey("TraineeId")]
    [InverseProperty("Orders")]
    public virtual User? Trainee { get; set; }
}
