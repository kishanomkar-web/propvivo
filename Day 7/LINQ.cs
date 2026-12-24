using System;
using System.Collections.Generic;
using System.Linq;

// global declaration
public record StudentCourse(string StudentName, string CourseName);

class Program
{
    static void Main()
    {
        var studentService = new StudentService();

        // Query 1: Filter
        Console.WriteLine("=== Query 1: CS Department Students ===");
        foreach (var s in studentService.FilterData())
            Console.WriteLine($"{s.Id} - {s.Name} - {s.Department} - {s.Age} - {s.GPA}");

        // Query 2: Select / Projection
        Console.WriteLine("\n=== Query 2: Student Names Only ===");
        Console.WriteLine(string.Join(", ", studentService.GetStudentNames()));

        // Query 3: OrderBy & ThenBy
        Console.WriteLine("\n=== Query 3: Sorted by Department, then GPA (Desc) ===");
        foreach (var s in studentService.SortStudents())
            Console.WriteLine($"{s.Department} | {s.Name} | GPA: {s.GPA}");

        // Query 4: GroupBy
        Console.WriteLine("\n=== Query 4: Group Count by Department ===");
        foreach (var group in studentService.GroupByDepartment())
            Console.WriteLine($"{group.Key}: {group.Value} students");

        // Query 5: Join
        Console.WriteLine("\n=== Query 5: Students & Enrolled Courses ===");
        foreach (var item in studentService.GetStudentCourses())
            Console.WriteLine(item);

        // Query 6: Aggregate (Average)
        Console.WriteLine($"\n=== Query 6: Average CS GPA ===\n{studentService.GetAverageCsGpa():F2}");

        // Query 7: Any
        Console.WriteLine($"\n=== Query 7: Any Student GPA > 9.0? ===\n{studentService.HasTopScorer()}");

        // Query 8: FirstOrDefault
        Console.WriteLine("\n=== Query 8: First Student in CIVIL ===");
        var civilStudent = studentService.SafeSingleTimeRetrieval();
        Console.WriteLine(civilStudent?.Name ?? "No student found in CIVIL department.");

        // Query 9: Take (Top N)
        Console.WriteLine("\n=== Query 9: Top 2 Highest GPA Students ===");
        foreach (var s in studentService.GetTopTwoStudents())
            Console.WriteLine($"{s.Name} - GPA: {s.GPA}");

        // Query 10: Distinct
        Console.WriteLine("\n=== Query 10: Unique Departments ===");
        Console.WriteLine(string.Join(", ", studentService.GetUniqueDepartments()));

        // Query 11: Checking Conditions (Any & All)
        Console.WriteLine("\n=== Query 11: Checking Conditions ===");
        var (hasLowGpa, isAllAreAdults) = studentService.CheckingConditions();
        Console.WriteLine($"Any student failed (GPA < 7.0)? {hasLowGpa}");
        Console.WriteLine($"All students are adults (Age >= 18)? {isAllAreAdults}");

        // Query 12: Basic Aggregations (Count, Average, Max, Min)
        Console.WriteLine("\n=== Query 12: Basic Aggregations ===");
        var (totalCsStudents, averageGpa, highestGpa, lowestGpa) = studentService.BasicAggregations();
        Console.WriteLine($"Total CS Students: {totalCsStudents}");
        Console.WriteLine($"Overall Average GPA: {averageGpa:F2}");
        Console.WriteLine($"Highest GPA: {highestGpa}");
        Console.WriteLine($"Lowest GPA: {lowestGpa}");

        // Query 13: Remove Duplicates (Distinct)
        Console.WriteLine("\n=== Query 13: Remove Duplicates (Unique Departments) ===");
        Console.WriteLine(string.Join(", ", studentService.RemoveDuplicates()));

        // Query 14: Grouping Data (GroupBy with Average GPA)
        Console.WriteLine("\n=== Query 14: Grouping Data by Department ===");
        foreach (var group in studentService.GroupingData())
            Console.WriteLine($"{group.Department} | Count: {group.StudentCount} | Avg GPA: {group.AverageGpa}");

        // Query 15: Inner Join (Strongly-typed record)
        Console.WriteLine("\n=== Query 15: Inner Join (StudentCourse) ===");
        foreach (var sc in studentService.InnerJoin())
            Console.WriteLine($"{sc.StudentName} - {sc.CourseName}");

        // Query 16: Flattening Nested Collections (SelectMany)
        Console.WriteLine("\n=== Query 16: Unique Student Skills (SelectMany) ===");
        Console.WriteLine(string.Join(", ", studentService.FlattingNestedCollections()));
    }
}

