using System.Collections.Generic;
using DAL.Models;

namespace DAL.Interface
{
    public interface INewsSourcesService
    {
        List<NewsSource> Get();
        NewsSource Get(int id);
        bool Create(NewsSource newsSource);
        bool Update(NewsSource newsSource);
        bool Delete(int id);
    }
}