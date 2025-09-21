namespace LabaAPI.Classes;

public enum Declination { Nominative/*Кто? Что?*/, Genitive/*Кого? Чего?*/, Dative/*Кому? Чему?*/, Accusative/*Кого? Что?*/, Instrumental/*Кем? Чем?*/, Prepositional/*О ком? О чём?*/ };

public static class RuDateAndMoneyConverter
{
    private static Dictionary<Declination, string[]> monthNames = new()
    {
        { Declination.Nominative, new[] { "", "январь", "февраль", "март", "апрель", "май", "июнь", "июль", "август", "сентябрь", "октябрь", "ноябрь", "декабрь" } },
        { Declination.Genitive, new[] { "", "января", "февраля", "марта", "апреля", "мая", "июня", "июля", "августа", "сентября", "октября", "ноября", "декабря" } }
    };

    private const string Zero = "ноль";
    private const string FirstMale = "один";
    private const string FirstFemale = "одна";
    private const string FirstFemaleAccusative = "одну";
    private const string FirstMaleGenetive = "одно";
    private const string SecondMale = "два";
    private const string SecondFemale = "две";
    private const string SecondMaleGenetive = "двух";
    private const string SecondFemaleGenetive = "двух";

    private static string[] From3till19 = {
        "", "три", "четыре", "пять", "шесть",
        "семь", "восемь", "девять", "десять", "одиннадцать",
        "двенадцать", "тринадцать", "четырнадцать", "пятнадцать",
        "шестнадцать", "семнадцать", "восемнадцать", "девятнадцать"
    };

    private static string[] From3till19Genetive = {
        "", "трех", "четырех", "пяти", "шести",
        "семи", "восеми", "девяти", "десяти", "одиннадцати",
        "двенадцати", "тринадцати", "четырнадцати", "пятнадцати",
        "шестнадцати", "семнадцати", "восемнадцати", "девятнадцати"
    };

    private static string[] Tens = {
        "", "двадцать", "тридцать", "сорок", "пятьдесят",
        "шестьдесят", "семьдесят", "восемьдесят", "девяносто"
    };

    private static string[] TensGenetive = {
        "", "двадцати", "тридцати", "сорока", "пятидесяти",
        "шестидесяти", "семидесяти", "восьмидесяти", "девяноста"
    };

    private static string[] Hundreds = {
        "", "сто", "двести", "триста", "четыреста",
        "пятьсот", "шестьсот", "семьсот", "восемьсот", "девятьсот"
    };

    private static string[] HundredsGenetive = {
        "", "ста", "двухсот", "трехсот", "четырехсот",
        "пятисот", "шестисот", "семисот", "восемисот", "девятисот"
    };

    private static string[] Thousands = {
        "", "тысяча", "тысячи", "тысяч"
    };

    private static string[] ThousandsAccusative = {
        "", "тысячу", "тысячи", "тысяч"
    };

    private static string[] Millions = {
        "", "миллион", "миллиона", "миллионов"
    };

    private static string[] Billions = {
        "", "миллиард", "миллиарда", "миллиардов"
    };

    private static string[] Trillions = {
        "", "трилион", "трилиона", "триллионов"
    };

    private static string[] Rubles = {
        "", "рубль", "рубля", "рублей"
    };

    private static string[] Copecks = {
        "", "копейка", "копейки", "копеек"
    };

    /// <summary>
    /// «07» января 2004 [+ _year(:года)]
    /// </summary>
    /// <param name="date"></param>
    /// <param name="year"></param>
    /// <returns></returns>
    public static string DateToTextLong(DateTime date, string year) => $"«{date.Day:D2}» {MonthName(date.Month, Declination.Genitive)} {date.Year.ToString()}" + (year.Length != 0 ? " " : "") + year;

    /// <summary>
    /// «07» января 2004
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static string DateToTextLong(DateTime date) => $"«{date.Day:D2}» {MonthName(date.Month, Declination.Genitive)} {date.Year}";

    /// <summary>
    /// II квартал 2004
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static string DateToTextQuarter(DateTime date) => NumeralsRoman(DateQuarter(date)) + " квартал " + date.Year;

    /// <summary>
    /// 07.01.2004
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static string DateToTextSimple(DateTime date) => $"{date:dd.MM.yyyy}";

