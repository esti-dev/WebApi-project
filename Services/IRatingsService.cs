using Entities;

namespace Services
{
    public interface IRatingsService
    {
        Task Insert(Rating rating);
    }
}