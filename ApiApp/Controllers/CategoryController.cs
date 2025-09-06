using BLL.DTOs;
using BLL.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ApiApp.Controllers
{
    public class CategoryController : ApiController
    {
        [HttpGet]
        [Route("api/categories")]
        public HttpResponseMessage Get()
        {
            try
            {
                return Request.CreateResponse(HttpStatusCode.OK, CategoryService.Get());

            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, new { message = ex.Message });
            }
        }

        [HttpGet]
        [Route("api/categories/{id}")]
        public HttpResponseMessage Get(int id)
        {
            try
            {
                return Request.CreateResponse(HttpStatusCode.OK, CategoryService.Get(id));
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPost]
        [Route("api/categories")]
        public HttpResponseMessage Create(CategoryDTO categoryDto)
        {
            try
            {
                if (categoryDto == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Category data is required.");

                List<ValidationResult> validationResults;
                var result = CategoryService.Create(categoryDto, out validationResults);
                if (!result)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, validationResults);

                return Request.CreateResponse(HttpStatusCode.Created);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpPut]
        [Route("api/categories")]
        public HttpResponseMessage Update(CategoryDTO categoryDto)
        {
            try
            {
                if (categoryDto == null)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, "Category data is required.");

                List<ValidationResult> validationResults;
                var result = CategoryService.Update(categoryDto, out validationResults);
                if (!result)
                    return Request.CreateResponse(HttpStatusCode.BadRequest, validationResults);

                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }

        [HttpDelete]
        [Route("api/categories/{id}")]
        public HttpResponseMessage Delete(int id)
        {
            try
            {
                var result = CategoryService.Delete(id);
                return Request.CreateResponse(result ? HttpStatusCode.OK : HttpStatusCode.BadRequest);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex.Message);
            }
        }
    }
}