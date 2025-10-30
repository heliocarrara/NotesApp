using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NotesApp.Application.Services;
using NotesApp.Application.DTOs;

namespace NotesApp.WebUI.Pages.Notes;

public class EditModel : PageModel
{
    private readonly NoteService _service;
    [BindProperty]
    public NoteDto Note { get; set; } = new();

    public EditModel(NoteService service) => _service = service;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var notes = await _service.GetAllAsync();
        Note = notes.FirstOrDefault(n => n.Id == id) ?? new();
        if (Note.Id == 0) return RedirectToPage("Index");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        await _service.UpdateAsync(Note);
        return RedirectToPage("Index");
    }
}
