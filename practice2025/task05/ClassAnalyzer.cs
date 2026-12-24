using System.Reflection;

public class ClassAnalyzer
{
    private readonly Type _target;
    public ClassAnalyzer(Type target) => _target = target;
    public IEnumerable<string> GetPublicMethods() =>
    _target.GetMethods().Select(m => m.Name);

    public IEnumerable<string> GetProperties() =>
        _target.GetProperties().Select(p => p.Name);

    public bool HasAttribute<T>() where T : Attribute =>
        _target.IsDefined(typeof(T), false);
    public IEnumerable<string> GetAllFields() =>
    _target.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
           .Where(f => !f.IsSpecialName)
           .Select(f => f.Name);

    public IEnumerable<string> GetMethodParams(string methodname)
    {
        var info = _target.GetMethod(methodname);
        if (info == null) return Enumerable.Empty<string>();
        return info.GetParameters().Select(p => p.Name ?? string.Empty).Append(info.ReturnType.Name);
    }
}
