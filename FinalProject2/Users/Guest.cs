namespace FinalProject2.Users;

internal class Guest : Client
{
    /// <summary>
    /// Stores the current ID value.
    /// </summary>
    private static int id = 1;
    /// <summary>
    /// Gets or sets the second identifier.
    /// </summary>
    public int Id2 { get; set; } = id++;
    /// <summary>
    /// Initializes a guest with a name and email address.
    /// </summary>
    /// <param name="name">The guest's name.</param>
    /// <param name="email">The guest's email address.</param>
    public Guest(string name, string email) : base()
    {
        this.Name = name;
        this.Email = email;
        Console.WriteLine($"Id: {Id}, Name: {name}, Email: {email}.");
    }
    /// <summary>
    /// Initializes a new instance of the Guest class.
    /// </summary>
    public Guest()
    {
        
    }
    /// <summary>
    /// Returns a string that identifies the guest and contains the guest's ID, name, and email.
    /// </summary>
    /// <returns>A string describing the guest.</returns>
    public override string ToString()
    {
        return $"You Are Guest. Id: {Id}, Name: {Name}, Email: {Email}.";
    }
}
