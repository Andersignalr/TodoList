using System.ComponentModel.DataAnnotations;

namespace TodoList.Web.Models;

public class TaskItem
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = "";

    [Required]
    [MaxLength(50)]
    public string Status { get; set; } = "todo";
}
