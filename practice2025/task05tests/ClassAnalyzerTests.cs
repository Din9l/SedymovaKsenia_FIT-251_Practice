public class SampleTarget
{
    public int OpenVal;
    private string _secretVal = string.Empty;
    public int TitleProp { get; set; }
    public string Compute(int count, bool flag) => string.Empty;
}

[Serializable]
public class TaggedTarget { }
public class ClassAnalyzerTests
{
    [Fact]
    public void PublicMethods_ContainsDeclaredMethod()
    {
        var sut = new ClassAnalyzer(typeof(SampleTarget));
        Assert.Contains("Compute", sut.GetPublicMethods());
    }

    [Fact]
    public void AllFields_ContainsPrivateAndPublic()
    {
        var sut = new ClassAnalyzer(typeof(SampleTarget));
        var names = sut.GetAllFields();
        Assert.Contains("_secretVal", names);
        Assert.Contains("OpenVal", names);
    }
    [Fact]
    public void Properties_ContainsPropertyName()
    {
        var sut = new ClassAnalyzer(typeof(SampleTarget));
        Assert.Contains("TitleProp", sut.GetProperties());
    }

    [Fact]
    public void HasAttribute_DetectsSerializable()
    {
        var withAttr = new ClassAnalyzer(typeof(TaggedTarget));
        var noAttr = new ClassAnalyzer(typeof(SampleTarget));
        Assert.True(withAttr.HasAttribute<SerializableAttribute>());
        Assert.False(noAttr.HasAttribute<SerializableAttribute>());
    }

    [Fact]
    public void MethodParams_ReturnsParamNamesAndReturnType()
    {
        var sut = new ClassAnalyzer(typeof(SampleTarget));
        var items = sut.GetMethodParams("Compute");
        Assert.Equal(new[] { "count", "flag", "String" }, items);
    }
}
