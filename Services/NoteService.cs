using Microsoft.EntityFrameworkCore;
using NotesApp.Data;
using NotesApp.Models;

namespace NotesApp.Services
{
    
        public class NoteService
        {
            private readonly AppDbContext _context;

            public NoteService(AppDbContext context)
            {
                _context = context;
            }

            public async Task<List<Note>> GetNotesAsync()
            {
                return await _context.Notes.OrderByDescending(n => n.CreatedAt).ToListAsync();
            }

            public async Task CreateNoteAsync(Note note)
            {
                _context.Notes.Add(note);
                await _context.SaveChangesAsync();
            }
            public async Task UpdateNoteAsync(Note note)
            {
                _context.Notes.Update(note);
                await _context.SaveChangesAsync();
            }

            public async Task DeleteNoteAsync(int id)
            {
                var note = await _context.Notes.FindAsync(id);
                if (note != null)
                {
                    _context.Notes.Remove(note);
                    await _context.SaveChangesAsync();
                }
            }
        }
    
}
