using DelegateTask.Delegates;
using DelegateTask.Models;
using DelegateTask.Service.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateTask.Services
{

    public class ProductService : IBaseService<Product>
    {
        private List<Product> _products = new List<Product>();

        public void Add(Product product)
        {
            _products.Add(product);
        }

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product GetById(int id)
        {
            FilterDelegate<Product> filter = delegate (Product p)
            {
                return p.Id == id;
            };

            foreach (var p in _products)
            {
                if (filter(p))
                    return p;
            }

            throw new NotFoundException($"Product with id {id} not found!");
        }

        public void Delete(int id)
        {
            Product product = GetById(id);
            _products.Remove(product);
        }

        public List<Product> Search(string value)
        {
            List<Product> result = new List<Product>();

            FilterDelegate<Product> filter = delegate (Product p)
            {
                return p.Color != null &&
                       p.Color.ToLower().Contains(value.ToLower());
            };

            foreach (var item in _products)
            {
                if (filter(item))
                    result.Add(item);
            }

            return result;
        }

    }

}

