using System.ComponentModel.DataAnnotations;

namespace HomeTask.Front.Models.TaskAssignments
{
    public class TaskAssignmentCreateModel
    {
        [Required(ErrorMessage = "Selecione uma tarefa.")]
        public Guid TaskListId { get; set; }

        [Required(ErrorMessage = "Selecione um membro da família.")]
        public Guid FamilyMemberId { get; set; }

        [Required(ErrorMessage = "Informe a data de vencimento.")]
        public DateOnly? DueDate { get; set; }
    }
}