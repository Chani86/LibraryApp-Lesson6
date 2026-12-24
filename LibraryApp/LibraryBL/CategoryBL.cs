using System.Collections.Generic;
using LibraryDAL;
using LibraryEntities;

namespace LibraryBL
{
    public class CategoryBL
    {
        private readonly CategoryDAL _dal = new();

        public List<Category> GetAll()
        {
            return _dal.GetAll();
        }

        public Category? GetById(int id)
        {
            return _dal.GetById(id);
        }

        public void AddNew(Category c)
        {
            _dal.AddNew(c);
        }

        public void Update(Category c)
        {
            _dal.Update(c);
        }

        public void Delete(int id)
        {
            _dal.Delete(id);
        }
    }
}