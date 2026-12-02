using System.Text.Json.Serialization;

namespace FinalProject2.Models;

public enum Courses
{
    Arts,
    APArt,
    DesignProgram,
    AP2DArtDesign,
    AP3DArtDesign,
    APDrawing,
    APArtHistory,
    APMusicTheory,
    English,
    APEnglishLanguageComposition,
    APEnglishLiteratureComposition,
    HistorySocialSciences,
    APAfricanAmericanStudies,
    APComparativeGovernmentPolitics,
    APEuropeanHistory,
    APHumanGeography,
    APMacroeconomics,
    APMicroeconomics,
    APPsychology,
    APUnitedStatesGovernmentPolitics,
    APUnitedStatesHistory,
    APWorldHistoryModern,
    MathComputerScience,
    APCalculusAB,
    APCalculusBC,
    APComputerScienceCourses,
    APComputerScienceA,
    APComputerSciencePrinciples,
    APPrecalculus,
    APStatistics,
    Sciences,
    APBiology,
    APChemistry,
    APEnvironmentalScience,
    APPhysics1AlgebraBased,
    APPhysics2AlgebraBased,
    APPhysicsCElectricityMagnetism,
    APPhysicsCMechanics,
    APWorldLanguagesCultures,
    APChineseLanguageCulture,
    APFrenchLanguageCulture,
    APGermanLanguageCulture,
    APItalianLanguageCulture,
    APJapaneseLanguageCulture,
    APLatin,
    APSpanishLanguageCulture,
    APSpanishLiteratureCulture,
    APCapstoneDiplomaProgram,
    APResearch,
    APSeminar,
    APCareerKickstart,
    APBusinessWithPersonalFinance
}
public enum Gender
{
    Male,
    Female,
    Other
}
public enum Skills
{
    Programming,
    Design,
    Communication,
    Leadership,
    ProblemSolving
}
internal class Student
{
    /// <summary>
    /// Tracks the next identifier.
    /// </summary>
    private static int id = 1;

    /// <summary>
    /// Gets or sets the identifier for the student.
    /// </summary>
    [JsonRequired]
    public int Id { get; set; } = id++;

    /// <summary>
    /// Gets or sets the student's first name.
    /// </summary>
    [JsonRequired]
    public string? FirstName { get; set; }

    /// <summary>
    /// Gets or sets the person's last name.
    /// </summary>
    [JsonRequired]
    public string? LastName { get; set; }

    /// <summary>
    /// Gets or sets the email address.
    /// </summary>
    [JsonRequired]
    public string? Email { get; set; }

    /// <summary>
    /// Gets or sets the phone number.
    /// </summary>
    [JsonRequired]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the address.
    /// </summary>
    [JsonRequired]
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the person's birth date.
    /// </summary>
    /// <remarks>An <see cref="ArgumentException"/> is thrown when the value is later than the current
    /// date.</remarks>
    [JsonRequired]
    public DateOnly BirthDate
    {
        get => field;
        set
        {
            if (value > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentException("Birthdate cannot be in the future.");
            }
            else
            {
                field = value;
            }
        }
    }

    /// <summary>
    /// Gets or sets the student's roll number.
    /// </summary>
    [JsonRequired]
    public int RollNumber { get; set; }

    /// <summary>
    /// Gets the person's age in years based on their birth date.
    /// </summary>
    /// <remarks>The age is calculated from the current date and is adjusted until the birth date has
    /// passed.</remarks>
    [JsonIgnore]
    public int Age
    {
        get
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            int age = today.Year - BirthDate.Year;

            if (today < BirthDate.AddYears(age))
            {
                age--;
            }

            return age;
        }
    }

    /// <summary>
    /// Gets or sets the student's gender.
    /// </summary>
    [JsonRequired]
    public Gender Gender { get; set; }

    /// <summary>
    /// Gets or sets the skills associated with the student.
    /// </summary>
    [JsonRequired]
    public Skills Skills { get; set; }
    
    /// <summary>
    /// Gets or sets the student's grade.
    /// </summary>
    [JsonRequired]
    public char Grade { get; set; }

    /// <summary>
    /// Gets or sets the courses associated with the student.
    /// </summary>
    /// <remarks>This property is required during JSON deserialization.</remarks>
    [JsonRequired]
    public Courses Courses { get; set; }

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
    [JsonIgnore]
    public string? Description { get; set; }

    /// <summary>
    /// Initializes a new student with personal, academic, and course information.
    /// </summary>
    /// <param name="firstname">The student's first name.</param>
    /// <param name="lastname">The student's last name.</param>
    /// <param name="email">The student's email address.</param>
    /// <param name="phonenumber">The student's phone number.</param>
    /// <param name="address">The student's address.</param>
    /// <param name="birthdate">The student's birth date.</param>
    /// <param name="rollnumber">The student's roll number.</param>
    /// <param name="gender">The student's gender.</param>
    /// <param name="skills">The student's skills.</param>
    /// <param name="grade">The student's grade.</param>
    /// <param name="courses">The student's courses.</param>
    /// <param name="description">Additional information about the student.</param>
    public Student(string firstname, string lastname, string email, string phonenumber, string address,
        DateOnly birthdate, int rollnumber, Gender gender, Skills skills, char grade, Courses courses, string? description)
    {
        this.FirstName = firstname;
        this.LastName = lastname;
        this.Email = email;
        this.PhoneNumber = phonenumber;
        this.Address = address;
        this.BirthDate = birthdate;
        this.RollNumber = rollnumber;
        this.Gender = gender;
        this.Skills = skills;
        this.Grade = grade;
        this.Courses = courses;
        this.Description = description;
        Console.WriteLine($"Student created successfully. Id: {Id}, FirstName: {firstname}, LastName: {lastname}, Email: {email}, " +
            $"PhoneNumber: {phonenumber}, Address: {address}, BirthDate: {birthdate}, RollNumber: {rollnumber}," +
            $" Gender: {gender}, Skills: {skills}, Grades: {grade}, Courses: {courses}, Description: {description}");
    }
    /// <summary>
    /// Initializes a new instance of the Student class.
    /// </summary>
    public Student()
    {
    }
    /// <summary>
    /// Returns a string containing the student's property values.
    /// </summary>
    /// <returns>A string containing the student's ID, personal details, academic information, skills, grades, courses, and
    /// description.</returns>
    public override string ToString()
    {
        return $"Id: {Id}, FirstName: {FirstName}, LastName: {LastName}, Email: {Email}, " +
            $"PhoneNumber: {PhoneNumber}, Address: {Address}, BirthDate: {BirthDate}, RollNumber: {RollNumber}, " +
            $"Age: {Age}, Gender: {Gender}, Skills: {Skills}, Grades: {Grade}, Courses: {Courses}, Description: {Description}.";
    }
}
