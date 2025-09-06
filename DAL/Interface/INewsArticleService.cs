using System.Collections.Generic;
using DAL.Models;

namespace DAL.Interface
{
    public interface INewsArticleService
    {
        List<NewsArticle> Get();
        NewsArticle Get(int id);
        bool Create(NewsArticle article);
        bool Update(NewsArticle article);
        bool Delete(int id);
    }
}