using KronoGeo_Api.Interface.Service;
using KronoGeo_Api.Models;
using KronoGeo_Api.Models.Infrastructure.Http;
using KronoGeo_Api.Models.Model.DTO;
using KronoGeo_Maui.Applications.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace KronoGeo_Maui.Applications.Services
{
    public class InApiSaveLocalisation(IServiceHttpKronoGeo serviceHttpKronoGeo
        , IServiceCamera serviceCamera , IServiceSaveUser serviceSaveUser) 
        : IServiceSaveLocalisation
    {

        #region private readonly properties
        private readonly IServiceHttpKronoGeo _serviceHttpKronoGeo = serviceHttpKronoGeo;
        private readonly IServiceCamera _serviceCamera = serviceCamera;
        private readonly IServiceSaveUser _serviceSaveUser = serviceSaveUser;
        #endregion


        #region public method Interface IServiceSaveLocalisation
        /// <summary>
        /// sauvegarde les localisations dans l'API
        /// </summary>
        /// <param name="localisations"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<bool> SaveLocalisation(LocalisationGroup localisations, CancellationToken cancellationToken)
        {
            // -- envoi des photos
            var photos = localisations.Localisations?.OfType<LocalisationPhoto>().ToList();

            try
            {
                if (photos is not null && photos.Count > 0)
                {
                    foreach (var photo in photos)
                    {
                        PhotoDTO photoDTO = new ()
                        {
                            Name = photo.Name,
                            PathPhoto = photo.PathPhoto
                        };
                        var result = await SavePhotoAsync(photoDTO);
                        if (result.IsSuccess)
                        {
                            // -- modification de localisationPhoto dans la liste pour modifier le path
                            if (localisations.Localisations is not null)
                            {
                                for (int i = 0; i < localisations.Localisations.Count; i++)
                                {
                                    if (localisations.Localisations[i] is LocalisationPhoto lp && lp == photo)
                                    {
                                        lp.PathPhoto = result?.PhotoDTO?.PathPhoto;
                                        break;
                                    }
                                }
                            }

                            // -- supprime l'image
                            _serviceCamera.DeletePhoto(photoDTO.PathComplet??string.Empty);
                        }
                    }
                }

                //string token = await GetToken();

                LocalisationGroupDTO dTO = new()
                {
                    ApplicationUserId = localisations.ApplicationUserId,
                    Name = localisations.Name,
                    Date = localisations.Date,
                    Id = localisations.Id,
                    RouteTelemetry = localisations.RouteTelemetry is null ? null : new()
                    {
                        DateTimeBegin = localisations.RouteTelemetry.DateTimeBegin,
                        DateTimeEnd = localisations.RouteTelemetry.DateTimeEnd,
                        AverageSpeed = localisations.RouteTelemetry.AverageSpeed,
                        Distance = localisations.RouteTelemetry.Distance,
                        DistanceUnit = localisations.RouteTelemetry.DistanceUnit,
                        Id = localisations.RouteTelemetry.Id,
                        NegativeElevationGain = localisations.RouteTelemetry.NegativeElevationGain,
                        PositiveElevationGain = localisations.RouteTelemetry.PositiveElevationGain,
                        TotalLocalisations = localisations.Localisations is null ? 0: localisations.Localisations.Count,
                        TotalTime = localisations.RouteTelemetry.TotalTime,
                        TotalTimePaused = localisations.RouteTelemetry.TotalTimePaused,

                    },
                    Localisations = localisations.Localisations?.Select(s =>
                    {
                        if (s is LocalisationPhoto photo)
                        {
                            return new LocalisationPhotoDTO()
                            {
                                Id = s.Id,
                                Latitude = s.Latitude,
                                Longitude = s.Longitude,
                                Accuracy = s.Accuracy,
                                Altitude = s.Altitude,
                                Course = s.Course,
                                OrderIndex = s.OrderIndex,
                                Speed = s.Speed,
                                Timestamp = s.Timestamp,
                                Name = photo.Name,
                                PathPhoto = photo.PathPhoto,
                                Description = photo.Description
                            };
                        }
                        else
                        {
                            return new LocalisationDTO()
                            {
                                Id = s.Id,
                                Latitude = s.Latitude,
                                Longitude = s.Longitude,
                                Accuracy = s.Accuracy,
                                Altitude = s.Altitude,
                                Course = s.Course,
                                OrderIndex = s.OrderIndex,
                                Speed = s.Speed,
                                Timestamp = s.Timestamp
                            };
                        }

                    }
                    ).ToList(),
                    Meteo = localisations.Meteo is null ? null : new MeteoDTO()
                    {
                        TimeOffset = localisations.Meteo.TimeOffset,
                        Temperature_2m = localisations.Meteo.Temperature_2m,
                        Relative_humidity_2m = localisations.Meteo.Relative_humidity_2m,
                        Dew_point_2m = localisations.Meteo.Dew_point_2m,
                        Apparent_temperature = localisations.Meteo.Apparent_temperature,
                        Wind_speed_10m = localisations.Meteo.Wind_speed_10m,
                        Precipitation = localisations.Meteo.Precipitation,
                        Surface_pressure = localisations.Meteo.Surface_pressure,
                        Weather_code = localisations.Meteo.Weather_code,
                        MeteoUnit = new MeteoUnitDTO()
                        {
                            Temperature_2m = localisations.Meteo.MeteoUnit.Temperature_2m,
                            Relative_humidity_2m = localisations.Meteo.MeteoUnit.Relative_humidity_2m,
                            Dew_point_2m = localisations.Meteo.MeteoUnit.Dew_point_2m,
                            Apparent_temperature = localisations.Meteo.MeteoUnit.Apparent_temperature,
                            Wind_speed_10m = localisations.Meteo.MeteoUnit.Wind_speed_10m,
                            Precipitation = localisations.Meteo.MeteoUnit.Precipitation,
                            Surface_pressure = localisations.Meteo.MeteoUnit.Surface_pressure
                        }   
                    }
                };
                //var retour = await _serviceHttpKronoGeo.SaveGroupLocalisationsAsync(dTO, token);
                var retour = await _serviceHttpKronoGeo.SaveGroupLocalisationsAsync(dTO);

                if (retour.IsSuccess)
                {
                    return true;
                }else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de l'envoi des photos. {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Retourne la liste des tracés de l'utilisateur
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<List<LocalisationGroupDTO>> GetAllTraceAsync()
        {
            try
            {
                var result = await _serviceHttpKronoGeo.GetUserGroupLocalisationAsync();
                if (result.IsSuccess)
                {
                    return result.GroupsDTO ?? [];
                }

                return [];
            }
            catch (Exception ex)
            {
                throw new Exception($"Erreur lors de la récupération des tracés. {ex.Message}", ex);
            }
            
        }

        /// <summary>
        /// Retourne la liste des localisations^pour un group de localisation
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<List<LocalisationDTO>> GetLocalisationsAsync(int id)
        {
            try
            {
                var result = await _serviceHttpKronoGeo.GetLocalisationsByIdAsync(id);
                if (result.IsSuccess)
                {
                    return result.LocalisationGroupDTO?.Localisations ?? [];
                }

                return [];
            }
            catch(Exception ex)
            {
                throw new Exception($"Erreur lors de la récupération le chemin du tracé. {ex.Message}", ex);
            }
        }

        #endregion

        #region private method
        /// <summary>
        /// method pour enregister les photos au niveau de l'API
        /// </summary>
        /// <param name="photo"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task<ResponseApiImage> SavePhotoAsync (PhotoDTO photo)
        {
            //string token = await GetToken();
            return await _serviceHttpKronoGeo.SavePhotoAsync(photo);
        }

        /// <summary>
        /// retourne le token de l'utilisateur
        /// </summary>
        /// <returns></returns>
        /// <exception cref="System.Exception"></exception>
        private async Task<string> GetToken()
        {
            var register = await _serviceSaveUser.GetRegister();
            if (register is null || string.IsNullOrEmpty(register.Token))
                throw new System.Exception("L'utilisateur n'est pas connecté.");

            return register.Token;
        }

        
        #endregion
    }
}
