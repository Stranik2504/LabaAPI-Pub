namespace LabaAPI.Classes;

[AttributeUsage(AttributeTargets.Property)]
public class TemplateAttribute(string template) : Attribute
{
    public string Template { get; set; } = template;
}