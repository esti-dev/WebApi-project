using Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class RatingsRepository : IRatingsRepository
    {
        storeDBContext storeDBContext;
        public RatingsRepository(storeDBContext storeDBContext)
        {
            this.storeDBContext = storeDBContext;
        }
        public async Task Insert(Rating rating)
        {
            await storeDBContext.AddAsync(rating);
            await storeDBContext.SaveChangesAsync();
        }
    }
}
