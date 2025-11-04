namespace PCBuilder
{
    public class Utilities
    {
        // Pomocná metoda pro parsování čísel
        public int ParseInt(string value)
        {
            if (string.IsNullOrEmpty(value)) return 0;

            // Dekódování HTML entit a odstranění whitespace
            value = System.Net.WebUtility.HtmlDecode(value);

            // Odstraní jednotky a parsuje číslo (zachová pouze číslice)
            string cleaned = new string(value.Where(c => char.IsDigit(c)).ToArray());
            return int.TryParse(cleaned, out int result) ? result : 0;
        }

    }
}
