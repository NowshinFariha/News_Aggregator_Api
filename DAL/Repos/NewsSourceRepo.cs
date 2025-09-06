using DAL.Models;
using DAL.Interface;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class NewsSourceRepo : INewsSourcesService, IRepo<NewsSource, int>
    {
        static NewsContext newsContext;
        static NewsSourceRepo()
        {
            newsContext = new NewsContext();
        }

        public List<NewsSource> Get()
        {
            return newsContext.NewsSources.ToList();
        }
        public NewsSource Get(int id)
        {
            return newsContext.NewsSources.Find(id);
        }
        public bool Create(NewsSource newsSource)
        {
            newsContext.NewsSources.Add(newsSource);
            return newsContext.SaveChanges() > 0;
        }
        public bool Update(NewsSource newsSource)
        {
            var exnewsSource = newsContext.NewsSources.Find(newsSource.Id);
            newsContext.Entry(exnewsSource).CurrentValues.SetValues(newsSource);
            return newsContext.SaveChanges() > 0;
        }
        public bool Delete(int id)
        {
            var newsSource = Get(id);
            newsContext.NewsSources.Remove(newsSource);
            return newsContext.SaveChanges() > 0;
        }
    }
}