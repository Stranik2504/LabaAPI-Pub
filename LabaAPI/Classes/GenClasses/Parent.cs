namespace LabaAPI.Classes.GenClasses;

[SpecialClass]
public class Parent
{
    /// <summary>
    /// Имя родителя (заказчика)
    /// </summary>
    /// <example>Иванов Иван Иванович</example>
    [Template("{{client.name}}")]
    public string? Name { get; set; }

    /// <summary>
    /// Номер документа
    /// </summary>
    /// <example>1234 567890</example>
    [Template("{{client.document_number}}")]
    public string? DocumentNumber { get; set; }

    /// <summary>
    /// Кем выдан (документ)
    /// </summary>
    /// <example>ГУ МВД по г. Москве...</example>
    [Template("{{client.document_issued}}")]
    public string? WhoIssued { get; set; }

    /// <summary>
    /// Дата выдачи (документа)
    /// </summary>
    /// <example>16.05.2077</example>
    [Template("{{client.document_date}}")]
    public string? DateIssued { get; set; }

    /// <summary>
    /// Код подразделения (документа)
    /// </summary>
    /// <example>123-456</example>
    [Template("{{client.document_department_code}}")]
    public string UnitCode { get; set; }

    /// <summary>
    /// Адрес регистрации
    /// </summary>
    /// <example>г. Москва, ул. Ленина, д. 1, кв. 1</example>
    [Template("{{client.document_place_registration}}")]
    public string? RegistrationAddress { get; set; }

    /// <summary>
    /// Номер телефона
    /// </summary>
    /// <example>89996669966</example>
    [Template("{{client.phone}}")]
    public string? Phone { get; set; }

    /// <summary>
    /// Email
    /// </summary>
    /// <example>your-email@some.site</example>
    [Template("{{client.email}}")]
    public string? Email { get; set; }
}