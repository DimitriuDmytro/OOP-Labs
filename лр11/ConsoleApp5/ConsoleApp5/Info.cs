using System;

namespace ConsoleApp5
{
    [AttributeUsage(AttributeTargets.Class)]
    public class Info : Attribute
    {
        public string Author { get; }
        public int Revision { get; }
        public string Description { get; }
        public string[] Reviewers { get; }

        public Info(string author, int revision, string description, params string[] reviewers)
        {
            Author = author;
            Revision = revision;
            Description = description;
            Reviewers = reviewers;
        }
    }
}
