using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestLocationVoiture.Models;

[Table("Location")]
public partial class Location
{
    [Key]
    [Column("idLocation")]
    public int IdLocation { get; set; }

    [Column("dateDebut")]
    public DateOnly? DateDebut { get; set; }

    [Column("dateFin")]
    public DateOnly? DateFin { get; set; }

    [Column("montantTotal")]
    public double? MontantTotal { get; set; }
}
