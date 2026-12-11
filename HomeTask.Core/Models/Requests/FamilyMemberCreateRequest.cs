namespace HomeTask.HomeTask.Api.DTOs.Requests
{
    public class FamilyMemberCreateRequest
    {
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Whatsapp { get; set; } = string.Empty;
    }
}
