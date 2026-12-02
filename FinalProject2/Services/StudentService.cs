using FinalProject2.Models;
using FinalProject2.UsersInterface;

namespace FinalProject2.Services;

internal class StudentService : StudentInterface
{
    /// <summary>
    /// The collection of students.
    /// </summary>
    private readonly List<Student> students = new List<Student>();
    /// <summary>
    /// Provides file operations for the service.
    /// </summary>
    private readonly FileService fileService = new FileService();
    /// <summary>
    /// Adds a student with a unique roll number and saves the updated student collection.
    /// </summary>
    /// <remarks>No student is added when a student with the same roll number already exists.</remarks>
    /// <param name="student">The student to add.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task AddStudentAsync(Student student)
    {
        bool exists = students.Any(s => s.RollNumber == student.RollNumber);

        if (exists)
        {
            Console.WriteLine("Student Already Exists!");
            return;
        }

        students.Add(student);

        await fileService.SaveStudentsAsync(students);
    }
    /// <summary>
    /// Prompts for student details, creates a student, and adds it to the collection.
    /// </summary>
    /// <returns>A task that represents the asynchronous add operation.</returns>
    public async Task AddNewStudentAsync()
    {
        Console.Write("First Name: ");
        string firstname = Console.ReadLine()!;
        if(string.IsNullOrWhiteSpace(firstname))
        {
            Console.WriteLine("First Name cannot be empty!");
            return;
        }

        Console.Write("Last Name: ");
        string lastname = Console.ReadLine()!;
        if(string.IsNullOrWhiteSpace(lastname))
        {
            Console.WriteLine("Last Name cannot be empty!");
            return;
        }

        Console.Write("Email: ");
        string email = Console.ReadLine()!;
        if(string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
        {
            Console.WriteLine("Email cannot be empty and must contain '@'!");
            return;
        }

        Console.Write("Phone Number: ");
        string phonenumber = Console.ReadLine()!;
        if(string.IsNullOrWhiteSpace(phonenumber))
        {
            Console.WriteLine("Phone Number cannot be empty!");
            return;
        }

        Console.Write("Address: ");
        string address = Console.ReadLine()!;
        if(string.IsNullOrWhiteSpace(address))
        {
            Console.WriteLine("Address cannot be empty!");
            return;
        }   

        Console.Write("BirthDate (yyyy-MM-dd): ");
        DateOnly birthdate = DateOnly.Parse(Console.ReadLine()!);
        if(birthdate > DateOnly.FromDateTime(DateTime.Now))
        {
            Console.WriteLine("BirthDate cannot be in the future!");
            return;
        }

        Console.Write("Roll Number: ");
        int rollnumber = int.Parse(Console.ReadLine()!);
        if(rollnumber <= 0)
        {
            Console.WriteLine("Roll Number must be a positive integer!");
            return;
        }

        Console.Write("Age: ");
        int age = int.Parse(Console.ReadLine()!);
        if(age < 0)
        {
            Console.WriteLine("Age cannot be negative!");
            return;
        }

        Console.Write("Gender: ");
        Gender gender = Enum.Parse<Gender>(Console.ReadLine()!, true);
        if(!Enum.IsDefined(typeof(Gender), gender))
        {
            Console.WriteLine("Invalid Gender!");
            return;
        }

        Console.Write("Skills: ");
        Skills skills = Enum.Parse<Skills>(Console.ReadLine()!, true);
        if(!Enum.IsDefined(typeof(Skills), skills))
        {
            Console.WriteLine("Invalid Skills!");
            return;
        }

        Console.Write("Grade: ");
        char grade = char.Parse(Console.ReadLine()!);
        if(!char.IsLetter(grade))
        {
            Console.WriteLine("Grade must be a letter!");
            return;
        }

        Console.Write("Courses: ");
        Courses courses = Enum.Parse<Courses>(Console.ReadLine()!, true);
        if(!Enum.IsDefined(typeof(Courses), courses))
        {
            Console.WriteLine("Invalid Courses!");
            return;
        }

        Console.Write("Description: ");
        string description = Console.ReadLine()!;                     

        Student student = new Student(firstname, lastname, email, phonenumber, address, birthdate,
            rollnumber, gender, skills, grade, courses, description);

        await AddStudentAsync(student);

        Console.WriteLine("Student Successfully Added!");
    }
    /// <summary>
    /// Displays all enrolled students.
    /// </summary>
    /// <remarks>Writes a message when no students are found.</remarks>
    /// <returns>A task that represents the asynchronous display operation.</returns>
    public async Task SeeAllStudentsAsync()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No Students Found!");
            return;
        }
        foreach (Student student in students)
        {
            Console.WriteLine(student);
        }
        return;
    }
    /// <summary>
    /// Prompts for a roll number and searches for and displays the matching student.
    /// </summary>
    /// <returns>A task that completes after the student search finishes.</returns>
    public async Task SearchStudentByRollNumberAsync()
    {
        Console.WriteLine("Enter Roll Number: ");

        if (!int.TryParse(Console.ReadLine(), out int rollnumber))
        {
            Console.WriteLine("Invalid Roll Number!");
            return;
        }
        Student? student = students.FirstOrDefault(s => s.RollNumber == rollnumber);

        if (student == null)
        {
            Console.WriteLine("Student Not Found!");
            return;
        }

        Console.WriteLine(student);

        return;
    }
    /// <summary>
    /// Updates a student's description after reading and validating the roll number and new description.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task RenewStudentDescriptionAsync()
    {
        Console.WriteLine("Enter Roll Number: ");

        if (!int.TryParse(Console.ReadLine(), out int rollnumber))
        {
            Console.WriteLine("Invalid Roll Number!");
            return;
        }
        Student? student = students.FirstOrDefault(s => s.RollNumber == rollnumber);

        if (student == null)
        {
            Console.WriteLine("Student Not Found!");
            return;
        }

        Console.WriteLine("Enter New Description: ");

        student.Description = Console.ReadLine();

        await fileService.SaveStudentsAsync(students);

        Console.WriteLine("Student Description Successfully Updated!");
    }
    /// <summary>
    /// Saves the current students and logs the user out.
    /// </summary>
    /// <returns>A task that represents the asynchronous logout operation.</returns>
    public async Task LogOutAsync()
    {
        await fileService.SaveStudentsAsync(students);
        Console.WriteLine("Successfully Logged Out!");
    }
    /// <summary>
    /// Loads students from the file and replaces the current student collection.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task LoadStudentsAsync()
    {
        List<Student> loadedStudents = await fileService.LoadStudentsAsync();

        students.Clear();
        students.AddRange(loadedStudents);

        Console.WriteLine($"{students.Count} students loaded!");
    }
    /// <summary>
    /// Saves the students asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous save operation.</returns>
    public async Task SaveStudentsAsync()
    {
        await fileService.SaveStudentsAsync(students);
    }
}
