using System;

namespace PluginContracts;

public interface ICommand
{
    void Execute();
}

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class PluginLoadAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public class DependsOnAttribute : Attribute
{
    public Type DependencyType { get; }
    public DependsOnAttribute(Type dependencyType) => DependencyType = dependencyType;
}
