using KronoGeo_Api.Interface.Service;
using KronoGeo_Api.Models;
using KronoGeo_Api.Models.Infrastructure.Http.ApiExterne.Model.Api.Meteo;
using KronoGeo_Api.Models.Model.DTO;
using KronoGeo_Blazor.Client.Infrastructure.Service;
using Mapsui.UI.Blazor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.EntityFrameworkCore.ValueGeneration;
using Microsoft.JSInterop;
using System.Linq;
using System.Security.Claims;

namespace KronoGeo_Blazor.Client.Pages
{
    [Authorize]
    public class MapBase : ComponentBase
    {
        #region private inject properties
        [Inject]
        private IServiceHttpClientAssembly? _serviceHttp { get; set; } = default;
        [Inject]
        private AuthenticationStateProvider? _authenticationStateProvider { get; set; } = default;
        [Inject]
        private IMapStateService? _mapState { get; set; } = default;
        /// <summary>
        /// Service pour l'affichage des notifications toast
        /// </summary>
        [Inject]
        private ToastsService? _toastService { get; set; } = default;
        // -- service pour lancer des method javascript
        [Inject]
        private IJSRuntime? _iJSRuntime { get; set; } = default;
        [Inject]
        private NavigationManager? _navigationManager { get; set; } = default;
        #endregion

        #region protected properties view
        protected bool IsLoading { get; set; } = false;
        // -- recherche dans les groupes de localisations
        protected string Search { get; set; } = string.Empty;
        /// <summary>
        /// indique si la carte est ouverte ou non
        /// </summary>
        protected bool IsMapOpen { get; set; } = true;
        /// <summary>
        /// liste des groupes de localisation de l'utilisateur connecté
        /// par page de 10 éléments par défaut
        /// avec le filtre search ou non
        /// </summary>
        protected IEnumerable<LocalisationGroup>? DataOnView => _filterLocalisationGroup?
            .OrderByDescending(lg => lg.Date).Skip((PageActuel - 1) * _pageSize).Take(_pageSize).ToList();

        /// <summary>
        /// Id de Localsiation Group sélectionné pour l'affichage des localisations 
        /// & pour la supression
        /// </summary>
        protected LocalisationGroup? SelectedGroup { get; set; }
        // -- pagination calcul
        protected int PageActuel = 1;

        /// <summary>
        /// nombre total de page pour la pagination
        /// nombre / pageSize + 1 si reste > 0 calcul avec le modulo
        /// </summary>
        protected int TotalPages =>
            (_filterLocalisationGroup?.Count ?? 0) / _pageSize + ((_filterLocalisationGroup?.Count ?? 0) % _pageSize > 0 ? 1 : 0);

        /// <summary>
        /// indique si le bouton précédent est désactivé ou non
        /// </summary>
        protected bool DisabledPreviousPage => PageActuel <= 1;
        /// <summary>
        /// indique si le bouton suivant est désactivé ou non
        /// </summary>
        protected bool DisabledNextPage => PageActuel >= TotalPages;
        /// <summary>
        /// nombre de boutons numériques visibles pour la pagination
        /// </summary>
        protected int VisibleNumericButtonCount { get; set; } = 3;
        /// <summary>
        /// Affichage de la partie météo
        /// </summary>
        protected bool IsLoadedMeteo { get; set; } = false; 
        protected string MeteoIcon => SelectedIconMeteo(IsLoadedMeteo);
        #endregion

        #region private properties
        /// <summary>
        /// data de localisation group de l'utilisateur connecté
        /// </summary>
        private List<LocalisationGroup>? _localisationGroup { get; set; } = [];

        private List<LocalisationGroup>? _filterLocalisationGroup { get; set; } = [];

        // -- nombre d'éléments par page
        private readonly int _pageSize = 10;
        #endregion

        #region protected override method
        protected async override Task OnInitializedAsync()
        {
            IsLoading = true; // -- mise en place du loader trop rapide le chargement
            await GetLoadGroupLocationAsync();

            // -- initialisation du filter List avec tous les enregistrements
            _filterLocalisationGroup = _localisationGroup;

            await base.OnInitializedAsync();
        }

