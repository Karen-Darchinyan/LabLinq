using HomeWorkLinq;

// 1) Find the last name of the students taking history.
var query = from s in students
            join c in studentsInCourses on s.StID equals c.StID
            where c.CourseName == "History"
            select s.LastName;

Console.WriteLine("1) Find the last name of the students taking history.");
foreach (var item in query)
{
    Console.WriteLine($"Student takink History: {item}");
}
Console.WriteLine();

// 2) Find the students with grades up to 90.
var query2 = from s in students
                 join c in studentsInCourses on s.StID equals c.StID
                 where c.Grade >= 90
                 select new
                 {
                     s.LastName,
                     c.Grade
                 };

Console.WriteLine("2) Find the students with grades up to 90.");
foreach (var item in query2)
{
    Console.WriteLine($"Students with grades up to 90: {item.LastName}, Grade: {item.Grade}");
}

// 3) Find the students with the average grades up to 80.


//void Print(dynamic query, string text)
//{
//    foreach (var item in query)
//    {
//        Console.WriteLine($"{text}: {item}");
//    }
//}

partial class Program
{
    static Student[] students = new Student[]
    {
        new Student { StID = 1, LastName = "Carson" },
        new Student { StID = 2, LastName = "Klassen" },
        new Student { StID = 3, LastName = "Fleming" },
        new Student { StID = 4, LastName = "Anderson" },
        new Student { StID = 5, LastName = "Petrosyan" },
        new Student { StID = 6, LastName = "Smith" },
        new Student { StID = 7, LastName = "Brown" },
        new Student { StID = 8, LastName = "Johnson" }
    };

    static CourseStudent[] studentsInCourses = new CourseStudent[]
    {
        new CourseStudent { CourseName = "Art", StID = 1, Grade = 85 },
        new CourseStudent { CourseName = "Art", StID = 2, Grade = 90 },
        new CourseStudent { CourseName = "Art", StID = 5, Grade = 78 },

        new CourseStudent { CourseName = "History", StID = 1, Grade = 88 },
        new CourseStudent { CourseName = "History", StID = 3, Grade = 92 },
        new CourseStudent { CourseName = "History", StID = 6, Grade = 81 },

        new CourseStudent { CourseName = "Physics", StID = 3, Grade = 75 },
        new CourseStudent { CourseName = "Physics", StID = 4, Grade = 89 },
        new CourseStudent { CourseName = "Physics", StID = 7, Grade = 95 },

        new CourseStudent { CourseName = "Math", StID = 2, Grade = 98 },
        new CourseStudent { CourseName = "Math", StID = 4, Grade = 87 },
        new CourseStudent { CourseName = "Math", StID = 8, Grade = 91 },

        new CourseStudent { CourseName = "Computer Science", StID = 5, Grade = 100 },
        new CourseStudent { CourseName = "Computer Science", StID = 6, Grade = 93 },
        new CourseStudent { CourseName = "Computer Science", StID = 8, Grade = 88 }
    };
};

