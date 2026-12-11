#nullable enable
using System.Text.RegularExpressions;

namespace Haiven.Sdk
{
    internal static class EnvironmentIds
    {
        // The decimal App ID followed by a 12-character Crockford code.
        private static readonly Regex Pattern =
            new Regex(@"^([1-9][0-9]{5,15})-[0-9a-hjkmnp-tv-z]{12}\z", RegexOptions.CultureInvariant);

        internal static string? AppIdPrefix(string? environmentId)
        {
            var match = Pattern.Match(environmentId ?? "");
            return match.Success ? match.Groups[1].Value : null;
        }
    }
}
