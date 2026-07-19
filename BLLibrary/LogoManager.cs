using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLibrary
{
    public static class LogoManager
    {
        public static string GetLogoUrl(string mosadCode)
        {
            // Base URL for logos
            string baseUrl = "https://appcross.clalit.org.il/taharweb/SitePics/";

            // Mapping mosad codes to logo filenames
            var logoMapping = new Dictionary<string, string>
        {
            { "200000", "logoH264.gif" },
            { "210000", "logoH291.gif" },
            { "220000", "logoH281.gif" },
            { "230000", "logoH332.gif" },
            { "240000", "logoH322.gif" },
            { "260000", "logoH277.gif" },
            { "280000", "logoH297.gif" },
            { "290000", "logoH341.gif" },
            { "600000", "logoH262.gif" },
            { "610000", "logoH258.gif" },
            { "640000", "logoH260.gif" },
            { "690000", "logoH263.gif" },
            { "860000", "LogoMOR.JPG" }
        };

            // Check if the mosad code exists in the mapping
            if (logoMapping.ContainsKey(mosadCode))
            {
                return baseUrl + logoMapping[mosadCode];
            }

            // Default logo URL for mosad codes not found in the mapping
            return baseUrl + "defaultLogo.jpg";
        }
    }



}
