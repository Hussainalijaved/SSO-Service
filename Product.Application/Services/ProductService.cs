using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product.Application.DTOs;
using Product.Application.Interfaces;
using Product.Domain.Entities;

namespace Product.Application.Services
{
    public class ProductService 
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }
        public IEnumerable<ProductReadDto> GetAll()
        {
            return _repo.GetAll().Select(p => new ProductReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price
            }).ToList();
        }

        public ProductReadDto Get(int id)
        {
            var p = _repo.GetById(id);
            if (p == null) return null;

            return new ProductReadDto
            {
                Id = p.Id,
                Name = p.Name,
                Category = p.Category,
                Price = p.Price
            };
        }
        public void Add(ProductCreateDto dto)
        {
            _repo.Add(new Products
            {
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price
            });
        }
        public void Update(ProductUpdateDto dto)
        {
            _repo.Update(new Products
            {
                Id = dto.Id,
                Name = dto.Name,
                Category = dto.Category,
                Price = dto.Price
            });
        }

        public void Delete(int id)
        {
            _repo.Delete(id);
        }
    }
}