public class StudentService
{
    public record Student(int Id, string Name, string Department, int Age, double GPA);
    public record CourseEnrollment(int StudentId, string CourseName);
    public record StudentGroupingData(string Department, int StudentCount, decimal AverageGpa);

    private readonly List<Student> _students;
    private readonly List<CourseEnrollment> _enrollments;

    public StudentService()
    {
        _students = GetStudents();
        _enrollments = GetCourseEnrollments();
    }

    /// <summary>
    /// Returns all student records.
    /// </summary>
    public List<Student> GetStudents() => new()
    {
        new(1, "Aarav",  "CS",   20, 8.9),
        new(2, "Priya",  "CS",   21, 9.4),
        new(3, "Rohan",  "ECE",  22, 7.2),
        new(4, "Ananya", "MECH", 20, 8.1),
        new(5, "Vikram", "CS",   23, 6.5),
        new(6, "Neha",   "ECE",  21, 8.9),
        new(7, "Kabir",  "MECH", 22, 7.8)
    };

    /// <summary>
    /// Returns course enrollment records.
    /// </summary>
    public List<CourseEnrollment> GetCourseEnrollments() => new()
    {
        new(1, "Data Structures"),
        new(1, "Operating Systems"),
        new(2, "AI & ML"),
        new(3, "Digital Circuits"),
        new(6, "Embedded Systems")
    };

    /// <summary>
    /// Query 1 - Filtering - Where
    /// Goal: Get all students belonging to the "CS" department.
    /// </summary>
    public List<Student> FilterData()
    {
        return _students
            .Where(s => s.Department == "CS")
            .ToList();
    }

    /// <summary>
    /// Query 2 - Projection - Select
    /// Goal: Extract only the names of all students.
    /// </summary>
    public List<string> GetStudentNames()
    {
        return _students
            .Select(s => s.Name)
            .ToList();
    }

    /// <summary>
    /// Query 3 - Sorting - OrderBy / ThenByDescending
    /// Goal: Sort students by Department ascending, then by GPA descending.
    /// </summary>
    public List<Student> SortStudents()
    {
        return _students
            .OrderBy(s => s.Department)
            .ThenByDescending(s => s.GPA)
            .ToList();
    }

