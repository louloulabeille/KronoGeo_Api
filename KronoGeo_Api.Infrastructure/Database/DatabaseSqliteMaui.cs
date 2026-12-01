using KronoGeo_Api.Interface.Service;
using KronoGeo_Api.Models;
using KronoGeo_Api.Models.Infrastructure.Http.ApiExterne.Model.Api.Meteo;
using KronoGeo_Api.Models.Infrastructure.Options;
using KronoGeo_Api.Models.Model.DTO;
using KronoGeo_Api.Models.Model.Maui;
using Microsoft.Extensions.Options;
using Microsoft.Maui.Storage;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace KronoGeo_Api.Infrastructure.Database
{
    /// <summary>
    /// class Database pour l'enregistrement au niveau de Maui
    /// </summary>
    public class DatabaseSqliteMaui(IOptions<SqliteOptions> options) : IServiceDatabaseMaui
    {

        #region private readonly properties
        private readonly IOptions<SqliteOptions> _option = options;
        /// <summary>
        /// Sert à filtrer l'accéssibilité de la ressource
        /// ici 1 est un seul 
        /// </summary>
        private readonly SemaphoreSlim _initLock = new(1, 1);
        private bool _initialized = false;
        #endregion

        #region private db sqlite
        private SQLiteAsyncConnection? _db;
        #endregion

        #region IA claude private method
        // -- initialise la base de données sqlite
        private async Task InitAsync()
        {
            // -- si la base existe alors return
            if (_db == null)
            {
                // -- création debase de données sqlite
                var path = Path.Combine(FileSystem.AppDataDirectory, _option.Value.DatabaseName);
                _db = new SQLiteAsyncConnection(path);
            }

            if (_initialized) return;
            // -- met en place du Semaphore pour éviter de faire une lecture de la base lors de
            // -- de son initialisation
            await _initLock.WaitAsync();

            try
            {   // -- passage au moins une fois en initialize au démmarage de l'application
                // -- si les models ont été modifiés
                // -- ou lors de la  création de la table si inexistant
                await _db.CreateTableAsync<LocalisationMaui>();
                await _db.CreateTableAsync<RouteTelemetryMaui>();
                await _db.CreateTableAsync<LocalisationTraceMaui>();
                await _db.CreateTableAsync<LocalisationGroupTraceMaui>();
                await _db.CreateTableAsync<MeteoMaui>();
                await _db.CreateTableAsync<MeteoUnitMaui>();
                _initialized = true;
            }
            finally { _initLock.Release(); } // -- libération du sémaphore
        }

        #endregion

        #region public method 
        /// <summary>
        /// Retourne toutes les localisations
        /// </summary>
        /// <returns></returns>
        public async Task<List<LocalisationMaui>> GetAllAsync()
        {
            await InitAsync();
            return await _db!.Table<LocalisationMaui>().ToListAsync();
        }

        /// <summary>
        /// Retourne le nombre d'enregistrement dans la table Localisation
        /// </summary>
        /// <returns></returns>
        public async Task<int> Count()
        {
            await InitAsync();
            return await _db!.Table<LocalisationMaui>().CountAsync();
        }

        /// <summary>
        /// Reset la table des datas de localisation
        /// & de la météo et météo unit
        /// </summary>
        /// <returns></returns>
        public async Task Clear()
        {
            await InitAsync();
            await _db!.DeleteAllAsync<LocalisationMaui>();
            await _db!.DeleteAllAsync<RouteTelemetryMaui>();
            await _db!.DeleteAllAsync<MeteoMaui>();
            await _db!.DeleteAllAsync<MeteoUnitMaui>();

        }

        /// <summary>
        /// Enregistre la localisation dans la base de données
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public async Task<int> SaveAsync(LocalisationMaui p)
        {
            await InitAsync();
            return await _db!.InsertAsync(p);
        }

        /// <summary>
        /// supprime une localisation dans la base de données
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public async Task<int> DeleteAsync(LocalisationMaui p)
        {
            await InitAsync();
            return await _db!.DeleteAsync(p);
        }

        /// <summary>
        /// Vérifie si une localisation existe dans la base locale
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public async Task<bool> Exists(LocalisationMaui p)
        {
            await InitAsync();
            return await _db!.Table<LocalisationMaui>()
                .Where(l => l.Longitude == p.Longitude && l.Latitude == p.Latitude).CountAsync() > 0;
        }
        #endregion

        #region public method telemetry
        /// <summary>
        /// Retourne la RouteTelemetry
        /// </summary>
        /// <returns></returns>
        public async Task<RouteTelemetryMaui> GetTelemetryAsync()
        {
            await InitAsync();
            var telemetry = await _db!.Table<RouteTelemetryMaui>().FirstOrDefaultAsync();
            if (telemetry == null)
            {
                telemetry = new RouteTelemetryMaui();
                await _db.InsertAsync(telemetry);
            }
            return telemetry;
        }

        /// <summary>
        /// sauvegarde la Routeteletry
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        public async Task<int> SaveTelemetryAsync(RouteTelemetryMaui p)
        {
            await InitAsync();
            // -- supprime tous les enregistrements
            await _db!.DeleteAllAsync<RouteTelemetryMaui>();
            return await _db!.InsertAsync(p);
        }

        /// <summary>
        /// Supprime la route Telemty
        /// </summary>
        /// <returns></returns>
        public async Task<int> DeleteTelemetryAsync(RouteTelemetryMaui p)
        {
            await InitAsync();
            return await _db!.DeleteAsync(p);
        }

        #endregion

        #region table LocalisationGroupTraceMaui & LocalisationTraceMaui
        /// <summary>
        /// Retourne la liste des localisations pour un id group localisation
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<LocalisationTraceMaui>> GetLocalisationsTraceAsync(int id)
        {
            await InitAsync();
            return await _db!.Table<LocalisationTraceMaui>().Where(l => l.LocalisationGroupId == id).ToListAsync();
        }

        /// <summary>
        /// Retourne tous les groups localisations d'un individu
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<List<LocalisationGroupTraceMaui>> GetGroupsTraceAsync()
        {
            await InitAsync();
            return await _db!.Table<LocalisationGroupTraceMaui>().ToListAsync();
        }

        /// <summary>
        /// Supprime les enregistrements des tables LocalisationTraceMaui & LocalisationGroupTraceMaui
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task ClearGroupsTraceAsync()
        {
            await InitAsync();
            await _db!.DeleteAllAsync<LocalisationTraceMaui>();
            await _db!.DeleteAllAsync<LocalisationGroupTraceMaui>();
        }

        /// <summary>
        /// Enresgistre les éléments dans les tables LocalisationTraceMaui & LocalisationGroupTraceMaui
        /// à partir des LocalisationGroupDTO
        /// </summary>
        /// <param name="p"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<int> SaveAsync(LocalisationGroupDTO p)
        {
            await InitAsync();
            // -- enregistre le group localisation
            int i = await _db!.InsertAsync(new LocalisationGroupTraceMaui()
            {
                IdGroup = p.Id,
                Name = p.Name,
                Date = p.Date
            });

            if (p.Localisations is not null && p.Localisations.Count > 0)
            {
                foreach (var localisation in p.Localisations)
                {
                    await _db!.InsertAsync(new LocalisationTraceMaui()
                    {
                        IdLocation = localisation.Id,
                        OrderIndex = localisation.OrderIndex,
                        Timestamp = localisation.Timestamp,
                        Latitude = localisation.Latitude,
                        Longitude = localisation.Longitude,
                        Altitude = localisation.Altitude,
                        Accuracy = localisation.Accuracy,
                        VerticalAccuracy = localisation.VerticalAccuracy,
                        Speed = localisation.Speed,
                        Course = localisation.Course,
                        LocalisationGroupId = p.Id
                    });
                    i++;
                }
            }

            return i;
        }
        #endregion

        #region Meteo & Meteo Unit
        /// <summary>
        /// Enregistrement directement 
        /// </summary>
        /// <param name="weather"></param>
        /// <returns></returns>
        public async Task<int> SaveAsync(ResponseApiWeather weather)
        {
            await InitAsync();
            int x = 0;

            // -- enregistrement de meteo unit
            if (weather.Hourly_units is not null) 
                x = await _db!.InsertAsync(new MeteoUnitMaui()
                {
                    Temperature_2m = weather.Hourly_units?.Temperature_2m ?? "°C",
                    Relative_humidity_2m = weather.Hourly_units?.Relative_humidity_2m ?? "%",
                    Dew_point_2m = weather.Hourly_units?.Dew_point_2m ?? "°C",
                    Apparent_temperature = weather.Hourly_units?.Apparent_temperature ?? "°C",
                    Wind_speed_10m = weather.Hourly_units?.Wind_speed_10m ?? "km/h",
                    Precipitation = weather.Hourly_units?.Precipitation ?? "mm",
                    Surface_pressure = weather.Hourly_units?.Surface_pressure ?? "hPa"
                });

            if (weather.Hourly is not null)
            {
                for( int i = 0; i < 24; i++)
                {
                    await _db!.InsertAsync(new MeteoMaui()
                    {
                        Time = At(weather.Hourly?.Time, i),
                        Temperature_2m = At(weather.Hourly?.Temperature_2m,i),
                        Relative_humidity_2m = At(weather.Hourly?.Relative_humidity_2m,i),
                        Dew_point_2m = At( weather.Hourly?.Dew_point_2m,i),
                        Apparent_temperature = At(weather.Hourly?.Apparent_temperature,i),
                        Wind_speed_10m = At(weather.Hourly?.Wind_speed_10m,i),
                        Precipitation = At(weather.Hourly?.Precipitation,i),
                        Surface_pressure = At(weather.Hourly?.Surface_pressure,i),
                        Weather_code = At(weather.Hourly?.Weather_code,i)
                    });
                }
            }

            return x;
        }

        /// <summary>
        /// Retourne la liste des MeteoMaui
        /// </summary>
        /// <returns></returns>
        public async Task<List<MeteoMaui>> GetMeteoAsync()
        {
            await InitAsync();
            return await _db!.Table<MeteoMaui>().ToListAsync();
        }

        /// <summary>
        /// Retourne les unités de mesure 
        /// </summary>
        /// <returns></returns>
        public async Task<MeteoUnitMaui> GetMeteoUnitAsync()
        {
            await InitAsync();
            return await _db!.Table<MeteoUnitMaui>().FirstAsync();
        }
        #endregion


        #region pivate static method
        /// <summary>
        /// Gestion de l'avertissement CS8602 Déréfenrencement d'une éventuelle référence null
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="i"></param>
        /// <returns></returns>
        private static T? At<T>(List<T?>? list, int i) where T : struct
            => list is not null && i < list.Count ? list[i] : null;

        #endregion
    }
}
