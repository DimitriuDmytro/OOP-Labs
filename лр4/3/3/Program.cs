using System;

class Patient
{
    public string Name;
}

class Room
{
    public int Number;
    public Patient[] Patients = new Patient[3];
    public int Count = 0;
}

class Department
{
    public string Name;
    public Room[] Rooms = new Room[20];
    public int RoomCount = 0;

    public void AddPatient(string patientName)
    {
        if (RoomCount == 0)
        {
            Rooms[0] = new Room();
            Rooms[0].Number = 1;
            RoomCount = 1;
        }

        for (int i = 0; i < RoomCount; i++)
        {
            if (Rooms[i].Count < 3)
            {
                Rooms[i].Patients[Rooms[i].Count] = new Patient() { Name = patientName };
                Rooms[i].Count++;
                return;
            }
        }

        Rooms[RoomCount] = new Room();
        Rooms[RoomCount].Number = RoomCount + 1;
        Rooms[RoomCount].Patients[0] = new Patient() { Name = patientName };
        Rooms[RoomCount].Count = 1;
        RoomCount++;
    }
}

class Doctor
{
    public string FirstName;
    public string LastName;
    public string[] Patients = new string[200];
    public int PatientCount = 0;
}

class Program
{
    static void Main()
    {
        Department[] departments = new Department[100];
        int depCount = 0;

        Doctor[] doctors = new Doctor[200];
        int docCount = 0;

        Console.WriteLine("Введіть дані пацієнтів у форматі: {Відділення} {Ім'я_лікаря} {Прізвище_лікаря} {Пацієнт}");
        Console.WriteLine("Коли закінчите вводити пацієнтів, напишіть: Output");

        while (true)
        {
            string line = Console.ReadLine();
            if (line == "Output") break;

            string[] parts = line.Split(' ');
            string depName = parts[0];
            string docFirst = parts[1];
            string docLast = parts[2];
            string patient = parts[3];

            Department dep = null;
            for (int i = 0; i < depCount; i++)
            {
                if (departments[i].Name == depName)
                {
                    dep = departments[i];
                    break;
                }
            }
            if (dep == null)
            {
                dep = new Department() { Name = depName };
                departments[depCount] = dep;
                depCount++;
            }
            dep.AddPatient(patient);

            Doctor doc = null;
            for (int i = 0; i < docCount; i++)
            {
                if (doctors[i].FirstName == docFirst && doctors[i].LastName == docLast)
                {
                    doc = doctors[i];
                    break;
                }
            }
            if (doc == null)
            {
                doc = new Doctor() { FirstName = docFirst, LastName = docLast };
                doctors[docCount] = doc;
                docCount++;
            }
            doc.Patients[doc.PatientCount] = patient;
            doc.PatientCount++;
        }

        Console.WriteLine("Введіть команду для виводу інформації (відділення / відділення + палата / лікар).");
        Console.WriteLine("Напишіть End, щоб завершити.");

        while (true)
        {
            string command = Console.ReadLine();
            if (command == "End") break;

            string[] parts = command.Split(' ');
            if (parts.Length == 1)
            {
                string depName = parts[0];
                Department dep = null;
                for (int i = 0; i < depCount; i++)
                {
                    if (departments[i].Name == depName) dep = departments[i];
                }
                if (dep != null)
                {
                    for (int r = 0; r < dep.RoomCount; r++)
                    {
                        for (int p = 0; p < dep.Rooms[r].Count; p++)
                        {
                            Console.WriteLine(dep.Rooms[r].Patients[p].Name);
                        }
                    }
                }
            }
            else if (parts.Length == 2)
            {
                int roomNum;
                if (int.TryParse(parts[1], out roomNum))
                {
                    string depName = parts[0];
                    Department dep = null;
                    for (int i = 0; i < depCount; i++)
                    {
                        if (departments[i].Name == depName) dep = departments[i];
                    }
                    if (dep != null && roomNum <= dep.RoomCount)
                    {
                        string[] names = new string[dep.Rooms[roomNum - 1].Count];
                        for (int i = 0; i < dep.Rooms[roomNum - 1].Count; i++)
                        {
                            names[i] = dep.Rooms[roomNum - 1].Patients[i].Name;
                        }
                        Array.Sort(names, 0, names.Length);
                        for (int i = 0; i < names.Length; i++)
                        {
                            Console.WriteLine(names[i]);
                        }
                    }
                }
                else
                {
                    string first = parts[0];
                    string last = parts[1];
                    Doctor doc = null;
                    for (int i = 0; i < docCount; i++)
                    {
                        if (doctors[i].FirstName == first && doctors[i].LastName == last) doc = doctors[i];
                    }
                    if (doc != null)
                    {
                        string[] names = new string[doc.PatientCount];
                        for (int i = 0; i < doc.PatientCount; i++)
                        {
                            names[i] = doc.Patients[i];
                        }
                        Array.Sort(names, 0, doc.PatientCount);
                        for (int i = 0; i < doc.PatientCount; i++)
                        {
                            Console.WriteLine(names[i]);
                        }
                    }
                }
            }
        }
    }
}
