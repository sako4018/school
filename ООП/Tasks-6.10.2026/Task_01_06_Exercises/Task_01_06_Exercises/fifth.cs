class Student
{
    private string firstName;
    private string middleName;
    private string lastName;
    private string facultyNumber;
    private string speciality;
    private int course;

    public Student(string firstName, string middleName, string lastName, string facultyNumber, string speciality, int course)
    {
        this.firstName = firstName;
        this.middleName = middleName;
        this.lastName = lastName;
        this.facultyNumber = facultyNumber;
        this.speciality = speciality;
        this.course = course;
    }

    public Student(string firstName, string lastName, string facultyNumber) : this(firstName, "", lastName, facultyNumber, "Unknown", 1)
    {
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Name: {firstName} {middleName} {lastName}");
        Console.WriteLine($"Faculty number: {facultyNumber}");
        Console.WriteLine($"Speciality: {speciality}, course: {course}");
    }
}
