using AutoMapper;
using DAL.Models;
using DAL.Repos;
using System.Collections.Generic;
using BLL.DTOs;
using DAL;

namespace BLL.Services
{
    public class CategoryService 
    {
        private readonly CategoryRepo _categoryRepo;

        public CategoryService()
        {
             _categoryRepo = new CategoryRepo();
        }

        public static  List<CategoryDTO> Get()
        {
            var category = DataAccessFactory.CategoryRepoDataAccess().Get();
            var cfg = new MapperConfiguration(c => {
                c.CreateMap<Category, CategoryDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<CategoryDTO>>(category);
            return mapped;
        }

        public static List<CategoryDTO> Get(int id)
        {
            var category = DataAccessFactory.CategoryRepoDataAccess().Get(id);
            var cfg = new MapperConfiguration(c => {
                c.CreateMap<Category, CategoryDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<CategoryDTO>>(category);
            return mapped;
        }

        public static bool Create(CategoryDTO dto, out List<System.ComponentModel.DataAnnotations.ValidationResult> validationResults)
        {
            validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var context = new System.ComponentModel.DataAnnotations.ValidationContext(dto, null, null);
            if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dto, context, validationResults, true))
                return false;

            var cfg = new AutoMapper.MapperConfiguration(c =>
            {
                c.CreateMap<CategoryDTO, Category>();
            });
            var mapper = new AutoMapper.Mapper(cfg);
            var category = mapper.Map<Category>(dto);

            return DAL.DataAccessFactory.CategoryRepoDataAccess().Create(category);
        }

        public static bool Update(CategoryDTO dto, out List<System.ComponentModel.DataAnnotations.ValidationResult> validationResults)
        {
            validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var context = new System.ComponentModel.DataAnnotations.ValidationContext(dto, null, null);
            if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dto, context, validationResults, true))
                return false;

            var cfg = new AutoMapper.MapperConfiguration(c =>
            {
                c.CreateMap<CategoryDTO, Category>();
            });
            var mapper = new AutoMapper.Mapper(cfg);
            var category = mapper.Map<Category>(dto);

            return DAL.DataAccessFactory.CategoryRepoDataAccess().Update(category);
        }

        public static bool Delete(int id)
        {
            return DAL.DataAccessFactory.CategoryRepoDataAccess().Delete(id);
        }
    }
}