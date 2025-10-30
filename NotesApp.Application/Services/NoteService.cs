using NotesApp.Domain.Interfaces;
using NotesApp.Domain.Entities;
using NotesApp.Application.DTOs;

namespace NotesApp.Application.Services;

public class NoteService
{
    private readonly INoteRepository _repository;

    public NoteService(INoteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<NoteDto>> GetAllAsync()
    {
        var notes = await _repository.GetAllAsync();
        return notes.Select(n => new NoteDto { Id = n.Id, Text = n.Text, CreatedAt = n.CreatedAt });
    }

    public async Task AddAsync(NoteDto dto)
    {
        var note = new Note { Text = dto.Text };
        await _repository.AddAsync(note);
    }

    public async Task UpdateAsync(NoteDto dto)
    {
        var note = await _repository.GetByIdAsync(dto.Id);
        if (note != null)
        {
            note.Text = dto.Text;
            await _repository.UpdateAsync(note);
        }
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
