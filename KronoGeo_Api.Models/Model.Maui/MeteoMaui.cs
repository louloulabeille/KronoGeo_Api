using KronoGeo_Api.Models.Infrastructure.Http.ApiExterne.Model.Api.Meteo;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace KronoGeo_Api.Models.Model.Maui
{
    /// <summary>
    /// contient les datas meteo envoyés par APi open-meteo
    /// </summary>
    [Table("Meteo")]
    public class MeteoMaui
    {
        [SQLite.PrimaryKey,SQLite.AutoIncrement]
        public int Id { get; set; }
        public DateTime? Time { get; set; }  // -- Attention avec PostgreSql qui demande avec UTC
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
    }
}
