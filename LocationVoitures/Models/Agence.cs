using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestLocationVoiture.Models;

[Table("Agence")]
public partial class Agence
{
    [Key]
    [Column("idAgence")]
    public int IdAgence { get; set; }

    [Column("nom")]
    [StringLength(10)]
    public string? Nom { get; set; }

    [Column("adresse")]
    [StringLength(10)]
    public string? Adresse { get; set; }
}
