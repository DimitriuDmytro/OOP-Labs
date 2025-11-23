using System;

namespace MilitaryElite
{
    interface ISoldier
    {
        int Id { get; }
        string FirstName { get; }
        string LastName { get; }
    }

    interface IPrivate : ISoldier
    {
        double Salary { get; }
    }

    interface ILeutenantGeneral : IPrivate
    {
        IPrivate[] Privates { get; }
    }

    interface IEngineer : IPrivate
    {
        string Corps { get; }
        Repair[] Repairs { get; }
    }

    interface ICommando : IPrivate
    {
        string Corps { get; }
        Mission[] Missions { get; }
    }

    interface ISpy : ISoldier
    {
        int CodeNumber { get; }
    }

    class Soldier : ISoldier
    {
        public int Id { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }

        public Soldier(int id, string firstName, string lastName)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
        }

        public override string ToString()
        {
            return $"Name: {FirstName} {LastName} Id: {Id}";
        }
    }

    class Private : Soldier, IPrivate
    {
        public double Salary { get; private set; }

        public Private(int id, string firstName, string lastName, double salary)
            : base(id, firstName, lastName)
        {
            Salary = salary;
        }

        public override string ToString()
        {
            return $"{base.ToString()} Salary: {Salary:F2}";
        }
    }

    class LeutenantGeneral : Private, ILeutenantGeneral
    {
        public IPrivate[] Privates { get; private set; }

        public LeutenantGeneral(int id, string firstName, string lastName, double salary, IPrivate[] privates)
            : base(id, firstName, lastName, salary)
        {
            Privates = privates;
        }

        public override string ToString()
        {
            string result = $"{base.ToString()}\nPrivates:";
            for (int i = 0; i < Privates.Length; i++)
            {
                result += "\n " + Privates[i].ToString();
            }
            return result;
        }
    }

    class Repair
    {
        public string PartName { get; private set; }
        public int HoursWorked { get; private set; }

        public Repair(string partName, int hoursWorked)
        {
            PartName = partName;
            HoursWorked = hoursWorked;
        }

        public override string ToString()
        {
            return $" Part Name: {PartName} Hours Worked: {HoursWorked}";
        }
    }

    class Engineer : Private, IEngineer
    {
        public string Corps { get; private set; }
        public Repair[] Repairs { get; private set; }

        public Engineer(int id, string firstName, string lastName, double salary, string corps, Repair[] repairs)
            : base(id, firstName, lastName, salary)
        {
            Corps = corps;
            Repairs = repairs;
        }

        public override string ToString()
        {
            string result = $"{base.ToString()}\nCorps: {Corps}\nRepairs:";
            for (int i = 0; i < Repairs.Length; i++)
            {
                result += "\n" + Repairs[i].ToString();
            }
            return result;
        }
    }

    class Mission
    {
        public string CodeName { get; private set; }
        public string State { get; private set; }

        public Mission(string codeName, string state)
        {
            CodeName = codeName;
            State = state;
        }

        public void CompleteMission()
        {
            State = "Finished";
        }

        public override string ToString()
        {
            return $" Code Name: {CodeName} State: {State}";
        }
    }

    class Commando : Private, ICommando
    {
        public string Corps { get; private set; }
        public Mission[] Missions { get; private set; }

        public Commando(int id, string firstName, string lastName, double salary, string corps, Mission[] missions)
            : base(id, firstName, lastName, salary)
        {
            Corps = corps;
            Missions = missions;
        }

        public override string ToString()
        {
            string result = $"{base.ToString()}\nCorps: {Corps}\nMissions:";
            for (int i = 0; i < Missions.Length; i++)
            {
                result += "\n" + Missions[i].ToString();
            }
            return result;
        }
    }

    class Spy : Soldier, ISpy
    {
        public int CodeNumber { get; private set; }

        public Spy(int id, string firstName, string lastName, int codeNumber)
            : base(id, firstName, lastName)
        {
            CodeNumber = codeNumber;
        }

        public override string ToString()
        {
            return $"{base.ToString()}\nCode Number: {CodeNumber}";
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Вводьте інформацію про солдатів. Для завершення введіть: End");

            IPrivate[] privates = new IPrivate[1000];
            int privateCount = 0;

            string line;
            while ((line = Console.ReadLine()) != "End")
            {
                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string type = parts[0];

                if (type == "Private")
                {
                    int id = int.Parse(parts[1]);
                    string firstName = parts[2];
                    string lastName = parts[3];
                    double salary = double.Parse(parts[4]);
                    Private p = new Private(id, firstName, lastName, salary);
                    privates[privateCount++] = p;
                    Console.WriteLine(p.ToString());
                }
                else if (type == "LeutenantGeneral")
                {
                    int id = int.Parse(parts[1]);
                    string firstName = parts[2];
                    string lastName = parts[3];
                    double salary = double.Parse(parts[4]);
                    IPrivate[] generalsPrivates = new IPrivate[parts.Length - 5];
                    int count = 0;
                    for (int i = 5; i < parts.Length; i++)
                    {
                        int pid = int.Parse(parts[i]);
                        for (int j = 0; j < privateCount; j++)
                        {
                            if (privates[j] != null && privates[j].Id == pid)
                            {
                                generalsPrivates[count++] = privates[j];
                            }
                        }
                    }
                    IPrivate[] actualPrivates = new IPrivate[count];
                    for (int i = 0; i < count; i++) actualPrivates[i] = generalsPrivates[i];
                    LeutenantGeneral lg = new LeutenantGeneral(id, firstName, lastName, salary, actualPrivates);
                    Console.WriteLine(lg.ToString());
                }
                else if (type == "Engineer")
                {
                    int id = int.Parse(parts[1]);
                    string firstName = parts[2];
                    string lastName = parts[3];
                    double salary = double.Parse(parts[4]);
                    string corps = parts[5];
                    if (corps != "Airforces" && corps != "Marines") continue;
                    int repairsCount = (parts.Length - 6) / 2;
                    Repair[] repairs = new Repair[repairsCount];
                    int index = 0;
                    for (int i = 6; i < parts.Length - 1; i += 2)
                    {
                        string part = parts[i];
                        int hours = int.Parse(parts[i + 1]);
                        repairs[index++] = new Repair(part, hours);
                    }
                    Engineer e = new Engineer(id, firstName, lastName, salary, corps, repairs);
                    Console.WriteLine(e.ToString());
                }
                else if (type == "Commando")
                {
                    int id = int.Parse(parts[1]);
                    string firstName = parts[2];
                    string lastName = parts[3];
                    double salary = double.Parse(parts[4]);
                    string corps = parts[5];
                    if (corps != "Airforces" && corps != "Marines") continue;
                    int missionsCount = (parts.Length - 6) / 2;
                    Mission[] missions = new Mission[missionsCount];
                    int index = 0;
                    for (int i = 6; i < parts.Length - 1; i += 2)
                    {
                        string codeName = parts[i];
                        string state = parts[i + 1];
                        if (state != "inProgress" && state != "Finished") continue;
                        missions[index++] = new Mission(codeName, state);
                    }
                    Mission[] validMissions = new Mission[index];
                    for (int i = 0; i < index; i++) validMissions[i] = missions[i];
                    Commando c = new Commando(id, firstName, lastName, salary, corps, validMissions);
                    Console.WriteLine(c.ToString());
                }
                else if (type == "Spy")
                {
                    int id = int.Parse(parts[1]);
                    string firstName = parts[2];
                    string lastName = parts[3];
                    int codeNumber = int.Parse(parts[4]);
                    Spy s = new Spy(id, firstName, lastName, codeNumber);
                    Console.WriteLine(s.ToString());
                }
            }
        }
    }
}
