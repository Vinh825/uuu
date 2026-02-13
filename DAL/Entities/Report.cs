using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

public partial class Report
{
    [Key]
    public int ReportId { get; set; }

    public int? ReporterId { get; set; }

    [StringLength(20)]
    public string? TargetType { get; set; }

    public int? TargetId { get; set; }

    [StringLength(255)]
    public string? Reason { get; set; }

    [StringLength(50)]
    public string? Status { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedAt { get; set; }

    [ForeignKey("ReporterId")]
    [InverseProperty("Reports")]
    public virtual User? Reporter { get; set; }
}
