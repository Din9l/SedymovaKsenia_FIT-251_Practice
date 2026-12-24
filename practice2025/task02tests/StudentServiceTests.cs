using System.Collections.Generic;
using System.Linq;
using task02;
using Xunit;

namespace task02tests;

public class StudentServiceTests
{
    private readonly StudentService _svc;

    public StudentServiceTests()
    {
        var sample = new List<Student>
        {
            new() { Name = "Мария", Faculty = "ИВТ", Grades = new List<int> { 5, 4, 5 } },
            new() { Name = "Борис", Faculty = "ИВТ", Grades = new List<int> { 3, 4, 3 } },
            new() { Name = "Ольга", Faculty = "Физика", Grades = new List<int> { 5, 5, 5 } }
        };
        _svc = new StudentService(sample);
    }

    [Fact]
    public void FilterByFaculty_ValidDept_MatchesCount()
    {
        var list = _svc.GetStudentsByFaculty("ИВТ").ToList();
        Assert.Equal(2, list.Count);
        Assert.True(list.All(x => x.Faculty == "ИВТ"));
    }

    [Fact]
    public void FilterByMinAverage_Threshold_ReturnsTopStudents()
    {
        var list = _svc.GetStudentsWithMinAverageGrade(4.5).ToList();
        Assert.Equal(2, list.Count);
        Assert.Contains(list, x => x.Name == "Мария");
        Assert.Contains(list, x => x.Name == "Ольга");
    }

    [Fact]
    public void OrderByName_Unsorted_ReturnsAlphabetical()
    {
        var names = _svc.GetStudentsOrderedByName().Select(x => x.Name).ToList();
        Assert.Equal(new[] { "Борис", "Мария", "Ольга" }, names);
    }

    [Fact]
    public void GroupByFaculty_MultipleDepts_CreatesLookup()
    {
        var lookup = _svc.GroupStudentsByFaculty();
        Assert.Equal(2, lookup["ИВТ"].Count());
        Assert.Single(lookup["Физика"]);
    }

    [Fact]
    public void HighestAverageFaculty_SampleData_ReturnsBestDept()
    {
        var top = _svc.GetFacultyWithHighestAverageGrade();
        Assert.Equal("Физика", top);
    }
}
