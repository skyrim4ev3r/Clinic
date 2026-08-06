using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Core.AppPagedList
{
    public class PagedList<T> //: List<T> 
    {
        public PagedList(List<T> items, int count, int pageNumber, int itemsCountPerPage)
        {
            TotalCount = count;
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)itemsCountPerPage);
            //AddRange(items);
            Items = items;
        }
        public List<T> Items { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }   
}
