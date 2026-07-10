using System.Net;
using System.Web.Http;

using PlantcareAI.DTOs;
using PlantcareAI.Services;

namespace PlantcareAI.Controllers
{
    [RoutePrefix("api/categories")]
    public class CategoriesController : ApiController
    {
        private readonly CategoryService _service;

        public CategoriesController()
        {
            _service = new CategoryService();
        }

        // GET: api/categories
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        // GET: api/categories/1
        [HttpGet]
        [Route("{id:long}")]
        public IHttpActionResult GetById(long id)
        {
            var category = _service.GetById(id);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        // POST: api/categories
        [HttpPost]
        [Route("")]
        public IHttpActionResult Create(CategoryDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Dữ liệu không hợp lệ.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = _service.Create(dto);

            return Content(HttpStatusCode.Created, result);
        }

        // PUT: api/categories/1
        [HttpPut]
        [Route("{id:long}")]
        public IHttpActionResult Update(long id, CategoryDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Dữ liệu không hợp lệ.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!_service.Update(id, dto))
            {
                return NotFound();
            }

            return Ok(new
            {
                message = "Cập nhật danh mục thành công."
            });
        }

        // DELETE: api/categories/1
        [HttpDelete]
        [Route("{id:long}")]
        public IHttpActionResult Delete(long id)
        {
            if (!_service.Delete(id))
            {
                return NotFound();
            }

            return Ok(new
            {
                message = "Xóa danh mục thành công."
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _service.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}