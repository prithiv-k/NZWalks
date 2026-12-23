namespace NZWalks.API.Models.DTO
{
    public class RegionDto
    {
        public Guid ID { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string? RegionImageUrl { get; set; }
    }
}
