using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RequestsApi.Data;
using RequestsApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace RequestsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RequestsController : ControllerBase
{
    private readonly AppDbContext _db;
    public RequestsController(AppDbContext db) => _db = db;


    [HttpGet]
    public async Task<ActionResult<List<RequestItem>>> GetAll()
    {
        var requests = await _db.Requests.ToListAsync();

        return Ok(requests);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RequestItem>> GetById(int id)
    {
        var item = await _db.Requests.FindAsync(id);
        if (item == null)
        {
            return NotFound(); // אם הפריט לא נמצא
        }
        return Ok(item);
    }
    [HttpPost]
    public async Task<ActionResult<RequestItem>> Create(RequestItem item)
    {
        _db.Requests.Add(item);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Requests.FindAsync(id);
        if (item == null)
        {
            return NotFound(); // אם הפריט לא קיים
        }
        _db.Requests.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();

    }
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string newStatus)
    {
        var item = await _db.Requests.FindAsync(id);

        if (item == null)
        {
            return NotFound();
        }

        item.Status = newStatus;

        await _db.SaveChangesAsync(); 

        return Ok(item);
    }
    



    // private static readonly List<RequestItem> _requests = new();

    //     [HttpGet]
    //     public ActionResult<List<RequestItem>> GetAll() => Ok(_requests);//מחזיר רשימת בקשות

    //     [HttpPost]
    //     public ActionResult<RequestItem> Create(RequestItem item)//מויסף בקשה
    //     {
    //         item.Id = _requests.Count + 1;
    //         _requests.Add(item);
    //         return Created($"api/requests/{item.Id}", item);
    //     }

    //     [HttpGet("{id}")]
    //     public ActionResult<RequestItem> GetById(int id)   // מביא בקשה לפי ID
    //     {
    //         var item = _requests.FirstOrDefault(r => r.Id == id);//עובר על הרשימה ומחפש

    //         if (item == null)
    //             return NotFound();   // 404 אם אין בקשה כזו

    //         return Ok(item);         // 200 עם הבקשה
    //     }
    //     [HttpDelete("{id}")]
    //     public IActionResult Delete(int id)
    //     {
    //         var item = _requests.FirstOrDefault(r => r.Id == id);

    //         if (item == null)
    //             return NotFound(); // 404 אם הפריט לא קיים

    //         _requests.Remove(item); // מחיקה מהרשימה

    //         return NoContent(); // 204 הצלחה במחיקה בלי תוכן להחזיר
    //     }
    //     [HttpPut("{id}/status")]
    // public ActionResult<RequestItem> UpdateStatus(int id, UpdateStatusRequest request)
    // {
    //     var item = _requests.FirstOrDefault(r => r.Id == id);
    //     if (item == null)
    //         return NotFound();

    //     if (string.IsNullOrWhiteSpace(request.Status))
    //         return BadRequest("Status is required");

    //     item.Status = request.Status;
    //     return Ok(item);
    // }

    // public record UpdateStatusRequest(string Status);








}