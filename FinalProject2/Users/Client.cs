namespace FinalProject2.Users;

internal class Client
{
    /// <summary>
    /// Stores the next identifier.
    /// </summary>
    private static int id = 1;
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public int Id { get; set; } = id++;
    /// <summary>
    /// Gets or sets the name.
    /// </summary>
    public string? Name { get; set; }
    /// <summary>
    /// Gets or sets the email address.
    /// </summary>
    public string? Email { get; set; }
    /// <summary>
    /// Initializes a new client with the specified name and email.
    /// </summary>
    /// <param name="name">The client's name.</param>
    /// <param name="email">The client's email address.</param>
    protected Client(string name, string email) : base()
    {
        this.Name = name;
        this.Email = email;
        Console.WriteLine($"Id: {Id}, Name: {name}, Email: {email}.");
    }
    /// <summary>
    /// Initializes a new instance of the Client class.
    /// </summary>
    public Client()
    {

    }
    /// <summary>
    /// Returns a string representation of the client.
    /// </summary>
    /// <returns>A string containing the client's ID, name, and email.</returns>
    public override string ToString()
    {
        return $"You Are Client. Id: {Id}, Name: {Name}, Email: {Email}.";
    }
}
