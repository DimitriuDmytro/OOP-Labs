using System;

public class Human
{
    private string firstName;
    private string lastName;

    public Human(string firstName, string lastName)
    {
        this.FirstName = firstName;
        this.LastName = lastName;
    }

    public string FirstName
    {
        get { return firstName; }
        protected set
        {
            if (!char.IsUpper(value[0]))
                throw new ArgumentException($"Expected upper case letter! Argument: firstName");
            if (value.Length < 4)
                throw new ArgumentException($"Expected length at least 4 symbols! Argument: firstName");
            firstName = value;
        }
    }

    public string LastName
    {
        get { return lastName; }
        protected set
        {
            if (!char.IsUpper(value[0]))
                throw new ArgumentException($"Expected upper case letter! Argument: lastName");
            if (value.Length < 3)
                throw new ArgumentException($"Expected length at least 3 symbols! Argument: lastName");
            lastName = value;
        }
    }
}

public class Student : Human
{
    private string facultyNumber;

    public Student(string firstName, string lastName, string facultyNumber)
        : base(firstName, lastName)
    {
        this.FacultyNumber = facultyNumber;
    }

    public string FacultyNumber
    {
        get { return facultyNumber; }
        private set
        {
            if (value.Length < 5 || value.Length > 10)
                throw new ArgumentException("Invalid faculty number!");
            for (int i = 0; i < value.Length; i++)
            {
                if (!char.IsLetterOrDigit(value[i]))
                    throw new ArgumentException("Invalid faculty number!");
            }
            facultyNumber = value;
        }
    }

    public override string ToString()
    {
        return "First Name: " + FirstName + "" +
               "Last Name: " + LastName + "" +
               "Faculty number: " + FacultyNumber;
    }
}

public class Worker : Human
{
    private decimal weekSalary;
    private decimal workHoursPerDay;

    public Worker(string firstName, string lastName, decimal weekSalary, decimal workHoursPerDay)
        : base(firstName, lastName)
    {
        this.WeekSalary = weekSalary;
        this.WorkHoursPerDay = workHoursPerDay;
    }

    public decimal WeekSalary
    {
        get { return weekSalary; }
        private set
        {
            if (value <= 10)
                throw new ArgumentException("Error!!! Argument: weekSalary");
            weekSalary = value;
        }
    }

    public decimal WorkHoursPerDay
    {
        get { return workHoursPerDay; }
        private set
        {
            if (value < 1 || value > 12)
                throw new ArgumentException("Error!!! Argument: workHoursPerDay");
            workHoursPerDay = value;
        }
    }

    public decimal SalaryPerHour()
    {
        return WeekSalary / (WorkHoursPerDay * 5);
    }

    public override string ToString()
    {
        return "First Name: " + FirstName + "" +
               "Last Name: " + LastName + "" +
               "Week Salary: " + WeekSalary.ToString("F2") + "" +
               "Hours per day: " + WorkHoursPerDay.ToString("F2") + "" +
               "Salary per hour: " + SalaryPerHour().ToString("F2");
    }
}

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Введіть дані студента (ім'я прізвище номер факультету): ");
            string[] studentInput = Console.ReadLine().Split(' ');
            if (studentInput.Length != 3)
            {
                Console.WriteLine("Невірний формат даних студента!");
                return;
            }

            Student student = new Student(studentInput[0], studentInput[1], studentInput[2]);

            Console.Write("Введіть дані працівника (ім'я прізвище зарплата години на день): ");
            string[] workerInput = Console.ReadLine().Split(' ');
            if (workerInput.Length != 4)
            {
                Console.WriteLine("Невірний формат даних працівника!");
                return;
            }

            decimal weekSalary = decimal.Parse(workerInput[2]);
            decimal workHours = decimal.Parse(workerInput[3]);
            Worker worker = new Worker(workerInput[0], workerInput[1], weekSalary, workHours);

            Console.WriteLine();
            Console.WriteLine(student);
            Console.WriteLine();
            Console.WriteLine(worker);
        }
        catch (ArgumentException ae)
        {
            Console.WriteLine(ae.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("Невірний формат числового значення!");
        }
    }
}
