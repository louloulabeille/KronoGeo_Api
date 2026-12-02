using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace KronoGeo_Api.Models.Model.Maui
{
    [Table("MeteoUnit")]
    public class MeteoUnitMaui
    {
        [SQLite.PrimaryKey, SQLite.AutoIncrement]
        public int Id { get; set; }
        public string Temperature_2m { get; set; } = "°C";
        public string Relative_humidity_2m { get; set; } = "%";
        public string Dew_point_2m { get; set; } = "°C";
        public string Apparent_temperature { get; set; } = "°C";
        public string Wind_speed_10m { get; set; } = "km/h";
        public string Precipitation { get; set; } = "mm";
        public string Surface_pressure { get; set; } = "hPa";


        public MeteoUnit ToMeteoUnit()
        {
            return new MeteoUnit
            {
                //Id = this.Id,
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
