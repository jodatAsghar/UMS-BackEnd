namespace FMSolution.Utils
{
    public class WBSDecoder
    {
        private string WBSCode = "";
        public WBSDecoder(string wbs)
        {
            this.WBSCode = wbs;

        }

        private static string GetSubstring(string input, int startIndex, int length)
        {
            // If input is null or empty, return empty string
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // If the requested length exceeds the string length, return the maximum available
            if (startIndex + length > input.Length)
                return input.Substring(0, input.Length);

            return input.Substring(startIndex, length);
        }

        public  Dictionary<string, string> ParseLocationCode(string input)
        {
            var result = new Dictionary<string, string>
            {
                ["country"] = GetSubstring(input, 0, 2),
                ["region"] = GetSubstring(input, 0, 4),
                ["munciplity"] = GetSubstring(input, 0, 6),
                ["district"] = GetSubstring(input, 0, 9),
                ["facility"] = GetSubstring(input, 0, 12),
                ["building"] = GetSubstring(input, 0, 14),
                ["level"] = GetSubstring(input, 0, 16),
                ["space"] = GetSubstring(input, 0, 19),
                ["asset"] = GetSubstring(input, 0, 23)
            };

            return result;
        }
    }
}
