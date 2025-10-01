using System.Collections.Generic;

namespace Locations.Models.DTO
{
    public interface IPagedList<T> : IList<T> where T : class
    {
        int TotalCount { get; set; }
        int TotalPages { get; set; }
    }
}
