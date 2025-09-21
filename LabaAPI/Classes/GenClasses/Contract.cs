using LabaAPI.Classes.GenClasses;

namespace LabaAPI.Classes;

public class Contract
{
    /// <summary>
    /// Номер сделки
    /// </summary>
    /// <example>З-12121-4588</example>
    [Template("{{lead.number}}")]
    public string Number { get; set; } = string.Empty;

    /// <summary>
    /// Дата договора
    /// </summary>
    /// <example>25.06.2024 г.</example>
    [Template("{{lead.date}}")]
    public string? DateContract { get; set; }

    /// <summary>
    /// Дата договора
    /// </summary>
    /// <example>25.06.2024</example>
    [Template("{{lead.date(2)}}")]
    public string? DateContract2 { get; set; }

    /// <summary>
    /// Рассрочка
    /// </summary>
    /// <example>31.12.2024 6500,10.05.2025 10000,25.11.2025 40000</example>
    [Template("{{lead.payment_plan}}")]
    public string? Installment { get; set; }

    /// <summary>
    /// Оплатить до
    /// </summary>
    /// <example>22.06.2024</example>
    [Template("{{lead.pay_before}}")]
    public string? PaymentBefore { get; set; }

    /// <summary>
    /// Скидка
    /// </summary>
    /// <example>2000</example>
    [Template("{{lead.discount}}")]
    public string? Discount { get; set; }

    /// <summary>
    /// Сумма к оплате
    /// </summary>
    /// <example>40000</example>
    [Template("{{lead.price}}")]
    public string? PriceToPayment { get; set; }

    public Parent Parent { get; set; }

    public Child Child { get; set; }

    public ProgramTour ProgramTour { get; set; }
}