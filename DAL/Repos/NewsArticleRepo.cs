using DAL.Models;
using DAL.Interface;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace DAL.Repos
{
    public class NewsArticleRepo : INewsArticleService, IRepo<NewsArticle, int>
    {
        static NewsContext db;
        static NewsArticleRepo()
        {
            db = new NewsContext();
        }

        public List<NewsArticle> Get()
        {
            return db.NewsArticles.Include(a => a.Category).Include(a => a.NewsSource).ToList();
        }

        public NewsArticle Get(int id)
        {
            return db.NewsArticles.Include(a => a.Category).Include(a => a.NewsSource)
                .FirstOrDefault(a => a.Id == id);
        }

        public bool Create(NewsArticle article)
        {
            db.NewsArticles.Add(article);
            return db.SaveChanges() > 0;
        }

        public bool Update(NewsArticle article)
        {
            var existing = db.NewsArticles.Find(article.Id);
            db.Entry(existing).CurrentValues.SetValues(article);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var article = db.NewsArticles.Find(id);
            db.NewsArticles.Remove(article);
            return db.SaveChanges() > 0;
        }
    }
}