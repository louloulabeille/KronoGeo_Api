using KronoGeo_Api.Interface.Service;
using KronoGeo_Api.Models;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace KronoGeo_Api.Infrastructure.Service.Map
{
    /// <summary>
    /// classe permet de gérer l'état de la map et de passer les localisations vers la map
    /// </summary>
    public class MapStateService : IMapStateService
    {
        public IEnumerable<Localisation>? CurrentLocalisations { get; set; }

        //public event Action? OnOpenRequested;
        public event Func<Task>? OnOpenRequested;

        /// <summary>
        /// methode pour charger les localisations au niveau de la map
        /// et lance les intructions de event
        /// </summary>
        /// <param name="localisations"></param>
        public async Task OpenMapwithLocalisations(IEnumerable<Localisation>? localisations)
        {
            CurrentLocalisations = localisations;
            if(OnOpenRequested is not null)
                await OnOpenRequested.Invoke();
        }

        /// <summary>
        /// désabonnement
        /// </summary>
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
