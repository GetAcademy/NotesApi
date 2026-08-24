using NotesApi.Models;
using NotesApi.Repositories;

namespace NotesApi.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _repository;

    public NoteService(INoteRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Note>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    public Task<Note?> FindAsync(int id)
    {
        return _repository.FindAsync(id);
    }
}
