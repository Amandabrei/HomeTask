namespace HomeTask.Core.Domain.Entities
{
    public class FamilyMember
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Whatsapp { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }

        public FamilyMember()
        { }

        public FamilyMember(string name, string? email, string whatsapp)
        {
            Id = Guid.NewGuid();
            Name = name;
            Email = email;
            Whatsapp = whatsapp;
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }
    }
}