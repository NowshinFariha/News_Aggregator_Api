using DAL.Interface;
using DAL.Repos;
using DAL.Models;

namespace DAL
{
    public class DataAccessFactory
    {
        public static ICategoryService CategoryDataAccess()
        {
            return new CategoryRepo();
        }

        public static INewsArticleService NewsArticleDataAccess()
        {
            return new NewsArticleRepo();
        }

        public static INewsSourcesService NewsSourceDataAccess()
        {
            return new NewsSourceRepo();
        }

        // Generic Repo accessors
        public static IRepo<Category, int> CategoryRepoDataAccess()
        {
            return new CategoryRepo();
        }

        public static IRepo<NewsArticle, int> NewsArticleRepoDataAccess()
        {
            return new NewsArticleRepo();
        }

        public static IRepo<NewsSource, int> NewsSourceRepoDataAccess()
        {
            return new NewsSourceRepo();
        }
    }
}