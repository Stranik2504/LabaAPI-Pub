namespace LabaAPI.Classes.GenClasses;

[SpecialClass]
public class Base
{
    /// <summary>
    /// Тип проживания (базы отдыха)
    /// </summary>
    /// <example>место в 2-4-х местном номере со всеми удобствами</example>>
    [Template("{{lead.base_accommodations}}")]
    public string? Habitation { get; set; }

    /// <summary>
    /// Питание (базы отдыха)
    /// </summary>
    /// <example>3-х разовое (завтрак и ужин порционное питание; обед - перекус (сухпаек))</example>>
    [Template("{{lead.base_food_conditions}}")]
    public string FoodConditions { get; set; }


}