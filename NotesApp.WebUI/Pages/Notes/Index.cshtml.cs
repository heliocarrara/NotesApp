using Microsoft.AspNetCore.Mvc.RazorPages;
using NotesApp.Application.Services;
using NotesApp.Application.DTOs;

namespace NotesApp.WebUI.Pages.Notes;

public class IndexModel : PageModel
{
    private readonly NoteService _service;
    public IEnumerable<NoteDto> Notes { get; set; } = [];

    public IndexModel(NoteService service) => _service = service;

    public async Task OnGetAsync() => Notes = await _service.GetAllAsync();
}
