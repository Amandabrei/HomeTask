using HomeTask.HomeTask.Core.Enums;
using System.ComponentModel.DataAnnotations;

namespace HomeTask.Front.Models.TaskAssignments
{
    public class TaskAssignmentUpdateModel
    {
        [Required(ErrorMessage = "Selecione uma tarefa.")]
        public Guid TaskListId { get; set; }

        [Required(ErrorMessage = "Selecione um membro da família.")]
        public Guid FamilyMemberId { get; set; }

        [Required(ErrorMessage = "Informe a data de vencimento.")]
        public DateOnly DueDate { get; set; }

        [Required(ErrorMessage = "Selecione o status.")]
        public TaskState Status { get; set; }
    }
}
