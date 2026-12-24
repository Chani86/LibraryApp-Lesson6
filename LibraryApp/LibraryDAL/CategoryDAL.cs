using System;
using System.Collections.Generic;
using System.Linq;
using LibraryEntities;

namespace LibraryDAL
{
    public class CategoryDAL
    {
        public List<Category> GetAll()
        {
            try
            {
                using LibraryContext ctx = new();
                return ctx.Categories.ToList();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
                return new List<Category>();
            }
        }

        public Category? GetById(int id)
        {
            using LibraryContext ctx = new();
            return ctx.Categories.FirstOrDefault(c => c.CategoryId == id);
        }

        public void AddNew(Category c)
        {
            using LibraryContext ctx = new();
            ctx.Categories.Add(c);
            ctx.SaveChanges();
        }

        public void Update(Category c)
        {
            using LibraryContext ctx = new();
            Category? existing = ctx.Categories.FirstOrDefault(x => x.CategoryId == c.CategoryId);
            if (existing != null)
            {
                existing.Name = c.Name;
                ctx.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            using LibraryContext ctx = new();
            Category? existing = ctx.Categories.FirstOrDefault(x => x.CategoryId == id);
            if (existing != null)
            {
                ctx.Categories.Remove(existing);
                ctx.SaveChanges();
            }
        }
    }
}