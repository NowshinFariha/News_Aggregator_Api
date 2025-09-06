using BLL.Services;
using BLL.DTOs; 
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ApiApp.Controllers
{
    public class NewsArticleController : ApiController
    {
        [HttpGet]
        [Route("api/newsarticles")]
        public HttpResponseMessage Get()
        {
            try
            {
                // Returns List<NewsArticleDTO>
                return Request.CreateResponse(HttpStatusCode.OK, NewsArticleService.Get());
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpGet]
        [Route("api/newsarticles/{id}")]
        public HttpResponseMessage Get(int id)
        {
            try
            {
                // Returns NewsArticleDTO
                var result = NewsArticleService.Get(id);
                if (result == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Article not found");
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPost]
        [Route("api/newsarticles/create")]
        public HttpResponseMessage Create(NewsArticleDTO article)
        {
            try
            {
                List<ValidationResult> validationResults;
                var result = NewsArticleService.Create(article, out validationResults);
                if (result)
                    return Request.CreateResponse(HttpStatusCode.Created);
                return Request.CreateResponse(HttpStatusCode.BadRequest, validationResults);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPut]
        [Route("api/newsarticles/updeat")]
        public HttpResponseMessage Update(NewsArticleDTO article)
        {
            try
            {
                List<ValidationResult> validationResults;
                var result = NewsArticleService.Update(article, out validationResults);
                if (result)
                    return Request.CreateResponse(HttpStatusCode.OK);
                return Request.CreateResponse(HttpStatusCode.BadRequest, validationResults);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/newsarticles/delete/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var result = NewsArticleService.Delete(id);
                return Request.CreateResponse(result ? HttpStatusCode.OK : HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }
    }
}