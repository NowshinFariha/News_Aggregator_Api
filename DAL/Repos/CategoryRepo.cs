using DAL.Models;
using DAL.Interface;
using System.Collections.Generic;
using System.Linq;

namespace DAL.Repos
{
    public class CategoryRepo : ICategoryService, IRepo<Category, int>
    {
        static NewsContext db;
        static CategoryRepo()
        {
            db = new NewsContext();
        }

        public List<Category> Get()
        {
            return db.Categories.ToList();
        }

        public Category Get(int id)
        {
            return db.Categories.Find(id);
        }

        public bool Create(Category category)
        {
            db.Categories.Add(category);
            return db.SaveChanges() > 0;
        }

        public bool Update(Category category)
        {
            var existing = db.Categories.Find(category.Id);
            db.Entry(existing).CurrentValues.SetValues(category);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var category = db.Categories.Find(id);
            db.Categories.Remove(category);
            return db.SaveChanges() > 0;
        }
    }
}