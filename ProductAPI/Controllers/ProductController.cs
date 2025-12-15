using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Product.Application.DTOs;
using Product.Application.Services;
using Product.Domain.Entities;

namespace ProductAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _service;

        public ProductController(ProductService service)
        {
            _service = service;
        }
        [HttpGet]
        [Authorize]
        public IActionResult GetAll()
        {
            var result = _service.GetAll();
            return Ok(result);
        }

        // GET api/product/5
        [HttpGet("{id}")]
        [Authorize]
        public IActionResult Get(int id)
        {
            var result = _service.Get(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // POST api/product
        [HttpPost]
        
        public IActionResult Add(ProductCreateDto dto)
        {
            _service.Add(dto);
            return Created("", dto);
        }

        // PUT api/product
        [HttpPut]
        
        public IActionResult Update(ProductUpdateDto dto)
        {
            var existing = _service.Get(dto.Id);
            if (existing == null)
                return NotFound();

            _service.Update(dto);
            return Ok();
        }

        // DELETE api/product/5
        [HttpDelete("{id}")]
       
        public IActionResult Delete(int id)
        {
            var existing = _service.Get(id);
            if (existing == null)
                return NotFound();

            _service.Delete(id);
            return Ok();
        }
    }

}
