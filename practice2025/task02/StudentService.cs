using System.Collections.Generic;
using System.Linq;

namespace task02;

public class StudentService
{
    private readonly List<Student> _items;

    public StudentService(List<Student> items) => _items = items;

    public IEnumerable<Student> GetStudentsByFaculty(string dept) =>
        _items.Where(x => x.Faculty == dept);

    public IEnumerable<Student> GetStudentsWithMinAverageGrade(double threshold) =>
        _items.Where(x => x.Grades.Count > 0 && x.Grades.Average() >= threshold);

    public IEnumerable<Student> GetStudentsOrderedByName() =>
        _items.OrderBy(x => x.Name);

    public ILookup<string, Student> GroupStudentsByFaculty() =>
        _items.ToLookup(x => x.Faculty);

    public string GetFacultyWithHighestAverageGrade() =>
        _items
            .GroupBy(x => x.Faculty)
            .Select(grp => new
            {
                Key = grp.Key,
                Avg = grp.SelectMany(x => x.Grades).DefaultIfEmpty(0).Average()
            })
            .OrderByDescending(entry => entry.Avg)
            .Select(entry => entry.Key)
            .FirstOrDefault() ?? string.Empty;
}
