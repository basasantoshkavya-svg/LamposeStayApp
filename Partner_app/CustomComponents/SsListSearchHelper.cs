using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Partner_app.CustomComponents
{
    public static class SsListSearchHelper
    {
        /// <summary>
        /// Dynamically filters a list of objects by the given search text and property names.
        /// </summary>
        public static List<T> Filter<T>(IEnumerable<T> source, string searchText, params string[] propertyNames)
        {
            if (string.IsNullOrWhiteSpace(searchText) || propertyNames == null || propertyNames.Length == 0)
                return source.ToList();

            var lowerSearch = searchText.ToLowerInvariant();

            return source.Where(item =>
                propertyNames.Any(prop =>
                {
                    var property = typeof(T).GetProperty(prop, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                    if (property == null) return false;
                    var value = property.GetValue(item)?.ToString();
                    return !string.IsNullOrEmpty(value) && value.ToLowerInvariant().Contains(lowerSearch);
                })
            ).ToList();
        }

        /// <summary>
        /// Dynamically filters a list of objects by the given search text, searching all string properties.
        /// </summary>
        public static List<T> Filter<T>(IEnumerable<T> source, string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return source.ToList();

            var stringProperties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.PropertyType == typeof(string))
                .Select(p => p.Name)
                .ToArray();

            return Filter(source, searchText, stringProperties);
        }
    }
}