        protected override void OnAfterRender(bool firstRender)
        {
            if (firstRender)
            {
                IsLoading = false;
                StateHasChanged();
            }
            base.OnAfterRender(firstRender);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {   
            if (_iJSRuntime is not null) 
            {
                await _iJSRuntime.InvokeVoidAsync("initTooltips");
            }

            await base.OnAfterRenderAsync(firstRender);
        }
        #endregion

        #region public method event
        /// <summary>
        /// Method qui filtre les datas dans la collection 
        /// </summary>
        /// <returns></returns>
        protected async Task FilterSearch()
        {
            PageActuel = 1;
            _filterLocalisationGroup = _localisationGroup?.Where(w => w.Name.Contains(Search, StringComparison.OrdinalIgnoreCase)).ToList();
            if (_mapState is not null)
                await _mapState.OpenMapwithLocalisations(null);

            if (_iJSRuntime is not null)
                await _iJSRuntime.InvokeVoidAsync("fermerAccordeon", "accordionGroupLocation");
            
            
        }
        #endregion

        #region protected method

        protected async Task PreviousPage()
        {
            if (PageActuel > 1)
            {
                PageActuel--;
                await ChangePage(PageActuel);
            }
        }

        protected async Task NextPage()
        {
            if (PageActuel < TotalPages)
            {
                PageActuel++;
                await ChangePage(PageActuel);
            }
        }

        protected async Task ChangePage(int page)
        {
            if (DataOnView is null || _localisationGroup is null ) return;
            if (_mapState is not null)
                await _mapState.OpenMapwithLocalisations(null); // -- initialise la Map
            PageActuel = page;
            StateHasChanged();
        }

        /// <summary>
        /// charge la liste de localisations pour idgrouplocalisation données
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        protected async Task ChargeLocationsOnMap(LocalisationGroup group)
        {
            try
            {
                // -- initialisation du select localisationgroup 
                SelectedGroup = null;
                IsMapOpen = true;
                IsLoadedMeteo = false; // -- non affichage de la météo par défaut

                if (_serviceHttp is null)
                {
                    if (_toastService is not null)
                        // -- affichage d'un message de succès
                        await _toastService.ErreurAsync("Le service de récupération des localisations est indisponible.");
                    return;
                }

                var result = await _serviceHttp.GetLocalisationsByIdAsync(group.Id);
                /*if(result.IsUnauthorized)
                {
                    // -- logout si unauthorized
                    _navigationManager?.NavigateTo($"Account/Logout", forceLoad: true);
                }*/
                
                if (result.IsSuccess)
                    group.Localisations = result.LocalisationGroupDTO?.Localisations?.Select(l => l.Get()).ToList();
                else
                {
                    if (_toastService is not null)
                        // -- affichage d'un message d'erreur
                        await _toastService.ErreurAsync(result.Message ?? "Erreur lors de la récupération de la liste de localisations.");
                }

                if (group is null || group.Localisations is null || group.Localisations.Count == 0) return;
                // -- programmer la récupération des localisations recharger du serveur
                // pour éviter les problèmes de mémoire si l'utilisateur a beaucoup de localisations
                _mapState?.OpenMapwithLocalisations(group.Localisations);
                SelectedGroup = group;

            }
            catch
            {
                if (_toastService is not null)
                    // -- affichage d'un message de succès
                    await _toastService.ErreurAsync("Le service de récupération des localisations est indisponible ou erreur interne.");
            }
        }
        /// <summary>
        /// ouvre le formulaire d'édition du groupe de localisation
        /// </summary>
        /// <param name="localisationGroup"></param>
        protected void EditLocalisation(LocalisationGroup localisationGroup)
        {
            SelectedGroup = localisationGroup;
            IsMapOpen = false;

            StateHasChanged();
        }

        /// <summary>
        /// Supprime le group de localisation
        /// </summary>
        /// <param name="localisationGroup"></param>
        protected async Task DeleteLocalisation(LocalisationGroup localisationGroup)
        {
            try
            {
                if (_serviceHttp is null)
                {
                    if (_toastService is not null)
                        // -- affichage d'un message de succès
                        await _toastService.ErreurAsync("Le service de récupération des localisations est indisponible.");
                    return;
                }
                SelectedGroup = localisationGroup;

                var localisationGroupdto = new LocalisationGroupDTO
                {
                    Id = SelectedGroup.Id,
                    Date = SelectedGroup.Date,
                    ApplicationUserId = SelectedGroup.ApplicationUserId,
                    Localisations = SelectedGroup.Localisations?.Select(l => l.GetDTO()).ToList(),
                    Name = SelectedGroup.Name,
                    RouteTelemetry = SelectedGroup.RouteTelemetry is null ? null :
                        new RouteTelemetryDTO
                        {
                            Id = SelectedGroup.RouteTelemetry.Id,
                            AverageSpeed = SelectedGroup.RouteTelemetry.AverageSpeed,
                            DateTimeBegin = SelectedGroup.RouteTelemetry.DateTimeBegin,
                            DateTimeEnd = SelectedGroup.RouteTelemetry.DateTimeEnd,
                            Distance = SelectedGroup.RouteTelemetry.Distance,
                            DistanceUnit = SelectedGroup.RouteTelemetry.DistanceUnit,
                            NegativeElevationGain = SelectedGroup.RouteTelemetry.NegativeElevationGain,
                            PositiveElevationGain = SelectedGroup.RouteTelemetry.PositiveElevationGain,
                            TotalLocalisations = SelectedGroup.RouteTelemetry.TotalLocalisations,
                            TotalTime = SelectedGroup.RouteTelemetry.TotalTime,
                            TotalTimePaused = SelectedGroup.RouteTelemetry.TotalTimePaused
                        },
                    Meteo = SelectedGroup.Meteo is null ? null :
                        SelectedGroup.Meteo.ToMeteoDTO()
                };

                
                var result = await _serviceHttp.DeleteLocalisationGroupAsync(localisationGroupdto);
                if (result.Retour)
                {
                    _localisationGroup?.Remove(localisationGroup);
                    await FilterSearch();
                    SelectedGroup = null;
                    _mapState?.OpenMapwithLocalisations(null); // -- initialise la Map
                    StateHasChanged();
                    if (_toastService is not null)
                        // -- affichage d'un message de succès
                        await _toastService.SuccesAsync("Supression réussie.");
                }
                else if ( result.IsUnauthorized )
                {   // -- logout si unauthorized
                    _navigationManager?.NavigateTo($"Account/Logout", forceLoad: true);
                }
                else
                    if (_toastService is not null)
                        // -- affichage d'un message de supression impossible
                        await _toastService.AvertissementAsync("Supression impossible.");
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                if (_toastService is not null)
                    // -- affichage d'un message de erreur
                    await _toastService.ErreurAsync("Une erreur est survenue lors de la supression de la locaisaiotn groupe.");
            }   
        }

        /// <summary>
        /// ferme le formulaire d'édition du groupe de localisation et réaffiche la carte
        /// </summary>
        protected void CloseEditLocalisation()
        {
            //SelectedGroup = null;
            IsMapOpen = true;
            StateHasChanged();
        }

        /// <summary>
        /// method utiliser pour enregistrer édition de la localisation group
        /// </summary>
        /// <returns></returns>
        protected async Task SaveLocalisationGroup()
        {
            try
            {
                if (_serviceHttp is null)
                {
                    if (_toastService is not null)
                        // -- affichage d'un message de succès
                        await _toastService.ErreurAsync("Le service d'enregistrement est indisponible.");
                    return;
                }

                if ( SelectedGroup is null ) {
                    return;
                }

                var localisationGroup = new LocalisationGroupDTO {
                    Id = SelectedGroup.Id,
                    Date = SelectedGroup.Date,
                    ApplicationUserId = SelectedGroup.ApplicationUserId,
                    Localisations = SelectedGroup.Localisations?.Select(l => l.GetDTO()).ToList(),
                    Name = SelectedGroup.Name,
                    RouteTelemetry = SelectedGroup.RouteTelemetry is null ? null :
                        new RouteTelemetryDTO
                        {
                            Id = SelectedGroup.RouteTelemetry.Id,
                            AverageSpeed = SelectedGroup.RouteTelemetry.AverageSpeed,
                            DateTimeBegin = SelectedGroup.RouteTelemetry.DateTimeBegin,
                            DateTimeEnd = SelectedGroup.RouteTelemetry.DateTimeEnd,
                            Distance = SelectedGroup.RouteTelemetry.Distance,
                            DistanceUnit = SelectedGroup.RouteTelemetry.DistanceUnit,
                            NegativeElevationGain = SelectedGroup.RouteTelemetry.NegativeElevationGain,
                            PositiveElevationGain = SelectedGroup.RouteTelemetry.PositiveElevationGain,
                            TotalLocalisations = SelectedGroup.RouteTelemetry.TotalLocalisations,
                            TotalTime = SelectedGroup.RouteTelemetry.TotalTime,
                            TotalTimePaused = SelectedGroup.RouteTelemetry.TotalTimePaused
                        },
                    Meteo = SelectedGroup.Meteo is null ? null : SelectedGroup.Meteo.ToMeteoDTO()
                };

                var result = await _serviceHttp.UpdateLocalisationGroupAsync(localisationGroup);
                if (result.IsSuccess)
                {
                    if (_toastService is not null)
                        // -- affichage d'un message d'erreur
                        await _toastService.SuccesAsync("L'enregistrement effectué.");
                }else if( result.IsUnauthorized )
                {   // -- logout si unauthorized
                    _navigationManager?.NavigateTo($"Account/Logout", forceLoad: true);
                }
                else
                {
                    if (_toastService is not null)
                        // -- affichage d'un message d'erreur
                        await _toastService.ErreurAsync(result.Message ?? "Erreur lors de la récupération de la liste de localisations.");
                }

                StateHasChanged();
            }
            catch
            {
                if (_toastService is not null)
                    // -- affichage d'un message de succès
                    await _toastService.ErreurAsync("Le service d'enregistrement est indisponible ou erreur interne.");
                return;
            }
        }

        /// <summary>
        /// Permet la visualisation de la météo
        /// </summary>
        protected void LoadMeteoView()
        {
            if (SelectedGroup is not null && SelectedGroup.Meteo is not null && !IsLoadedMeteo )
            {
                IsLoadedMeteo = true;
                StateHasChanged();
            }
            else if(SelectedGroup is not null && SelectedGroup.Meteo is not null && IsLoadedMeteo)
            {
                IsLoadedMeteo = false;
                StateHasChanged();  
            }   
        }

        #endregion

        #region private method 
        /// <summary>
        /// method qui va rechercher les groupes de localisation de l'utilisateur connecté
        /// </summary>
        /// <returns></returns>
        private async Task GetLoadGroupLocationAsync()
        {
            try
            {
                if (_serviceHttp is not null && _authenticationStateProvider is not null)
                {
                    // -- récupération de l'utilisateur connecté pour récupérer les groupes de localisation
                    //var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
                    // -- récupération du claim NameIdentifier pour récupérer l'id de l'utilisateur
                    //var user = authState.User.Identities.FirstOrDefault()?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
                    var result = await _serviceHttp.GetUserGroupLocalisationAsync();

                    if (result.IsUnauthorized)
                    {
                        // -- logout si unauthorized
                        _navigationManager?.NavigateTo($"Account/Logout", forceLoad: true);
                    }
                    _localisationGroup = result?.GroupsDTO?
                        .Select(lg => new LocalisationGroup()
                        {
                            Id = lg.Id,
                            ApplicationUserId = lg.ApplicationUserId,
                            Date = lg.Date,
                            Name = lg.Name,
                            RouteTelemetry = lg.RouteTelemetry?.Get() ?? null,
                            Localisations = lg.Localisations?.Select(l => l.Get()).ToList(),
                            Meteo = lg.Meteo?.ToMeteo() ?? null
                        }).ToList();
                }
            }
            catch
            {
                if (_toastService is not null)
                    // -- affichage d'un message de succès
                    await _toastService.ErreurAsync("Le service de récupération des localisations est indisponible.");
            }
            
        }

        /// <summary>
        /// Affichage de icone météo selon le code météo
        /// A revoir pas le temps aujourd'hui
        /// </summary>
        /// <param name="isLoadedMeteo"></param>
        /// <returns></returns>
        private string SelectedIconMeteo(bool isLoadedMeteo)
        {
            string result = string.Empty;

            if (SelectedGroup is null || SelectedGroup.Meteo is null) return result;

            if (isLoadedMeteo) return result = "bi bi-globe-americas";
            
            result =  SelectedGroup.Meteo.Weather_code switch
            {
                (WeatherCode)0 => "bi bi-sun-fill",
                (WeatherCode)1 => "bi bi-cloud-sun-fill",
                (WeatherCode)2 => "bi bi-cloud-sun-fill",
                (WeatherCode)3 => "bi bi-cloud-sun-fill",
                (WeatherCode)45 => "bi bi-cloud-fog2-fill",
                (WeatherCode)48 => "bi bi-cloud-haze2-fill",
                (WeatherCode)51 => "bi bi-cloud-drizzle-fill",
                (WeatherCode)53 => "bi bi-cloud-drizzle-fill",
                (WeatherCode)55 => "bi bi-cloud-drizzle-fill",
                (WeatherCode)56 => "bi bi-cloud-haze2-fill",
                (WeatherCode)57 => "bi bi-cloud-haze2-fill",
                (WeatherCode)61 => "bi bi-cloud-drizzle-fill",
                (WeatherCode)63 => "bi bi-cloud-hail-fill",
                (WeatherCode)65 => "bi bi-cloud-rain-heavy-fill",
                (WeatherCode)66 => "bi bi-cloud-sleet-fill",
                (WeatherCode)67 => "bi bi-cloud-sleet-fill",
                (WeatherCode)71 => "bi bi-cloud-snow-fill",
                (WeatherCode)73 => "bi bi-cloud-snow-fill",
                (WeatherCode)75 => "bi bi-cloud-snow-fill",
                (WeatherCode)77 => "bi bi-cloud-snow-fill",
                (WeatherCode)80 => "bi bi-cloud-rain-fill",
                (WeatherCode)81 => "bi bi-cloud-rain-fill",
                (WeatherCode)82 => "bi bi-cloud-rain-fill",
                (WeatherCode)85 => "bi bi-cloud-snow-fill",
                (WeatherCode)86 => "bi bi-cloud-snow-fill",
                (WeatherCode)95 => "bi bi-cloud-lightning-fill",
                (WeatherCode)96 => "bi bi-cloud-lightning-rain-fill",
                (WeatherCode)97 => "bi bi-cloud-lightning-fill",
                (WeatherCode)99 => "bi bi-cloud-lightning-rain-fill",
                _ => string.Empty,
            };

            return result;
        }
        #endregion

    }
}
