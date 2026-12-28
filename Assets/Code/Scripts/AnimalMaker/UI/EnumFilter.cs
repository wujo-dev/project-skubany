using System;
using System.Collections.Generic;
using System.Data;
using Unity.VisualScripting.Antlr3.Runtime;

namespace YNQ.Filters
{
    
    public class EnumFilter<T>
    where T : Enum
    {
        public CategoryData data;
        public HashSet<T> filterSet;
        public Action<HashSet<T>> onFilterChanged;

        public EnumFilter()
        {
            filterSet = new();
        }
    }

    public static class EnumFilterUtilities
    {
        public static EnumFilter<T> CreateEnumFilter<T>(string name)
            where T : Enum
        {
            var filter = new EnumFilter<T>
            {
                filterSet = new()
            };

            filter.data = CategoryDataUtilities.CreateDataFromEnum(name, filter.filterSet, set => filter.onFilterChanged?.Invoke(set));

            return filter;
        }
    }
}

