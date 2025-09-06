using DAL.Models;
using DAL.Repos;
using System.Collections.Generic;
using DAL.Interface;
using AutoMapper;
using BLL.DTOs;
using DAL;

namespace BLL.Services
{
    public class NewsSourceService 
    {
        private readonly NewsSourceRepo _newsSourceRepo;

        public NewsSourceService(NewsSourceRepo newsSourceRepo)
        {
            _newsSourceRepo = newsSourceRepo;
        }

        public static List<NewsSourceDTO> Get()
        {
            var newsSources = DataAccessFactory.NewsSourceRepoDataAccess().Get();
            var cfg = new MapperConfiguration(c =>
            {
                c.CreateMap<NewsSource, NewsSourceDTO>();
            });
            var mapper = new Mapper(cfg);
            var mapped = mapper.Map<List<NewsSourceDTO>>(newsSources);
            return mapped;
        }

        public static List<NewsSourceDTO> Get(int id)
        {
            var newsSource = DAL.DataAccessFactory.NewsSourceRepoDataAccess().Get(id);
            var cfg = new AutoMapper.MapperConfiguration(c =>
            {
                c.CreateMap<NewsSource, NewsSourceDTO>();
            });
            var mapper = new AutoMapper.Mapper(cfg);
            var mapped = mapper.Map<NewsSourceDTO>(newsSource);
            // Return as a list to match your requested signature
            return new List<NewsSourceDTO> { mapped };
        }

        public static bool Create(NewsSourceDTO dto, out List<System.ComponentModel.DataAnnotations.ValidationResult> validationResults)
        {
            validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var context = new System.ComponentModel.DataAnnotations.ValidationContext(dto, null, null);
            if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dto, context, validationResults, true))
                return false;

            var cfg = new AutoMapper.MapperConfiguration(c =>
            {
                c.CreateMap<NewsSourceDTO, NewsSource>();
            });
            var mapper = new AutoMapper.Mapper(cfg);
            var newsSource = mapper.Map<NewsSource>(dto);

            return DAL.DataAccessFactory.NewsSourceRepoDataAccess().Create(newsSource);
        }

        public static bool Update(NewsSourceDTO dto, out List<System.ComponentModel.DataAnnotations.ValidationResult> validationResults)
        {
            validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            var context = new System.ComponentModel.DataAnnotations.ValidationContext(dto, null, null);
            if (!System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dto, context, validationResults, true))
                return false;

            var cfg = new AutoMapper.MapperConfiguration(c =>
            {
                c.CreateMap<NewsSourceDTO, NewsSource>();
            });
            var mapper = new AutoMapper.Mapper(cfg);
            var newsSource = mapper.Map<NewsSource>(dto);

            return DAL.DataAccessFactory.NewsSourceRepoDataAccess().Update(newsSource);
        }

        public static bool Delete(int id)
        {
            return DAL.DataAccessFactory.NewsSourceRepoDataAccess().Delete(id);
        }
    }
}