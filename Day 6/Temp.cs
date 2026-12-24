#:property PublishAot=false
using System;
using System.Reflection.Metadata.Ecma335;

public class Program
{
    static void Main()
    {
        var studentService = new StudentService();
        // Query 1 - Filter -
        // Goal: Find all Computer Science students.
        studentService.FilterData();

    }
}

public class StudentService
{
    //In C#, a record is a special reference type (introduced in C# 9) 
    // designed primarily for storing immutable data with built-in value-based equality.
    // using a record saved us from writing 20+ lines of boilerplate class code just to 
    // hold student data.

    // Define a temp DTOs
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record CourseEnrollment(int StudentId, string CourseName);

    public List<Student> GetStudents()
    {
        return
        [
            new(1, "Aarav",   "CS",   20, 8.9),
            new(2, "Priya",   "CS",   21, 9.4),
            new(3, "Rohan",   "ECE",  22, 7.2),
            new(4, "Ananya",  "MECH", 20, 8.1),
            new(5, "Vikram",  "CS",   23, 6.5),
            new(6, "Neha",    "ECE",  21, 8.9),
            new(7, "Kabir",   "MECH", 22, 7.8)
        ];
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    public List<Student> FilterData()
    {
        var students = GetStudents();
       // var csStudents = students.Where(s => s.Department == "CS");        
       //var csStudents = students.Where(s => s.Department == "CS" && s.GPA > 8.5);
       //var names = students.Select(s => s.Name);
        // var summaries = students.Select(s => new 
        // { 
        //     FullName = s.Name.ToUpper(), 
        //     IsHonors = s.GPA >= 8.5 
        // }).ToList();
        //return csStudents.ToList();
        // var sortedByDept = students.OrderBy(s => s.Department)
        //                            .ThenByDescending(s => s.GPA);


        /// Test summary
    /// </summary>
    /// <param name="firstNumber">Any number</param>
    /// <returns>List of students</returns>
    public List<Student> Pagination()
    {
        return [.. students.OrderByDescending(s => s.GPA)
                       .Skip(1)
                       .Take(2)];
    }

     /// <summary>
    /// Query 8 - Safe Single Item Lookup - FirstOrDefault
    /// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
    /// </summary>
    /// <returns>List of student</returns>
    public Student? SafeSingleTimeRetrival()
    {
        // Returns null instead of throwing InvalidOperationException (unlike .First())
        return students.FirstOrDefault<Student>(
            s => s.Department == "CIVIL");
    }

        return new List<Student>();
    }


}