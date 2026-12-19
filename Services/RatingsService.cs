using System;
using System.Collections.Generic;
using System.Text;
using Entities;
using Repository;
namespace Services
{
    public class RatingsService : IRatingsService
    {
        IRatingsRepository ratingRepository;
        public RatingsService(IRatingsRepository ratingRepository)
        {
            this.ratingRepository = ratingRepository;
        }
        public async Task Insert(Rating rating)
        {
            await ratingRepository.Insert(rating);
        }
    }
}
