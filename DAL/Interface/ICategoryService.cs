using System.Collections.Generic;
using DAL.Models;

namespace DAL.Interface
{
    public interface ICategoryService
    {
        List<Category> Get();
        Category Get(int id);
        bool Create(Category category);
        bool Update(Category category);
        bool Delete(int id);
    }
}