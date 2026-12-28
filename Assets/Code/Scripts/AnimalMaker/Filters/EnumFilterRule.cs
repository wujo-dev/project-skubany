using System;
using System.Collections.Generic;
using System.Linq;

namespace YNQ.Filters
{
    public class EnumFilterRule<T> : AFilterRule<T>
        where T : Enum
    {
        public HashSet<T> filterSet;

        public override IEnumerable<T> Filter(IEnumerable<T> query) 
            => query.Where(element => filterSet.Contains(element));
    }
}