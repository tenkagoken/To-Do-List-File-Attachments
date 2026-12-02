using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoAttachmentTask.Data;
using TodoAttachmentTask.Models;
using TodoAttachmentTask.Services;

namespace TodoAttachmentTask.Controllers;

public class TodosController(TodoDbContext db, AttachmentStorage storage) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.TodoItems.OrderBy(item => item.Deadline).ThenBy(item => item.Id).ToListAsync());

    [HttpGet]
    public IActionResult Create() => View(new TodoForm { Deadline = DateTime.Today.AddDays(1).AddHours(12) });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoForm form, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View(form);
        var item = new TodoItem { Name = form.Name.Trim(), Description = form.Description.Trim(), Deadline = form.Deadline!.Value };
        if (!await SaveAttachmentAsync(item, form.Attachment, cancellationToken)) return View(form);
        try
        {
            db.TodoItems.Add(item);
            await db.SaveChangesAsync(cancellationToken);
        }
        catch { storage.Delete(item.StoredFileName); throw; }
        TempData["Message"] = "Task created.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var item = await db.TodoItems.FindAsync(id);
        if (item is null) return NotFound();
        return View(new TodoForm { Name = item.Name, Description = item.Description,
            Deadline = item.Deadline, ExistingFileName = item.OriginalFileName });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoForm form, CancellationToken cancellationToken)
    {
        var item = await db.TodoItems.FindAsync(new object[] { id }, cancellationToken);
        if (item is null) return NotFound();
        form.ExistingFileName = item.OriginalFileName;
        if (!ModelState.IsValid) return View(form);
        var oldStoredName = item.StoredFileName;
        item.Name = form.Name.Trim();
        item.Description = form.Description.Trim();
        item.Deadline = form.Deadline!.Value;
        if (!await SaveAttachmentAsync(item, form.Attachment, cancellationToken)) return View(form);
        try { await db.SaveChangesAsync(cancellationToken); }
        catch
        {
            if (item.StoredFileName != oldStoredName) storage.Delete(item.StoredFileName);
            throw;
        }
        if (item.StoredFileName != oldStoredName) storage.Delete(oldStoredName);
        TempData["Message"] = "Task updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await db.TodoItems.FindAsync(id);
        return item is null ? NotFound() : View(item);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        var item = await db.TodoItems.FindAsync(new object[] { id }, cancellationToken);
        if (item is null) return NotFound();
        db.TodoItems.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        storage.Delete(item.StoredFileName);
        TempData["Message"] = "Task and its attachment deleted.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        var item = await db.TodoItems.FindAsync(id);
        if (item?.StoredFileName is null || item.OriginalFileName is null) return NotFound();
        var path = storage.GetPath(item.StoredFileName);
        if (path is null || !System.IO.File.Exists(path)) return NotFound();
        return PhysicalFile(path, "application/octet-stream", item.OriginalFileName);
    }

    private async Task<bool> SaveAttachmentAsync(TodoItem item, IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null) return true;
        try
        {
            var (storedName, originalName) = await storage.SaveAsync(file, cancellationToken);
            item.StoredFileName = storedName;
            item.OriginalFileName = originalName;
            return true;
        }
        catch (InvalidDataException exception)
        {
            ModelState.AddModelError(nameof(TodoForm.Attachment), exception.Message);
            return false;
        }
    }
}
