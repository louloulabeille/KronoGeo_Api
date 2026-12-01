using KronoGeo_Api.Models.Infrastructure.Http.ApiExterne.Model.Api.Meteo;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace KronoGeo_Api.Models.Model.DTO
{
    public class MeteoDTO
    {
        public DateTimeOffset TimeOffset { get; set; }
        public float? Temperature_2m { get; set; }
        public int? Relative_humidity_2m { get; set; }
        public float? Dew_point_2m { get; set; }
        public float? Apparent_temperature { get; set; }
        public float? Wind_speed_10m { get; set; }
        public float? Precipitation { get; set; }
        public float? Surface_pressure { get; set; }
        public WeatherCode? Weather_code { get; set; }
        public MeteoUnitDTO MeteoUnit { get; set; } = null!;

        public Meteo ToMeteo()
        {
            return new Meteo()
            {
                TimeOffset = this.TimeOffset.ToUniversalTime(),
                Temperature_2m = this.Temperature_2m,
                Relative_humidity_2m = this.Relative_humidity_2m,
                Dew_point_2m = this.Dew_point_2m,
                Apparent_temperature = this.Apparent_temperature,
                Wind_speed_10m = this.Wind_speed_10m,
                Precipitation = this.Precipitation,
                Surface_pressure = this.Surface_pressure,
                Weather_code = this.Weather_code,
                MeteoUnit = this.MeteoUnit.ToMeteoUnit()
            };
        }
    }
}
