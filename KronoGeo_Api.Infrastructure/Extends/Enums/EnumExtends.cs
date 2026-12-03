using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace KronoGeo_Api.Infrastructure.Extends.Enums
{
    public static class EnumExtends
    {
        extension(Enum emum )
        {
            /// <summary>
            /// Récupère la description des valeurs des enum
            /// </summary>
            /// <param name="valeur"></param>
            /// <returns></returns>
            public static string GetDescription(Enum valeur)
            {
                var champ = valeur.GetType().GetField(valeur.ToString());
                var attribut = champ?.GetCustomAttribute<DescriptionAttribute>();
                return attribut?.Description ?? valeur.ToString();
            }
        }
        
    }
}
