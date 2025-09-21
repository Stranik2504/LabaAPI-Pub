namespace LabaAPI.Classes.GenClasses;

[SpecialClass]
public class ProgramTour
{
    /// <summary>
    /// Название программы
    /// </summary>
    /// <example>Сталкер 2025</example>
    [Template("{{lead.travel_name}}")]
    public string? Name { get; set; }

    /// <summary>
    /// Название базы отдыха
    /// </summary>
    /// <example>Зеленый городок</example>>
    /// <example>Колкуново</example>>
    [Template("{{lead.travel_base}}")]
    public string BaseName { get; set; }

    /// <summary>
    /// Адрес базы отдыха
    /// </summary>
    /// <example>г. Казань, ул. Ленина, д. 1</example>
    [Template("{{lead.travel_base_adress}}")]
    public string BaseAddress { get; set; }

    /// <summary>
    /// Услуги
    /// </summary>
    /// <example>Сопровождение, Аниматорская программа, Мастер-классы</example>
    [Template("{{lead.travel_services}}")]
    public string Services { get; set; }

    /// <summary>
    /// Категория номера
    /// </summary>
    /// <example>STD</example>
    [Template("{{lead.travel_room_category}}")]
    public string RoomCategory { get; set; }

    /// <summary>
    /// Тип размещения в номере
    /// </summary>
    /// <example>3-5-ти местный</example>
    [Template("{{lead.travel_room_type_life}}")]
    public string TypePlacementInRoom { get; set; }

    /// <summary>
    /// Тип питания
    /// </summary>
    /// <example>FB (полный пансион). Завтрак, Обед, Ужин</example>
    [Template("{{lead.travel_type_eat}}")]
    public string TypeFood { get; set; }

    /// <summary>
    /// Наименование отеля и категория
    /// </summary>
    /// <example>Номер в отеле «Царский Лес»</example>>
    [Template("{{lead.travel_type_hotel}}")]
    public string TypeHotel { get; set; }

    /// <summary>
    /// Трансфер первый день
    /// </summary>
    /// <example>29.10.2025 г. Москва, улица Фотиевой, 18  – Парк-отель "Царский Лес", Московская область, Одинцовский район, село Покровское</example>
    [Template("{{lead.travel_transfer_begin}}")]
    public string TransferBegin { get; set; }

    /// <summary>
    /// Трансфер финальный день
    /// </summary>
    /// <example>30.10.2025 Парк-отель "Царский Лес", Московская область, Одинцовский район, село Покровское - г. Москва, улица Фотиевой, 18</example>
    [Template("{{lead.travel_transfer_return}}")]
    public string TransferReturn { get; set; }

    /// <summary>
    /// Дата начала программы
    /// </summary>
    /// <example>12.3.2025</example>
    [Template("{{lead.travel_start_date}}")]
    public string? StartDate { get; set; }

    /// <summary>
    /// Дата окончания программы
    /// </summary>
    /// <example>13.4.2025</example>
    [Template("{{lead.travel_finish_date}}")]
    public string? FinishDate { get; set; }

    public Base Base { get; set; }

    /// <summary>
    /// Время отправления
    /// </summary>
    /// <example>Определяется ТУРОПЕРАТОРОМ не позднее, чем за сутки до заезда и доводится до Заказчика по телефону или электронной почте</example>
    [Template("{{lead.travel_start_time_and_place}}")]
    public string DepartureTime { get; set; }

    /// <summary>
    /// Время прибытия
    /// </summary>
    /// <returns>Определяется ТУРОПЕРАТОРОМ не позднее, чем за сутки до заезда и доводится до Заказчика по телефону или электронной почте</returns>
    [Template("{{lead.travel_return_time_adn_place}}")]
    public string ArrivalTime { get; set; }

    /// <summary>
    /// Ответственный
    /// </summary>
    /// <example>Определяется ТУРОПЕРАТОРОМ не позднее, чем за сутки до заезда и доводится до Заказчика по телефону или электронной почте</example>>
    [Template("{{lead.leader_of_travel}}")]
    public string Responsible { get; set; }

    /// <summary>
    /// Телефон
    /// </summary>
    /// <example>Определяется ТУРОПЕРАТОРОМ не позднее, чем за сутки до заезда и доводится до Заказчика по телефону или электронной почте</example>>
    [Template("{{lead.leader_phone}}")]
    public string Phone { get; set; }

    /// <summary>
    /// Артикул (выезда)
    /// </summary>
    /// <example>012345</example>>
    [Template("{{lead.item_code}}")]
    public string ItemCode { get; set; }

    /// <summary>
    /// Сервис Перелет/ЖД первый день
    /// </summary>
    /// <example>-</example>>
    [Template("{{lead.service_travel_first}}")]
    public string ServiceTravelFirst { get; set; }

    /// <summary>
    /// Сервис Перелет/ЖД финальный день
    /// </summary>
    /// <example>-</example>>
    [Template("{{lead.service_travel_last}}")]
    public string ServiceTravelReturn { get; set; }

    /// <summary>
    /// Инфо транспорт первый день
    /// </summary>
    /// <example>-</example>>
    [Template("{{lead.info_travel_first}}")]
    public string InfoTransportFirst { get; set; }

    /// <summary>
    /// Инфо транспорт финальный день
    /// </summary>
    /// <example>-</example>>
    [Template("{{lead.info_travel_last}}")]
    public string InfoTransportReturn { get; set; }
}