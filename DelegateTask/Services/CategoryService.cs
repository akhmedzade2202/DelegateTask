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
    public class CategoryService : IBaseService<Category>
    {
        private List<Category> _categories = new List<Category>();

        public void Add(Category category)
        {
            _categories.Add(category);
        }

        public List<Category> GetAll()
        {
            return _categories;
        }

        public Category GetById(int id)
        {
            FilterDelegate<Category> filter = delegate (Category c)
            {
                return c.Id == id;
            };

            foreach (var c in _categories)
            {
                if (filter(c))
                    return c;
            }

            throw new NotFoundException($"Category with id {id} not found!");
        }

        public void Delete(int id)
        {
            Category category = GetById(id);
            _categories.Remove(category);
        }

        public List<Category> Search(string value)
        {
            FilterDelegate<Category> filter = delegate (Category c)
            {
                return c.Name != null &&
                       c.Name.ToLower().Contains(value.ToLower());
            };

            List<Category> result = new List<Category>();

            foreach (var c in _categories)
            {
                if (filter(c))
                    result.Add(c);
            }

            return result;
        }
    }

}
