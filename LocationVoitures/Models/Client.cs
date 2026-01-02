using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GestLocationVoiture.Models;

[Table("Client")]
public partial class Client
{
    [Key]
    [Column("idClient")]
    public int IdClient { get; set; }

    [Column("nom")]
    [StringLength(10)]
    public string? Nom { get; set; }

    [Column("prenom")]
    [StringLength(10)]
    public string? Prenom { get; set; }

    [Column("adresse")]
    [StringLength(10)]
    public string? Adresse { get; set; }

    [Column("telephone")]
    [StringLength(10)]
    public string? Telephone { get; set; }
}
