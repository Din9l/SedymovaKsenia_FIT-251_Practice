using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using task13;
using Xunit;

namespace task13tests;

public class StudentSerializationTests
{
    [Fact]
    public void Serialize_FormatsDateAndIgnoresNullGrades()
    {
        var student = new Student
        {
            FirstName = "Иван",
            LastName = "Иванов",
            BirthDate = new DateTime(2005, 5, 14),
            Grades = null
        };

        var json = StudentJsonService.Serialize(student);

        Assert.Contains("\"BirthDate\": \"2005-05-14\"", json);
        Assert.DoesNotContain("Grades", json);
    }

    [Fact]
    public void Deserialize_ValidJson_RestoresStudentObject()
    {
        var json = """
        {
          "FirstName": "Анна",
          "LastName": "Смирнова",
          "BirthDate": "2006-09-01",
          "Grades": [
            { "Name": "Математика", "Grade": 5 },
            { "Name": "Программирование", "Grade": 5 }
          ]
        }
        """;

        var student = StudentJsonService.Deserialize(json);

        Assert.Equal("Анна", student.FirstName);
        Assert.Equal("Смирнова", student.LastName);
        Assert.Equal(new DateTime(2006, 9, 1), student.BirthDate);
        Assert.NotNull(student.Grades);
        Assert.Equal(2, student.Grades!.Count);
    }

    [Fact]
    public void Deserialize_InvalidData_ThrowsException()
    {
        var badJson = """
        {
          "FirstName": "",
          "LastName": "Петров",
          "BirthDate": "2005-01-10"
        }
        """;

        Assert.Throws<ArgumentException>(() => StudentJsonService.Deserialize(badJson));
    }

    [Fact]
    public void Deserialize_InvalidDateFormat_ThrowsJsonException()
    {
        var badDateJson = """
        {
          "FirstName": "Пётр",
          "LastName": "Петров",
          "BirthDate": "10.01.2005"
        }
        """;

        Assert.Throws<JsonException>(() => StudentJsonService.Deserialize(badDateJson));
    }

    [Fact]
    public void SaveAndLoadFile_RoundTrip_PreservesData()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"student_{Guid.NewGuid()}.json");
        var original = new Student
        {
            FirstName = "Мария",
            LastName = "Козлова",
            BirthDate = new DateTime(2005, 11, 20),
            Grades = new List<Subject>
            {
                new() { Name = "Физика", Grade = 4 }
            }
        };

        try
        {
            StudentJsonService.SaveToFile(tempFile, original);
            var loaded = StudentJsonService.LoadFromFile(tempFile);

            Assert.Equal(original.FirstName, loaded.FirstName);
            Assert.Equal(original.LastName, loaded.LastName);
            Assert.Equal(original.BirthDate, loaded.BirthDate);
            Assert.Single(loaded.Grades!);
            Assert.Equal("Физика", loaded.Grades![0].Name);
        }
        finally
        {
            if (File.Exists(tempFile))
                File.Delete(tempFile);
        }
    }
}
