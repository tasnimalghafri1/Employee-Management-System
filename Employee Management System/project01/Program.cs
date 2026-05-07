using System;
using System.Collections.Generic;

// Base Class
class Employee
{
    // Private fields (Encapsulation) : ما يصير نعدل عليها 
    private int id;
    private double salary;

    // Public Properties with validation
    public int Id
    {
        get { return id; }
        set
        {
            if (value > 0)
                id = value;
            else
                Console.WriteLine("ID must be greater than 0 !!");
        }
    }

    public double Salary
    {
        get { return salary; }
        set
        {
            if (value >= 0)
                salary = value;
            else
                Console.WriteLine("Salary cannot be negative.");
        }
    }

    // Additional Public Members (Auto Properties):تستخدم لتخزين البيانات بسهولة
    
    public string Name { get; set; }
    public string Department { get; set; }

    // Constructor
    public Employee(int id, string name, string department, double salary)
    {
        Id = id;
        Name = name;
        Department = department;
        Salary = salary;
    }

    // Virtual Method (Polymorphism)
    public virtual void Work()
    {
        Console.WriteLine("Employee is working");
    }

    // Display Employee Info
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Department: {Department}");
        Console.WriteLine($"Salary: {Salary}");
    }
}

// Derived Class: Developer 
class Developer : Employee //Developer يرث من Employee
{
    public string ProgrammingLanguage { get; set; }

    public Developer(int id, string name, string department,
                     double salary, string programmingLanguage)
        : base(id, name, department, salary)
    {
        ProgrammingLanguage = programmingLanguage;
    }

    // Override Work()
    public override void Work()
    {
        Console.WriteLine("Developer is writing code");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Programming Language: {ProgrammingLanguage}");
    }
}

// Derived Class: Designer
class Designer : Employee
{
    public string DesignTool { get; set; }

    public Designer(int id, string name, string department,
                    double salary, string designTool)
        : base(id, name, department, salary)
    {
        DesignTool = designTool;
    }

    // Override Work()
    public override void Work()
    {
        Console.WriteLine("Designer is creating UI designs");
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Design Tool: {DesignTool}");
    }
}

// Main Program
class Program
{
    static void Main(string[] args)
    {
        // Polymorphism: List of Employee objects
        List<Employee> employees = new List<Employee>();

        employees.Add(new Developer(1, "Tasnim", "IT", 2500, "C#"));
        employees.Add(new Designer(2, "Shrouq", "Creative", 2200, "Figma"));

        // Loop through employees
        foreach (Employee emp in employees)
        {
            emp.DisplayInfo();
            emp.Work();
            Console.WriteLine("----------------------");
        }

        // Demonstrating Encapsulation Validation
        Developer dev = new Developer(-1, "Shahad", "IT", -500, "Java");

        Console.ReadLine();
    }
}