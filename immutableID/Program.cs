using System;

namespace immutableID
{
    class Student
    {
        // auto-implemented properties
        public int Id { get; init; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // default constructor
        public Student()
        {
            Id = 0;
            FirstName = "";
            LastName = "";
        }
        // immutable constructor
        public Student(int i)
        {
            Id = i;
            FirstName = string.Empty;
            LastName = string.Empty;
        }
        // parameterized constructor
        public Student(int i, string First, string Last)
        {
            Id = i;
            FirstName = First;
            LastName = Last;
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                Student jim = new Student(007);
                jim.FirstName = "James";
                jim.LastName = "Bond";

                Student chuck = new Student(10, "Charlie", "Brown");
                DisplayStudent(chuck);
                DisplayStudent(jim);

            }

            public static void DisplayStudent(Student student)
            {
                Console.WriteLine();
                Console.WriteLine($"ID: {student.Id} Name: {student.FirstName} {student.LastName}");
            }
        }
    }
}