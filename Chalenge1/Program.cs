using System.Runtime.InteropServices;

namespace Chalenge1
{
    class Employee
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }
       
        public Employee(string name, decimal salary)
        {
            Name = name;
            Salary = salary;
            
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Salary: {Salary}");
        }
    }

    class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }
        public Developer(string name, decimal salary, string programmingLanguage)
            : base(name, salary)
        {
            ProgrammingLanguage = programmingLanguage;
        }
        public void DisplayDeveloperInfo()
        {
            DisplayInfo();
            Console.WriteLine($"Programming Language: {ProgrammingLanguage}");
        }
    }

    class SeniorDeveloper : Developer
    {
        public int YearsOfExperience { get; set; }
        public SeniorDeveloper(string name, decimal salary, string programmingLanguage, int yearsOfExperience)
            : base(name, salary, programmingLanguage)
        {
            YearsOfExperience = yearsOfExperience;
        }
        public void DisplaySeniorDeveloperInfo()
        {
            DisplayDeveloperInfo();
            Console.WriteLine($"Years of Experience: {YearsOfExperience}");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee("Ahmed Ali", 5000);
            emp.DisplayInfo();

            Developer dev = new Developer("Mohamed Hassan", 60000m, "C#");
            dev.DisplayDeveloperInfo();

            SeniorDeveloper seniorDev = new SeniorDeveloper("Amer", 70000m, "Python", 5);
            seniorDev.DisplaySeniorDeveloperInfo();
        }
    }
}
