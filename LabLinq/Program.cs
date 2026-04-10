using LabLinq;
using System.IO;


string path = @"C:\Users\Karen\OneDrive\Pictures\Screenshots";
//ShowLargeFileWithoutLinq(path);
ShowLargeFileWithLinq(path);

//static void ShowLargeFileWithoutLinq(string path)
//{
//    DirectoryInfo directory = new DirectoryInfo(path);
//    FileInfo[] files = directory.GetFiles();

//    Array.Sort(files, new FileInfoComparer());

//    //foreach (FileInfo file in files)
//    //{
//    //    Console.WriteLine($"{file.Name} : {file.Length}");
//    //}

//    for (int i = 0; i < 5; i++)
//    {
//        FileInfo file = files[i];
//        Console.WriteLine($"{file.Name, -50} : {file.Length, 10:N0}");
//    }
//}

static void ShowLargeFileWithLinq(string path)
{
    //var query = from file in new DirectoryInfo(path).GetFiles()
    //            orderby file.Length descending
    //            select file;

    var query = new DirectoryInfo(path).GetFiles()
                .OrderByDescending(f => f.Length);
    //          .Take(5); 

    foreach (var file in query.Take(5))
    {
        Console.WriteLine($"{file.Name, - 50} : {file.Length, 10:N0}");
    }
}