    /// <summary>
    /// Query 4 - Grouping - GroupBy
    /// Goal: Count how many students are in each department.
    /// </summary>
    public Dictionary<string, int> GroupByDepartment()
    {
        return _students
            .GroupBy(s => s.Department)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    /// <summary>
    /// Query 5 - Joining - Join
    /// Goal: Match students with their enrolled course names using StudentId.
    /// </summary>
    public List<string> GetStudentCourses()
    {
        return _students
            .Join(
                _enrollments,
                s => s.Id,
                e => e.StudentId,
                (s, e) => $"{s.Name} -> {e.CourseName}"
            )
            .ToList();
    }

    /// <summary>
    /// Query 6 - Aggregation - Average
    /// Goal: Calculate the average GPA of CS department students.
    /// </summary>
    public double GetAverageCsGpa()
    {
        return _students
            .Where(s => s.Department == "CS")
            .Average(s => s.GPA);
    }

    /// <summary>
    /// Query 7 - Quantifier - Any
    /// Goal: Check if any student has a GPA greater than 9.0.
    /// </summary>
    public bool HasTopScorer()
    {
        return _students.Any(s => s.GPA > 9.0);
    }

    /// <summary>
    /// Query 8 - Safe Single Item Lookup - FirstOrDefault
    /// Goal: Find the first student in the "CIVIL" department without crashing if none exists.
    /// </summary>
    /// <returns>The first matching student, or null if none exists.</returns>
    public Student? SafeSingleTimeRetrieval()
    {
        return _students.FirstOrDefault(s => s.Department == "CIVIL");
    }

    /// <summary>
    /// Query 9 - Partitioning - Take
    /// Goal: Get the top 2 students with the highest GPA.
    /// </summary>
    public List<Student> GetTopTwoStudents()
    {
        return _students
            .OrderByDescending(s => s.GPA)
            .Take(2)
            .ToList();
    }

    /// <summary>
    /// Query 10 - Set Operation - Distinct
    /// Goal: Get a list of unique department names.
    /// </summary>
    public List<string> GetUniqueDepartments()
    {
        return _students
            .Select(s => s.Department)
            .Distinct()
            .ToList();
    }

    /// <summary>
    /// Query 11 - Checking Conditions (Any and All)
    /// Goal: Check if any student failed (GPA < 7.0) and whether all students are adults.
    /// </summary>
    /// <returns>Tuple values indicating if any student has low GPA and if all are adults.</returns>
    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    {
        bool hasLowGpa = _students.Any(s => s.GPA < 7.0);      // true (Vikram has 6.5)
        bool isAllAreAdults = _students.All(s => s.Age >= 18); // true (youngest is 20)

        return (hasLowGpa, isAllAreAdults);
    }

    /// <summary>
    /// Query 12 - Basic Aggregations (Count, Average, Max, Min)
    /// Goal: Get the total number of CS students, overall average GPA, highest GPA, and lowest GPA.
    /// </summary>
    /// <returns>Tuple containing CS student count, average GPA, highest GPA, and lowest GPA.</returns>
    public (int totalCsStudents, double averageGpa, double highestGpa, double lowestGpa) BasicAggregations()
    {
        int csCount = _students.Count(s => s.Department == "CS");
        double avgGpa = _students.Average(s => s.GPA);
        double highestGpa = _students.Max(s => s.GPA);
        double lowestGpa = _students.Min(s => s.GPA);

        return (csCount, avgGpa, highestGpa, lowestGpa);
    }

    /// <summary>
    /// Query 13 - Remove Duplicates (Distinct)
    /// Goal: List all unique departments offered.
    /// </summary>
    /// <returns>List of unique departments.</returns>
    public List<string> RemoveDuplicates()
    {
        return _students
            .Select(s => s.Department)
            .Distinct()
            .ToList();
    }

    /// <summary>
    /// Query 14 - Grouping Data (GroupBy)
    /// Goal: Group students by department and calculate the average GPA per department.
    /// </summary>
    /// <returns>List of grouped department data with student count and rounded average GPA.</returns>
    public List<StudentGroupingData> GroupingData()
    {
        return [.. _students.GroupBy(s => s.Department)
                            .Select(group => new StudentGroupingData(
                                group.Key,
                                group.Count(),
                                Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
                            ))];
    }

    /// <summary>
    /// Query 15 - Inner Join (Join)
    /// Goal: Join students and course enrollments into strongly-typed StudentCourse records.
    /// </summary>
    /// <returns>List of StudentCourse records matching students to their enrolled courses.</returns>
    public List<StudentCourse> InnerJoin()
    {
        var students = GetStudents();
        var enrollments = GetCourseEnrollments();

        return [.. students.Join(
                enrollments,
                student => student.Id,
                enrollment => enrollment.StudentId,
                (student, enrollment) => new StudentCourse(student.Name, enrollment.CourseName))];
    }

    /// <summary>
    /// Query 16 - Flattening Nested Collections (SelectMany)
    /// </summary>
    /// <returns>List of unique skills.</returns>
    public List<string> FlattingNestedCollections()
    {
        var studentSkills = new List<(string Name, List<string> Skills)>
        {
            ("Aarav", new() { "C#", "SQL" }),
            ("Priya", new() { "Python", "C#", "Docker" })
        };

        // Flattens List<List<string>> into IEnumerable<string> -> ["C#", "SQL", "Python", "Docker"]
        return [.. studentSkills.SelectMany(s => s.Skills).Distinct()];
    }
}