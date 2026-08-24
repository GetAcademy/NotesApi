namespace NotesApi.Models;

public class Note
{
    public int Id { get; set; }

    public string Title { get; set; } = "";

    public string Body { get; set; } = "";

    public string Author { get; set; } = "";

    public DateTime CreatedUtc { get; set; }
}
