using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;

namespace Gaois.Localizer
{
    /// <summary>
    /// Provides methods to determine whether a request path
    /// should be excluded from localisation processing.
    /// </summary>
    public static class ExcludedRouteProvider
    {
        private static readonly ConcurrentDictionary<string, Regex> RegexCache =
            new ConcurrentDictionary<string, Regex>(StringComparer.Ordinal);

        /// <summary>
        /// Validates that a given route is to be excluded from localization middleware processing
        /// </summary>
        /// <param name="excludedRoutes">A list of regex strings defining routes to be excluded from localization middleware processing</param>
        /// <param name="path">The request path</param>
        public static bool IsExcludedRoute(
            IList<string> excludedRoutes,
            PathString path)
        {
            if (excludedRoutes == null || excludedRoutes.Count == 0)
                return false;

            var pathValue = path.Value ?? string.Empty;

            foreach (var route in excludedRoutes)
            {
                var regex = RegexCache.GetOrAdd(
                    route,
                    pattern => new Regex(
                        pattern,
                        RegexOptions.Compiled,
                        TimeSpan.FromMilliseconds(100)));

                if (regex.IsMatch(pathValue))
                    return true;
            }

            return false;
        }
    }
}
