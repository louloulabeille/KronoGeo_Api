using KronoGeo_Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace KronoGeo_Api.Infrastructure.Database.TypeConfiguration
{
    internal class MeteoEntityTypeConfiguration : IEntityTypeConfiguration<Meteo>
    {
        public void Configure(EntityTypeBuilder<Meteo> builder)
        {
            builder.ToTable(nameof(Meteo));
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();

            // -- configuration de PostgreSQL qui enregistre les dates avec UTC
            builder.Property(m => m.TimeOffset)
                .HasColumnType("timestamp with time zone");

            builder.Navigation(m => m.MeteoUnit)
                .AutoInclude(); // -- pour inclure automatiquement les unités de mesure dans la requête

            builder.HasOne(m => m.LocalisationGroup)
                .WithOne(m => m.Meteo)
                .HasForeignKey<Meteo>(m => m.LocalisationGroupId)
                .OnDelete(DeleteBehavior.Cascade);  // -- supression en cascade 
        }
    }
}
