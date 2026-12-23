using System.ComponentModel.DataAnnotations;

namespace HomeTask.Front.Models.Tasks
{
    public class TaskListCreateModel
    {
        [Required(ErrorMessage = "Informe o nome da tarefa.")]
        public string NameTask { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}