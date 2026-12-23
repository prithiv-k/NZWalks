using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public interface IWalkRepository
    {
        public Task<Walk> CreateAsync(Walk walk);
        public Task<Walk?> GetByIDAsync(Guid id);
        public Task<List<Walk>> GetAllAsync(String filterOn, String filterBy, String SortBy, bool isAscending, int pageNumber, int pageSize);
        public Task<Walk?> UpdateAsync(Guid id, Walk walk);
        public Task<Walk?> DeleteAsync(Guid id);
    }
}
