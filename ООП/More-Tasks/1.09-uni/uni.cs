class Student
{
    private string name;
    private string fnumber;
    private double grade;
    private int year;

    public string Name
    {
        get { return name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name can not be empty.");
            }
            name = value;
        }
    }

    public string Fnumber
    {
        get { return fnumber; }
        set
        {
            if (value == null || value.Length != 10 || value[0] == '0')
            {
                throw new ArgumentException("Faculty number must have 10 digits and not start with 0.");
            }
            foreach (char c in value)
            {
                if (c < '0' || c > '9')
                {
                    throw new ArgumentException("Faculty number must have only digits.");
                }
            }
            fnumber = value;
        }
    }

    public double Grade
    {
        get { return grade; }
        set
        {
            if (value < 2 || value > 6)
            {
                throw new ArgumentException("Grade must be from 2 to 6.");
            }
            grade = value;
        }
    }

    public int Year
    {
        get { return year; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Year must be positive.");
            }
            year = value;
        }
    }

    public Student(string name, string fnumber, double grade, int year)
    {
        Name = name;
        Fnumber = fnumber;
        Grade = grade;
        Year = year;
    }
}

class University
{
    private List<Student> students = new List<Student>();

    public int GetCount()
    {
        return students.Count;
    }

    public bool AddStudent(Student s)
    {
        if (FindStudent(s.Fnumber) != null)
        {
            return false;
        }
        students.Add(s);
        return true;
    }

    public Student FindStudent(string fn)
    {
        foreach (Student student in students)
        {
            if (student.Fnumber == fn)
            {
                return student;
            }
        }
        return null;
    }

    public double GetAverageGrade()
    {
        if (students.Count == 0)
        {
            Console.WriteLine("No students");
            return 0;
        }
        double total = 0.0;
        foreach (Student student in students)
        {
            total = total + student.Grade;
        }
        return total / students.Count;
    }

    public Student GetTopStudent()
    {
        if (students.Count == 0)
        {
            return null;
        }
        Student topStudent = students[0];
        foreach (Student student in students)
        {
            if (student.Grade > topStudent.Grade)
            {
                topStudent = student;
            }
        }
        return topStudent;
    }

    public List<Student> GetStudentsByYear(int year)
    {
        List<Student> result = new List<Student>();
        foreach (Student student in students)
        {
            if (student.Year == year)
            {
                result.Add(student);
            }
        }
        return result;
    }

    public bool RemoveStudent(string fn)
    {
        Student student = FindStudent(fn);
        if (student == null)
        {
            return false;
        }
        students.Remove(student);
        return true;
    }
}

class Program
{
    static void Main()
    {
        University uni = new University();
        Console.WriteLine("Average grade (empty):");
        uni.GetAverageGrade();

        uni.AddStudent(new Student("Ivan Petrov", "1234567890", 5.50, 1));
        uni.AddStudent(new Student("Maria Georgieva", "2234567890", 6.00, 2));
        uni.AddStudent(new Student("Georgi Dimitrov", "3234567890", 4.25, 1));

        bool added = uni.AddStudent(new Student("Same Number", "1234567890", 3.00, 3));
        Console.WriteLine("Add student with used number: " + added);

        Student found = uni.FindStudent("2234567890");
        if (found != null)
        {
            Console.WriteLine("Found: " + found.Name);
        }
        else
        {
            Console.WriteLine("Found: none");
        }
        Student missing = uni.FindStudent("9999999999");
        if (missing != null)
        {
            Console.WriteLine("Missing: " + missing.Name);
        }
        else
        {
            Console.WriteLine("Missing: none");
        }

        Console.WriteLine("Average grade: " + uni.GetAverageGrade().ToString("F2"));

        Student top = uni.GetTopStudent();
        Console.WriteLine("Top student: " + top.Name + " (" + top.Grade + ")");

        Console.WriteLine("Students in year 1:");
        foreach (Student student in uni.GetStudentsByYear(1))
        {
            Console.WriteLine(student.Name);
        }
        Console.WriteLine("Students in year 4: " + uni.GetStudentsByYear(4).Count);

        Console.WriteLine("Remove: " + uni.RemoveStudent("1234567890"));
        Console.WriteLine("Remove again: " + uni.RemoveStudent("1234567890"));
        Console.WriteLine("Students left: " + uni.GetCount());
    }
}
