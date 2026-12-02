namespace FinalProject2.Users;

internal class Admin : Client
{
    /// <summary>
    /// Stores the identifier counter.
    /// </summary>
    private static int id = 1;
    /// <summary>
    /// Gets or sets the identifier.
    /// </summary>
    public int Id1 { get; set; } = id++;
    /// <summary>
    /// Initializes a new instance of the <see cref="Admin"/> class with the specified name and email address.
    /// </summary>
    /// <param name="name">The name assigned to the administrator.</param>
    /// <param name="email">The email address assigned to the administrator.</param>
    protected Admin(string name, string email) : base()
    {
        this.Name = name;
        this.Email = email;
        Console.WriteLine($"Id: {Id}, Name: {name}, Email: {email}.");
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="Admin"/> class.
    /// </summary>
    public Admin()
    {
        
    }
    /// <summary>
    /// Returns a string that describes the administrator.
    /// </summary>
    /// <returns>A string containing the administrator's ID, name, and email.</returns>
    public override string ToString()
    {
        return $"You Are Admin. Id: {Id}, Name: {Name}, Email: {Email}.";
    }
}
