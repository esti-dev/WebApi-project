using Entities;

namespace Repository
{
    public interface IRatingsRepository
    {
        Task Insert(Rating rating);
    }
}