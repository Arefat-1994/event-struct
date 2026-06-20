using System;

public struct Student
{
    public string name;
    public string sex;
    public int id;

    // Correct constructor
    public Student(string name, string sex, int id)
    {
        this.name = name;  // use 'this' to refer to the struct fields
        this.sex = sex;
        this.id = id;
    }

    // Override ToString() to display info
    public override string ToString()
    {
        return $"Student(Name: {name}, Sex: {sex}, ID: {id})";
    }
}

class Program
{
    static void Main()
    {
        // Create an instance of Student
        Student s1 = new Student("Arefat", "Male", 14534);

        // Display the student information
        Console.WriteLine(s1);
    }
}
