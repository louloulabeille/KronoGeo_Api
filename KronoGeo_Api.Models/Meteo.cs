using KronoGeo_Api.Models.Infrastructure.Http.ApiExterne.Model.Api.Meteo;
using KronoGeo_Api.Models.Model.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace KronoGeo_Api.Models
{
    public class Meteo
    {
        public int Id { get; set; }
        public DateTimeOffset TimeOffset { get; set; }  // -- avec utc pour PostgreSql
        /// <summary>
        /// Température à 2 mètres du sol
        /// </summary>        
        public float? Temperature_2m { get; set; }
        /// <summary>
        /// Taux d'humidité en % 0 - 100%
        /// </summary>
        public int? Relative_humidity_2m { get; set; }
        /// <summary>
        /// Température du point de rosée à 2 mètres du sol
        /// </summary>
        public float? Dew_point_2m { get; set; }
        /// <summary>
        /// Température Perçu par l'homme
        /// </summary>
        public float? Apparent_temperature { get; set; }
        /// <summary>
        /// Vitesse du vent à 10 mètres du sol
        /// </summary>
        public float? Wind_speed_10m { get; set; }
        /// <summary>
        /// Quantité de précipitation
        /// </summary>
        public float? Precipitation { get; set; }
        /// <summary>
        /// Pression atmosphérique en surface
        /// </summary>
        public float? Surface_pressure { get; set; }
        /// <summary>
        /// code de la météo 
        /// </summary>
        public WeatherCode? Weather_code { get; set; }

        // -- Group Localisation cardinalité 0-1 
        public int LocalisationGroupId { get; set; }
        public LocalisationGroup LocalisationGroup { get; set; } = null!;

        // -- Meteo Unit cardinalité 1-1
        public MeteoUnit MeteoUnit { get; set; } = null!;

        public MeteoDTO ToMeteoDTO ()
        {
            return new MeteoDTO()
            {
                TimeOffset = this.TimeOffset,
                Temperature_2m = this.Temperature_2m,
                Relative_humidity_2m = this.Relative_humidity_2m,
                Dew_point_2m = this.Dew_point_2m,
                Apparent_temperature = this.Apparent_temperature,
                Wind_speed_10m = this.Wind_speed_10m,
                Precipitation = this.Precipitation,
                Surface_pressure = this.Surface_pressure,
                Weather_code = this.Weather_code,
                MeteoUnit = this.MeteoUnit.ToMeteoUnitDTO()
            };
        }
    }
}
