using Microsoft.EntityFrameworkCore;
using NotesApp.Domain.Entities;
using NotesApp.Domain.Interfaces;

namespace NotesApp.Infrastructure.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly NotesDbContext _context;

    public NoteRepository(NotesDbContext context) => _context = context;

    public async Task<IEnumerable<Note>> GetAllAsync() => await _context.Notes.ToListAsync();
    public async Task<Note?> GetByIdAsync(int id) => await _context.Notes.FindAsync(id);
    public async Task AddAsync(Note note) { _context.Add(note); await _context.SaveChangesAsync(); }
    public async Task UpdateAsync(Note note) { _context.Update(note); await _context.SaveChangesAsync(); }
    public async Task DeleteAsync(int id)
    {
        var note = await _context.Notes.FindAsync(id);
        if (note != null)
        {
            _context.Remove(note);
            await _context.SaveChangesAsync();
        }
    }
}