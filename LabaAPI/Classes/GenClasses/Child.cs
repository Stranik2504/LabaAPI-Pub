namespace LabaAPI.Classes.GenClasses;

[SpecialClass]
public class Child
{
    /// <summary>
    /// Имя ребенка (туриста)
    /// </summary>
    /// <example>Иванов Иван Иванович</example>
    [Template("{{client(2).name}}")]
    public string Name { get; set; }

    /// <summary>
    /// Дата рождения
    /// </summary>
    /// <example>23.4.1111</example>
    [Template("{{client(2).birthday}}")]
    public string? DateOfBirth { get; set; }

    /// <summary>
    /// Пол (ребенка)
    /// </summary>
    /// <example>муж.</example>
    [Template("{{client(2).sex}}")]
    public string? Sex { get; set; }

    /// <summary>
    /// Номер документа
    /// </summary>
    /// <example>1234 567890</example>
    /// <example>I-ИЗ № 877756</example>
    [Template("{{client(2).document_number}}")]
    public string? DocumentNumber { get; set; }

    /// <summary>
    /// Название документа
    /// </summary>
    /// <example>Паспорт</example>
    /// <example>Свидетельство о рождении</example>
    [Template("{{client(2).document}}")]
    public string TypeDocument { get; set; }

    /// <summary>
    /// Кем выдан (документ)
    /// </summary>
    /// <example>ГУ МВД по г. Казань</example>
    [Template("{{client(2).document_issued}}")]
    public string? WhoIssued { get; set; }

    /// <summary>
    /// Дата выдачи (документа)
    /// </summary>
    /// <example>11.12.2013</example>
    [Template("{{client(2).document_date}}")]
    public string? DateIssued { get; set; }

    /// <summary>
    /// Код подразделения (документа)
    /// </summary>
    /// <example>123-456</example>
    [Template("{{client(2).document_department_code}}")]
    public string UnitCode { get; set; }

    /// <summary>
    /// Место рождения (ребенка)
    /// </summary>
    /// <example>г. Казань, ул. Колотушкина, д. 44, ст. 5</example>
    [Template("{{client(2).document_birthday_place}}")]
    public string? PlaceOfBirth { get; set; }

    /// <summary>
    /// Адрес проживания
    /// </summary>
    /// <example>г. Казань, ул. Колотушкина, д. 55, кв. 56</example>
    [Template("{{client(2).document_residence_address}}")]
    public string Address { get; set; }
}