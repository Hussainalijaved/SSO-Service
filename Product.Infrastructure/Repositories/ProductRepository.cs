using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Product.Application.Interfaces;
using Product.Domain.Entities;
using Product.Infrastructure.Data;

namespace Product.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ProductDbContext _context;

        public ProductRepository(ProductDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Products> GetAll() => _context.Product.ToList();

        public Products GetById(int id) => _context.Product.Find(id);

        public void Add(Products product)
        {
            _context.Product.Add(product);
            _context.SaveChanges();
        }

        public void Update(Products product)
        {
            _context.Product.Update(product);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var product = _context.Product.Find(id);
            if (product != null)
            {
                _context.Product.Remove(product);
                _context.SaveChanges();
            }
        }
    }
}
