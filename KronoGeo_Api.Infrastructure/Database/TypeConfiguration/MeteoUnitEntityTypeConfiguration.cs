using KronoGeo_Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace KronoGeo_Api.Infrastructure.Database.TypeConfiguration
{
    internal class MeteoUnitEntityTypeConfiguration : IEntityTypeConfiguration<MeteoUnit>
    {
        public void Configure(EntityTypeBuilder<MeteoUnit> builder)
        {
            builder.ToTable(nameof(MeteoUnit));
            builder.HasKey(mu => mu.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();

            builder.HasOne(mu => mu.Meteo)
                .WithOne(mu => mu.MeteoUnit)
                .HasForeignKey<MeteoUnit>(mu => mu.MeteoId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
