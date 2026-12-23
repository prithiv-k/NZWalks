using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public interface IRegionRepository
    {
        public Task<List<Region>> getAllAsync();
        public Task<Region?> GetByIDAsync(Guid id);
        public Task<Region?> GetByCode(string code);
        public Task<Region> CreateAsync(Region region);
        public Task<Region?> UpdateAsync(Guid id, Region region);
        public Task<Region?> DeleteAsync(Guid id);
    }
}
