using KronoGeo_Api.Models.Model.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace KronoGeo_Api.Models
{
    public class MeteoUnit
    {
        public int Id { get; set; }
        public string Temperature_2m { get; set; } = "°C";
        public string Relative_humidity_2m { get; set; } = "%";
        public string Dew_point_2m { get; set; } = "°C";
        public string Apparent_temperature { get; set; } = "°C";
        public string Wind_speed_10m { get; set; } = "km/h";
        public string Precipitation { get; set; } = "mm";
        public string Surface_pressure { get; set; } = "hPa";

        // -- Fk meteo 1-1
        // -- enregistrement des unités comme je ne connais jamais les unités utilisés selon le model demandé
        public int MeteoId { get; set; }
        public Meteo Meteo { get; set; } = null!;

        public MeteoUnitDTO ToMeteoUnitDTO()
        {
            return new MeteoUnitDTO()
            {
                Temperature_2m = this.Temperature_2m,
                Relative_humidity_2m = this.Relative_humidity_2m,
                Dew_point_2m = this.Dew_point_2m,
                Apparent_temperature = this.Apparent_temperature,
                Wind_speed_10m = this.Wind_speed_10m,
                Precipitation = this.Precipitation,
                Surface_pressure = this.Surface_pressure
            };
        }

    }
}
