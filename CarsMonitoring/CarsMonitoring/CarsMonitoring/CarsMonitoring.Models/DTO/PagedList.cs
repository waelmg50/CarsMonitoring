using System.Collections.Generic;

namespace Locations.Models.DTO
{
    public class PagedList<T> : List<T>, IPagedList<T> where T : class
    {
        public PagedList(List<T> data, int totalCount, int totalPages) { AddRange(data); TotalCount = totalCount; TotalPages = totalPages; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
    }
}
