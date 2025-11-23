using System;

class Employee
{
    public string Name;
    public decimal Salary;
    public string Position;
    public string Department;
    public string Email;
    public int Age;

    public Employee(string name, decimal salary, string position, string department)
    {
        Name = name;
        Salary = salary;
        Position = position;
        Department = department;
        Email = "н/д";
        Age = -1;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Введіть кількість працівників: ");
        int n = int.Parse(Console.ReadLine());
        Employee[] employees = new Employee[n];

        Console.WriteLine("Введіть дані у форматі:");
        Console.WriteLine("Ім’я Зарплата Посада Відділ [Email] [Вік]\n");

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Працівник {i + 1}: ");
            string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string name = parts[0];
            decimal salary = decimal.Parse(parts[1]);
            string position = parts[2];
            string department = parts[3];

            Employee emp = new Employee(name, salary, position, department);

            if (parts.Length == 5)
            {
                if (parts[4].Contains("@"))
                    emp.Email = parts[4];
                else
                    emp.Age = int.Parse(parts[4]);
            }
            else if (parts.Length == 6)
            {
                emp.Email = parts[4];
                emp.Age = int.Parse(parts[5]);
            }

            employees[i] = emp;
        }

        string bestDepartment = "";
        decimal bestAverage = 0;

        for (int i = 0; i < n; i++)
        {
            string dept = employees[i].Department;
            decimal sum = 0;
            int count = 0;

            for (int j = 0; j < n; j++)
            {
                if (employees[j].Department == dept)
                {
                    sum += employees[j].Salary;
                    count++;
                }
            }

            decimal avg = sum / count;
            if (avg > bestAverage)
            {
                bestAverage = avg;
                bestDepartment = dept;
            }
        }

        Console.WriteLine($"Відділ з найвищою середньою зарплатою: {bestDepartment}");

        for (int i = 0; i < n - 1; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                if (employees[i].Salary < employees[j].Salary)
                {
                    Employee temp = employees[i];
                    employees[i] = employees[j];
                    employees[j] = temp;
                }
            }
        }

        Console.WriteLine("Працівники з цього відділу:");
        for (int i = 0; i < n; i++)
        {
            if (employees[i].Department == bestDepartment)
            {
                string ageOutput = employees[i].Age == -1 ? "н/д" : employees[i].Age.ToString();
                Console.WriteLine($"{employees[i].Name} {employees[i].Salary:F2} {employees[i].Email} {ageOutput}");
            }
        }
    }
}
