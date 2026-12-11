using System.ComponentModel.DataAnnotations;

namespace HomeTask.Front.Models.FamilyMembers
{
    public class FamilyMemberCreateModel
    {
        public string Name { get; set; } = string.Empty;

        public string? Email { get; set; }

        [Required(ErrorMessage = "O WhatsApp é obrigatório.")]
        [RegularExpression(@"^\+?[0-9\s()\-]{10,20}$",
            ErrorMessage = "Informe um WhatsApp válido.")]
        public string Whatsapp { get; set; } = string.Empty;
    }
}