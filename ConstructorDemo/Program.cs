namespace ConstructorDemo
{
    public class Student
    {
        //Property
        public int Id { get; set; }
        public string? Name { get; set; }
        public int RollNumber { get; set; }

        //Default Constructor
        public Student()
        {
            Id = 0;
            Name = "Unknown";
            RollNumber = 0;
        }
        //Parametrized Constructor
        public Student(int id, string name, int rollNumber)
        {
            Id = id;
            Name = name;
            RollNumber = rollNumber;
        }
        //Constructor Overloading
        public Student(string name)
        {
            Id = 0;
            Name = name;
            RollNumber = 0;
        }
        public void Display()
        {
            Console.WriteLine("Student Details");
            Console.WriteLine($"{Name}");
            Console.WriteLine($"{RollNumber}");
            Console.WriteLine($"{Id}");
        }
    }

    class Program
    {
        public static void Main()
        {
            Student student = new Student();
            Console.WriteLine("Default Constructor");
            student.Display();

            Student studentP = new Student(1, "Nischal", 12);
            Console.WriteLine("Parameterized Constructor");
            studentP.Display();

            Student studentC = new Student("Alka");
            Console.WriteLine("Constructor Overloading");
            studentC.Display();


            Console.ReadKey();
        }
    }
}