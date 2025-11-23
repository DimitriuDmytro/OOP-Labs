using System;

namespace Task1
{
    public delegate void NameChangeEventHandler(object sender, NameChangeEventArgs args);

    public class NameChangeEventArgs : EventArgs
    {
        public string Name { get; private set; }
        public NameChangeEventArgs(string name) => Name = name;
    }

    public class Dispatcher
    {
        private string name;
        public event NameChangeEventHandler NameChange;
        public string Name
        {
            get => name;
            set
            {
                if (value == name) return;
                name = value;
                OnNameChange(new NameChangeEventArgs(name));
            }
        }
        protected virtual void OnNameChange(NameChangeEventArgs args)
        {
            NameChange?.Invoke(this, args);
        }
    }

    public class Handler
    {
        public void OnDispatcherNameChange(object sender, NameChangeEventArgs args)
        {
            Console.WriteLine($"Dispatcher's name changed to {args.Name}.");
        }
    }

    class Program
    {
        static void Main()
        {
            var dispatcher = new Dispatcher();
            var handler = new Handler();
            dispatcher.NameChange += handler.OnDispatcherNameChange;
            string line;
            while ((line = Console.ReadLine()) != null)
            {
                if (line == "End") break;
                dispatcher.Name = line;
            }
        }
    }
}
