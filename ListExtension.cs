using System;
using System.Collections.Generic;
using System.Linq;

namespace VehicleInspection.ListExtension
{
    public static class ListExtension
    {
        public static IEnumerable<T> GetMoreThanOnceRepeated<T>(this IEnumerable<T> extList, Func<T, object> groupProps) where T : class
        {
            // Return only the second and next reptition
            return extList
                .GroupBy(groupProps)
                .SelectMany(z => z.Skip(1)); // Skip the first occur and return all the others that repeats
        }
        public static IEnumerable<T> GetAllRepeated<T>(this IEnumerable<T> extList, Func<T, object> groupProps) where T : class
        {
            // Get All the lines that has repeating
            return extList
                .GroupBy(groupProps)
                .Where(z => z.Count() > 1) // Filter only the distinct one
                .SelectMany(z => z); // All in where has to be retuned
        }
    }
}
