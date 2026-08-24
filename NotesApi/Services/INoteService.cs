using NotesApi.Models;

namespace NotesApi.Services;

public interface INoteService
{
    Task<IEnumerable<Note>> GetAllAsync();

    Task<Note?> FindAsync(int id);
}
