using KronoGeo_Api.Infrastructure.Extends.Enums;
using KronoGeo_Api.Models;
using KronoGeo_Api.Models.Infrastructure.Http.ApiExterne.Model.Api.Meteo;
using Microsoft.AspNetCore.Components;

namespace KronoGeo_Blazor.Client.Pages.Layout
{
    public partial class MeteoViewBase : ComponentBase
    {
        #region private parameters properties
        [Parameter]
        public Meteo? Meteo { get; set; } = default;
        #endregion
        #region protected properties view
        protected string Apparent_temperature { get; set; } = string.Empty;
        protected string Temperature_2m { get; set; } = string.Empty;
        protected string Relative_humidity_2m { get; set; } = string.Empty;
        protected string Dew_point_2m { get; set; } = string.Empty;
        protected string Wind_speed_10m { get; set; } = string.Empty;
        protected string Precipitation { get; set; } = string.Empty;
        protected string Surface_pressure { get; set; } = string.Empty;
        protected string Weather_code { get; set; } = string.Empty;
        #endregion

        #region protected override methods
        protected override void OnInitialized()
        {
            LoadMeteoView();
            base.OnInitialized();
        }
        #endregion
        #region private methods
        /// <summary>
        /// méthode de chargement des données météo dans les propriétés de la vue
        /// </summary>
        private void LoadMeteoView()
        {
            if (Meteo is not null)
            {
                Apparent_temperature = $"{Meteo.Apparent_temperature} {Meteo.MeteoUnit.Apparent_temperature}";
                Temperature_2m = $"{Meteo.Temperature_2m} {Meteo.MeteoUnit.Temperature_2m}";
                Relative_humidity_2m = $"{Meteo.Relative_humidity_2m} {Meteo.MeteoUnit.Relative_humidity_2m}";
                Dew_point_2m = $"{Meteo.Dew_point_2m} {Meteo.MeteoUnit.Dew_point_2m}";
                Wind_speed_10m = $"{Meteo.Wind_speed_10m} {Meteo.MeteoUnit.Wind_speed_10m}";
                Precipitation = $"{Meteo.Precipitation} {Meteo.MeteoUnit.Precipitation}";
                Surface_pressure = $"{Meteo.Surface_pressure} {Meteo.MeteoUnit.Surface_pressure}";
                if (Meteo.Weather_code is not null)
                {
                    var desciption = Enum.GetDescription(Meteo.Weather_code.Value);
                    Weather_code = desciption ?? string.Empty;
                }
                //Weather_code = Enumerations.GetEnumDescription(Meteo.Weather_code);
            }
        }
        #endregion
    }
}
