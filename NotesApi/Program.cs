using NotesApi.Repositories;
using NotesApi.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("NotesDatabase");

builder.Services.AddScoped<INoteRepository>(
    _ => new SqlNoteRepository(connectionString));
builder.Services.AddScoped<NoteService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet("/notes", async (NoteService service) =>
{
    var notes = await service.GetAllAsync();
    return Results.Ok(notes);
});

app.MapGet("/notes/{id:int}", async (int id, NoteService service) =>
{
    var note = await service.FindAsync(id);
    return note is null
        ? Results.NotFound()
        : Results.Ok(note);
});

app.Run();
