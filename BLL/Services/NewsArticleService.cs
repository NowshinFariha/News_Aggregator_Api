using AutoMapper;
using BLL.DTOs;
using DAL;
using DAL.Models;
using DAL.Repos;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    public class NewsArticleService 
    {
        private readonly NewsArticleRepo _newsArticleRepo;

        public NewsArticleService()
        {
            _newsArticleRepo = new NewsArticleRepo();
        }

        public static List<NewsArticleDTO> Get()
        {
            var article = DataAccessFactory.NewsArticleRepoDataAccess().Get();
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<NewsArticle, NewsArticleDTO>()
                    .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
                    .ForMember(dest => dest.NewsSourceName, opt => opt.MapFrom(src => src.NewsSource != null ? src.NewsSource.Name : null));
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<NewsArticleDTO>(article);
            // Return as a list to match your requested signature
            return new List<NewsArticleDTO> { mapped };
        }

        public static List<NewsArticleDTO> Get(int id)
        {
            var article = DAL.DataAccessFactory.NewsArticleRepoDataAccess().Get(id);
            var cfg = new AutoMapper.MapperConfiguration(c =>
            {
                c.CreateMap<NewsArticle, NewsArticleDTO>()
                    .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null))
                    .ForMember(dest => dest.NewsSourceName, opt => opt.MapFrom(src => src.NewsSource != null ? src.NewsSource.Name : null));
            });
            var mapper = new AutoMapper.Mapper(cfg);
            var mapped = mapper.Map<NewsArticleDTO>(article);
            return new List<NewsArticleDTO> { mapped };
        }

        public static bool Create(NewsArticleDTO dto, out List<System.ComponentModel.DataAnnotations.ValidationResult> validationResults)
        {
            validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var context = new System.ComponentModel.DataAnnotations.ValidationContext(dto, null, null);
            if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dto, context, validationResults, true))
                return false;

            // Map DTO to Entity using AutoMapper
            var cfg = new AutoMapper.MapperConfiguration(c =>
            {
                c.CreateMap<NewsArticleDTO, NewsArticle>();
            });
            var mapper = new AutoMapper.Mapper(cfg);
            var article = mapper.Map<NewsArticle>(dto);

            // Set Category and NewsSource from names (assuming you have access to their repos)
            var category = DAL.DataAccessFactory.CategoryRepoDataAccess().Get()
                .FirstOrDefault(c => c.Name == dto.CategoryName);
            var newsSource = DAL.DataAccessFactory.NewsSourceRepoDataAccess().Get()
                .FirstOrDefault(n => n.Name == dto.NewsSourceName);

            if (category == null)
                validationResults.Add(new System.ComponentModel.DataAnnotations.ValidationResult("Invalid CategoryName"));
            if (newsSource == null)
                validationResults.Add(new System.ComponentModel.DataAnnotations.ValidationResult("Invalid NewsSourceName"));

            if (validationResults.Count > 0)
                return false;

            article.CategoryId = category.Id;
            article.Category = category;
            article.NewsSource = newsSource;

            return DAL.DataAccessFactory.NewsArticleRepoDataAccess().Create(article);
        }

        public static bool Update(NewsArticleDTO dto, out List<System.ComponentModel.DataAnnotations.ValidationResult> validationResults)
        {
            validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var context = new System.ComponentModel.DataAnnotations.ValidationContext(dto, null, null);
            if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dto, context, validationResults, true))
                return false;

            // Map DTO to Entity using AutoMapper
            var cfg = new AutoMapper.MapperConfiguration(c =>
            {
                c.CreateMap<NewsArticleDTO, NewsArticle>();
            });
            var mapper = new AutoMapper.Mapper(cfg);
            var article = mapper.Map<NewsArticle>(dto);

            // Set Category and NewsSource from names
            var category = DAL.DataAccessFactory.CategoryRepoDataAccess().Get()
                .FirstOrDefault(c => c.Name == dto.CategoryName);
            var newsSource = DAL.DataAccessFactory.NewsSourceRepoDataAccess().Get()
                .FirstOrDefault(n => n.Name == dto.NewsSourceName);

            if (category == null)
                validationResults.Add(new System.ComponentModel.DataAnnotations.ValidationResult("Invalid CategoryName"));
            if (newsSource == null)
                validationResults.Add(new System.ComponentModel.DataAnnotations.ValidationResult("Invalid NewsSourceName"));

            if (validationResults.Count > 0)
                return false;

            article.CategoryId = category.Id;
            article.Category = category;
            article.NewsSource = newsSource;

            return DAL.DataAccessFactory.NewsArticleRepoDataAccess().Update(article);
        }

        public static bool Delete(int id)
        {
            return DAL.DataAccessFactory.NewsArticleRepoDataAccess().Delete(id);
        }
    }
}