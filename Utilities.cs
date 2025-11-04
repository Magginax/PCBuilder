namespace PCBuilder
{
    /// <summary>
    /// Pomocné utility metody pro celou aplikaci
    /// </summary>
    public static class Utilities
    {
        /// <summary>
        /// Parsuje číselnou hodnotu z textového řetězce, odstraní jednotky a HTML entity
        /// </summary>
        /// <param name="value">Text obsahující číselnou hodnotu (např. "850 W", "16 GB")</param>
        /// <returns>Parsované číslo nebo 0 pokud parsování selhalo</returns>
        public static int ParseInt(string value)
        {
            if (string.IsNullOrEmpty(value)) return 0;

            // Dekódování HTML entit a odstranění whitespace
            value = System.Net.WebUtility.HtmlDecode(value);

            // Odstraní jednotky a parsuje číslo (zachová pouze číslice)
            string cleaned = new string(value.Where(c => char.IsDigit(c)).ToArray());
            return int.TryParse(cleaned, out int result) ? result : 0;
        }

        /// <summary>
        /// Validuje URL adresu a kontroluje zda patří k podporovaným e-shopům
        /// </summary>
        /// <param name="url">URL adresa k validaci</param>
        /// <returns>True pokud je URL validní, jinak false</returns>
        public static bool IsValidUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult))
                return false;

            return uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps;
        }

        /// <summary>
        /// Kontroluje zda URL patří k podporovaným e-shopům
        /// </summary>
        /// <param name="url">URL adresa k ověření</param>
        /// <returns>True pokud e-shop je podporován</returns>
        public static bool IsSupportedShop(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            var uri = new Uri(url);
            var supportedDomains = new[] { "alza.cz", "www.alza.cz" };

            return supportedDomains.Any(domain =>
                uri.Host.Equals(domain, StringComparison.OrdinalIgnoreCase));
        }
    }
}
