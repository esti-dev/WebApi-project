using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    //The class name is CategoryRepository but its interface is ICategoriesRepository: use the plural everywhere (CategoriesRepository) and name the file after the class
    public class CategoryRepository : ICategoriesRepository
    {
        storeDBContext storeDBContext;

        public CategoryRepository(storeDBContext storeDBContext)
        {
            this.storeDBContext = storeDBContext;
        }
        public async Task<IEnumerable<Category>> Get()
        {

            return await storeDBContext.Categories.ToListAsync();
        }
    }
}
