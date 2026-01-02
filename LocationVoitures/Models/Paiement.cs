using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestLocationVoiture.Models;

[Table("Paiement")]
public partial class Paiement
{
    [Key]
    [Column("idPaiement")]
    public int IdPaiement { get; set; }

    [Column("datePaiement")]
    public DateOnly? DatePaiement { get; set; }

    [Column("montant")]
    public double? Montant { get; set; }

    [Column("modePaiement")]
    [StringLength(10)]
    public string? ModePaiement { get; set; }
}
