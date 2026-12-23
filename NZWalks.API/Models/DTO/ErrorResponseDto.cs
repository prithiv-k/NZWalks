namespace NZWalks.API.Models.DTO
{
    public class ErrorResponseDto
    {
        public string Reason { get; set; }
        public int Code { get; set; }
        public string Description { get; set; }
        public ErrorResponseDto(string reason, int code, string description)
        {
            Reason = reason;
            Code = code;
            Description = description;
        }
    }
}
