using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace YNQ.Filters
{
    public class FilterData
    {
        public readonly EnumFilter<EAnimalSpecies> speciesFilter;
        public readonly EnumFilter<EPartCategory> partCategoriesFilter;

        public event Action OnDataChanged;

        public FilterData(EnumFilter<EAnimalSpecies> speciesFilter, EnumFilter<EPartCategory> partCategoriesFilter)
        {
            this.speciesFilter = speciesFilter;
            this.partCategoriesFilter = partCategoriesFilter;

            this.speciesFilter.onFilterChanged += _ => OnDataChanged?.Invoke();
            this.partCategoriesFilter.onFilterChanged += _ => OnDataChanged?.Invoke();

        }

        public List<Func<AnimalPartData, bool>> CreateFilters()
        {
            var filters = new List<Func<AnimalPartData, bool>>();

            if (speciesFilter.filterSet.Count > 0)
            {
                filters.Add(data => data.SpeciesPoints.Keys.Any(speciesFilter.filterSet.Contains));
            }

            if (partCategoriesFilter.filterSet.Count > 0)
            {
                filters.Add(data => partCategoriesFilter.filterSet.Contains(data.Category));
            }

            return filters;
        }
    }
}