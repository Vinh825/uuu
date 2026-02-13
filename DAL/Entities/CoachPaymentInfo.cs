using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DAL.Entities;

[Table("CoachPaymentInfo")]
public partial class CoachPaymentInfo
{
    [Key]
    public int CoachId { get; set; }

    [Column("QRCodeUrl")]
    [StringLength(255)]
    public string? QrcodeUrl { get; set; }

    [StringLength(100)]
    public string? BankName { get; set; }

    [StringLength(50)]
    public string? AccountNumber { get; set; }

    [StringLength(100)]
    public string? AccountHolder { get; set; }

    [ForeignKey("CoachId")]
    [InverseProperty("CoachPaymentInfo")]
    public virtual CoachProfile Coach { get; set; } = null!;
}
