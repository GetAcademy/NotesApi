using NotesApi.Repositories;
using NotesApi.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("NotesDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'NotesDatabase' was not found.");

builder.Services.AddScoped<INoteRepository>(
    _ => new SqlNoteRepository(connectionString));
builder.Services.AddScoped<INoteService, NoteService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapGet(
    "/notes",
    async (INoteService service) =>
    {
        var notes = await service.GetAllAsync();

        return Results.Ok(notes);
    });

app.MapGet(
    "/notes/{id:int}",
    async (int id, INoteService service) =>
    {
        var note = await service.FindAsync(id);

        return note is null
            ? Results.NotFound()
            : Results.Ok(note);
    });

app.Run();
