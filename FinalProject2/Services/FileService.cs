using FinalProject2.Models;
using System.Text.Json;

namespace FinalProject2.Services;

internal class FileService
{
    /// <summary>
    /// Gets the path to the JSON file containing student data.
    /// </summary>
    private readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "Data", "students.json");
    /// <summary>
    /// Saves a collection of students to the configured file as indented JSON.
    /// </summary>
    /// <param name="students">The students to serialize and save.</param>
    /// <returns>A task that represents the asynchronous save operation.</returns>
    public async Task SaveStudentsAsync(List<Student> students)
    {
        using StreamWriter sw = new StreamWriter(FilePath);
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        string jsonString = JsonSerializer.Serialize(students, options);
        await sw.WriteLineAsync(jsonString);

        Console.WriteLine("Students successfully saved!");
    }
    /// <summary>
    /// Loads the students from the configured JSON file asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation and contains the deserialized student list, or an empty list
    /// when the file is unavailable or invalid.</returns>
    public async Task<List<Student>> LoadStudentsAsync()
    {
        if (!File.Exists(FilePath))
        {
            return new List<Student>();
        }

        try
        {
            using FileStream stream = new FileStream(FilePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true);
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            return await JsonSerializer.DeserializeAsync<List<Student>>(stream, options) ?? new List<Student>();
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"JSON Error: {ex.Message}");
            return new List<Student>();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"File Error: {ex.Message}");
            return new List<Student>();
        }
    }
}