    public static int DateQuarter(DateTime date) => (date.Month - 1) / 3 + 1;

    private static bool IsPluralGenitive(int digits) => digits is >= 5 or 0;

    private static bool IsSingularGenitive(int digits) => digits is >= 2 and <= 4;

    private static int LastDigit(long amount)
    {
        if (amount >= 100)
            amount %= 100;

        if (amount >= 20)
            amount %= 10;

        return (int)amount;
    }

    /// <summary>
    /// Десять тысяч рублей 67 копеек
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="firstCapital"></param>
    /// <returns></returns>
    public static string CurrencyToTxt(double amount, bool firstCapital)
    {
        //Десять тысяч рублей 67 копеек
        var rublesAmount = (long)Math.Floor(amount);
        var copecksAmount = ((long)Math.Round(amount * 100)) % 100;
        var lastRublesDigit = LastDigit(rublesAmount);
        var lastCopecksDigit = LastDigit(copecksAmount);

        var result = NumeralsToTxt(rublesAmount, Declination.Nominative, true, firstCapital) + " ";

        if (IsPluralGenitive(lastRublesDigit))
            result += Rubles[3];
        else if (IsSingularGenitive(lastRublesDigit))
            result += Rubles[2];
        else
            result += Rubles[1];

        result += $" {copecksAmount:00} ";

        if (IsPluralGenitive(lastCopecksDigit))
            result += Copecks[3];
        else if (IsSingularGenitive(lastCopecksDigit))
            result += Copecks[2];
        else
            result += Copecks[1];

        result += " ";
        return result.Trim();
    }

    /// <summary>
    /// 10 000 (Десять тысяч) рублей 67 копеек
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="firstCapital"></param>
    /// <returns></returns>
    public static string CurrencyToTxtFull(double amount, bool firstCapital)
    {
        //10 000 (Десять тысяч) рублей 67 копеек
        var rublesAmount = (long)Math.Floor(amount);
        var copecksAmount = (long)Math.Round(amount * 100) % 100;
        var lastRublesDigit = LastDigit(rublesAmount);
        var lastCopecksDigit = LastDigit(copecksAmount);

        var result = $"{rublesAmount:N0} ({NumeralsToTxt(rublesAmount, Declination.Nominative, true, firstCapital)}) ";

        if (IsPluralGenitive(lastRublesDigit))
            result += Rubles[3];
        else if (IsSingularGenitive(lastRublesDigit))
            result += Rubles[2];
        else
            result += Rubles[1];

        result += $" {copecksAmount:00} ";

        if (IsPluralGenitive(lastCopecksDigit))
            result += Copecks[3];
        else if (IsSingularGenitive(lastCopecksDigit))
            result += Copecks[2];
        else
            result += Copecks[1];

        result += " ";
        return result.Trim();
    }

    /// <summary>
    /// 10 000 рублей 67 копеек
    /// </summary>
    /// <param name="amount"></param>
    /// <param name="firstCapital"></param>
    /// <returns></returns>
    public static string CurrencyToTxtShort(double amount, bool firstCapital)
    {
        //10 000 рублей 67 копеек
        var rublesAmount = (long)Math.Floor(amount);
        var copecksAmount = (long)Math.Round(amount * 100) % 100;
        var lastRublesDigit = LastDigit(rublesAmount);
        var lastCopecksDigit = LastDigit(copecksAmount);

        var result = $"{rublesAmount:N0} ";

        if (IsPluralGenitive(lastRublesDigit))
            result += Rubles[3];
        else if (IsSingularGenitive(lastRublesDigit))
            result += Rubles[2];
        else
            result += Rubles[1];

        result += $" {copecksAmount:00} ";

        if (IsPluralGenitive(lastCopecksDigit))
            result += Copecks[3] + " ";
        else if (IsSingularGenitive(lastCopecksDigit))
            result += Copecks[2] + " ";
        else
            result += Copecks[1] + " ";

        result += " ";
        return result.Trim();
    }

