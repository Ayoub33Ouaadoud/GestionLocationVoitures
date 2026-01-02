using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GestLocationVoiture.Models;

namespace LocationVoitures.Data
{
    public class LocationVoituresContext : DbContext
    {
        public LocationVoituresContext (DbContextOptions<LocationVoituresContext> options)
            : base(options)
        {
        }

        public DbSet<GestLocationVoiture.Models.Agence> Agence { get; set; } = default!;
        public DbSet<GestLocationVoiture.Models.Client> Client { get; set; } = default!;
        public DbSet<GestLocationVoiture.Models.Location> Location { get; set; } = default!;
        public DbSet<GestLocationVoiture.Models.Paiement> Paiement { get; set; } = default!;
        public DbSet<GestLocationVoiture.Models.Voiture> Voiture { get; set; } = default!;
    }
}
