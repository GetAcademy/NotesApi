using NotesApi.Models;

namespace NotesApi.Repositories;

public interface INoteRepository
{
    Task<IEnumerable<Note>> GetAllAsync();

    Task<Note?> FindAsync(int id);
}
