using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace task13;

public class CustomDateTimeConverter : JsonConverter<DateTime>
{
    private const string DateFormat = "yyyy-MM-dd";

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var raw = reader.GetString();
        if (string.IsNullOrWhiteSpace(raw) ||
            !DateTime.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            throw new JsonException($"Неверный формат даты. Ожидается '{DateFormat}'.");
        }

        return parsed;
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(DateFormat, CultureInfo.InvariantCulture));
    }
}

public class Subject
{
    public string Name { get; set; } = string.Empty;
    public int Grade { get; set; }
}

public class Student
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    [JsonConverter(typeof(CustomDateTimeConverter))]
    public DateTime BirthDate { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<Subject>? Grades { get; set; }
}

public static class StudentJsonService
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string Serialize(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);
        return JsonSerializer.Serialize(student, Options);
    }

    public static Student Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            throw new ArgumentException("JSON-строка не может быть пустой.", nameof(json));

        var student = JsonSerializer.Deserialize<Student>(json, Options)
            ?? throw new JsonException("Не удалось десериализовать объект Student.");

        Validate(student);
        return student;
    }

    public static void SaveToFile(string filePath, Student student)
    {
        var json = Serialize(student);
        File.WriteAllText(filePath, json);
    }

    public static Student LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Файл JSON не найден.", filePath);

        var json = File.ReadAllText(filePath);
        return Deserialize(json);
    }

    public static void Validate(Student student)
    {
        if (string.IsNullOrWhiteSpace(student.FirstName))
            throw new ArgumentException("Имя студента не может быть пустым.");

        if (string.IsNullOrWhiteSpace(student.LastName))
            throw new ArgumentException("Фамилия студента не может быть пустой.");

        if (student.BirthDate == default || student.BirthDate > DateTime.Today)
            throw new ArgumentException("Указана некорректная дата рождения.");

        if (student.Grades != null && student.Grades.Any(s => string.IsNullOrWhiteSpace(s.Name) || s.Grade < 1 || s.Grade > 5))
            throw new ArgumentException("Обнаружена некорректная запись об оценке по предмету.");
    }
}