    private static string MakeText(int digits, string[] hundreds, string[] tens, string[] from3Till19, string second, string first, string[] power)
    {
        var result = "";
        var startDigits = digits;

        if (digits >= 100)
        {
            result += hundreds[digits / 100] + " ";
            digits %= 100;
        }

        if (digits >= 20)
        {
            result += tens[digits / 10 - 1] + " ";
            digits %= 10;
        }

        result += digits switch
        {
            >= 3 => from3Till19[digits - 2] + " ",
            2 => second + " ",
            1 => first + " ",
            _ => ""
        };

        if (startDigits != 0 && power.Length > 0)
        {
            digits = LastDigit(startDigits);

            if (IsPluralGenitive(digits))
                result += power[3];
            else if (IsSingularGenitive(digits))
                result += power[2];
            else
                result += power[1];

            result += " ";
        }

        return result;
    }

    /// <summary>
    /// Реализовано для падежей: именительный (Nominative), родительный (Genitive),  винительный (Accusative)
    /// </summary>
    /// <param name="sourceNumber"></param>
    /// <param name="declination"></param>
    /// <param name="isMale"></param>
    /// <param name="firstCapital"></param>
    /// <returns></returns>
    public static string NumeralsToTxt(long sourceNumber, Declination declination, bool isMale, bool firstCapital)
    {
        var result = "";
        var power = 0;
        var number = sourceNumber;

        if (number >= (long)Math.Pow(10, 15) || number < 0) return "";

        while (number > 0)
        {
            var remainder = (int)(number % 1000);
            number /= 1000;

            switch (power)
            {
                case 12:
                    result = MakeText(remainder, Hundreds, Tens, From3till19, SecondMale, FirstMale, Trillions) + result;
                    break;
                case 9:
                    result = MakeText(remainder, Hundreds, Tens, From3till19, SecondMale, FirstMale, Billions) + result;
                    break;
                case 6:
                    result = MakeText(remainder, Hundreds, Tens, From3till19, SecondMale, FirstMale, Millions) + result;
                    break;
                case 3:
                    result = declination switch
                    {
                        Declination.Accusative => MakeText(remainder, Hundreds, Tens, From3till19, SecondFemale,
                            FirstFemaleAccusative, ThousandsAccusative) + result,
                        _ => MakeText(remainder, Hundreds, Tens, From3till19, SecondFemale, FirstFemale, Thousands) +
                             result
                    };
                    break;
                default:
                    string[] powerArray = { };
                    result = declination switch
                    {
                        Declination.Genitive => MakeText(remainder, HundredsGenetive, TensGenetive, From3till19Genetive,
                            isMale ? SecondMaleGenetive : SecondFemaleGenetive,
                            isMale ? FirstMaleGenetive : FirstFemale, powerArray),
                        Declination.Accusative => MakeText(remainder, Hundreds, Tens, From3till19,
                            isMale ? SecondMale : SecondFemale, isMale ? FirstMale : FirstFemaleAccusative,
                            powerArray),
                        _ => MakeText(remainder, Hundreds, Tens, From3till19, isMale ? SecondMale : SecondFemale,
                            isMale ? FirstMale : FirstFemale, powerArray)
                    } + result;
                    break;
            }

            power += 3;
        }

        if (sourceNumber == 0)
        {
            result = Zero + " ";
        }

        if (result != "" && firstCapital)
            result = result.Substring(0, 1).ToUpper() + result.Substring(1);

        return result.Trim();
    }

    public static string NumeralsDoubleToTxt(double sourceNumber, int degree, Declination declination, bool firstCapital)
    {
        var decNum = (long)Math.Round(sourceNumber * Math.Pow(10, degree)) % (long)Math.Pow(10, degree);
        var whole = NumeralsToTxt((long) sourceNumber, declination, true, firstCapital);
        var hundredths = NumeralsToTxt(decNum, declination, true, false);

        return $"{whole} целых {hundredths} сотых".Trim();
    }

    /// <summary>
    /// Название м-ца
    /// </summary>
    /// <param name="month">с единицы</param>
    /// <param name="declination"></param>
    /// <returns></returns>
    public static string MonthName(int month, Declination declination)
    {
        if (month is > 0 and <= 12 && monthNames.ContainsKey(declination))
            return monthNames[declination][month];

        return "";
    }

    public static string NumeralsRoman(int number) => number switch
    {
        1 => "I",
        2 => "II",
        3 => "III",
        4 => "IV",
    };
}