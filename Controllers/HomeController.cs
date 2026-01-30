using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoList.Web.Data;
using TodoList.Web.Models;

namespace TodoList.Web.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        /*if (!await _context.Tasks.AnyAsync())
        {
            _context.Tasks.AddRange(
                new TaskItem { Title = "Criar projeto", Status = "todo" },
                new TaskItem { Title = "Implementar Drag & Drop", Status = "doing" }
            );

            await _context.SaveChangesAsync();
        }*/


        var tasks = await _context.Tasks
            .OrderBy(t => t.Status)
            .ThenBy(t => t.Order)
            .ToListAsync();

        return View(tasks);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateOrder([FromBody] TaskItem updated)
    {
        var task = await _context.Tasks.FindAsync(updated.Id);
        if (task == null) return NotFound();

        task.Status = updated.Status;
        task.Order = updated.Order;

        await _context.SaveChangesAsync();
        return Ok();
    }
}
