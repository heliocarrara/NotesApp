using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NotesApp.Application.Services;
using NotesApp.Application.DTOs;

namespace NotesApp.WebUI.Pages.Notes;

public class CreateModel : PageModel
{
    private readonly NoteService _service;
    [BindProperty]
    public NoteDto Note { get; set; } = new();

    public CreateModel(NoteService service) { _service = service; }

    public void OnGet() {}

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        await _service.AddAsync(Note);
        return RedirectToPage("Index");
    }
}
