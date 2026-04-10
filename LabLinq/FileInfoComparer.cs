using System.Diagnostics.CodeAnalysis;

namespace LabLinq;

public class FileInfoComparer : IComparer<FileInfo>
{
    public int Compare([AllowNull]  FileInfo x, [AllowNull]  FileInfo y)
    {
        return y.Length.CompareTo(x.Length);
    }
}
