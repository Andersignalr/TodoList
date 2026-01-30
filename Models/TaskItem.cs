namespace TodoList.Web.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Status { get; set; } = "todo";
    public int Order { get; set; }
}
