using System;
using System.Collections.Generic;
using System.Linq;

namespace Task3
{
    public delegate void JobDoneEventHandler(Job job);

    public class Job
    {
        public string Name { get; }
        public int HoursRequired { get; private set; }
        public Employee Employee { get; }
        public event JobDoneEventHandler JobDone;

        public Job(string name, int hoursRequired, Employee employee)
        {
            Name = name;
            HoursRequired = hoursRequired;
            Employee = employee;
        }

        public void Update()
        {
            HoursRequired -= Employee.WorkHoursPerWeek;
            if (HoursRequired <= 0)
            {
                Console.WriteLine($"Job {Name} done!");
                JobDone?.Invoke(this);
            }
        }

        public override string ToString() => $"Job: {Name} Hours Remaining: {HoursRequired}";
    }

    public abstract class Employee
    {
        public string Name { get; }
        public int WorkHoursPerWeek { get; }
        protected Employee(string name, int hoursPerWeek)
        {
            Name = name;
            WorkHoursPerWeek = hoursPerWeek;
        }
    }

    public class StandardEmployee : Employee
    {
        public StandardEmployee(string name) : base(name, 40) { }
    }

    public class PartTimeEmployee : Employee
    {
        public PartTimeEmployee(string name) : base(name, 20) { }
    }

    class Program
    {
        static void Main()
        {
            var employees = new List<Employee>();
            var jobs = new List<Job>();

            string input;
            while ((input = Console.ReadLine()) != "End")
            {
                var parts = input.Split();
                switch (parts[0])
                {
                    case "StandardEmployee":
                        employees.Add(new StandardEmployee(parts[1]));
                        break;

                    case "PartTimeEmployee":
                        employees.Add(new PartTimeEmployee(parts[1]));
                        break;

                    case "Job":
                        string jobName = parts[1];
                        int hours = int.Parse(parts[2]);
                        string empName = parts[3];
                        var emp = employees.First(e => e.Name == empName);
                        var job = new Job(jobName, hours, emp);
                        job.JobDone += j => jobs.Remove(j);
                        jobs.Add(job);
                        break;

                    case "Pass":
                        foreach (var j in jobs.ToList())
                            j.Update();
                        break;

                    case "Status":
                        foreach (var j in jobs)
                            Console.WriteLine(j);
                        break;
                }
            }
        }
    }
}
