using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestLocationVoiture.Models;

[Table("Voiture")]
public partial class Voiture
{
    [Key]
    [Column("idVoiture")]
    public int IdVoiture { get; set; }

    [Column("marque")]
    [StringLength(10)]
    public string? Marque { get; set; }

    [Column("modele")]
    [StringLength(10)]
    public string? Modele { get; set; }

    [Column("immatriculation")]
    [StringLength(10)]
    public string? Immatriculation { get; set; }

    [Column("disponible")]
    public bool? Disponible { get; set; }

    public double? PrixParJour { get; set; }
}
