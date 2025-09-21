using System.Diagnostics;
using System.Reflection;
using DocumentFormat.OpenXml.Packaging;
using Newtonsoft.Json;
using Swashbuckle.AspNetCore.SwaggerGen;
using WordToPDF;

namespace LabaAPI.Classes;

public class Generator
{
    public const string TemplateDict = "Templates";
    public const string OutputDict = "docs";
    public const string DocTypeCertificate = "Свидетельство о рождении";
    public const string DocTypePassport = "Паспорт";
    public static readonly Dictionary<string, string> TypesDocuments = new()
    {
        { DocTypeCertificate, "template_svid.docx" },
        { DocTypePassport, "template.docx" }
    };

    private Contract _contract;

    public Generator(Contract contract)
    {
        _contract = contract;
    }

    public async Task<(Result Result, string Text)> Generate()
    {
        var outputFile = _contract.Number.Replace('/', '-').Replace(' ', '_') + "-" + _contract.Child.Name.Replace('/', '-').Replace(' ', '_');
        var outputPath = Path.Combine(OutputDict, outputFile + ".pdf");

        if (File.Exists(outputFile))
            File.Delete(outputFile);

        if (File.Exists(outputFile.Replace(".pdf", ".docx")))
            File.Delete(outputFile.Replace(".pdf", ".docx"));

        var res = await SaveContract(outputPath);

        if (res.Result != Result.Success)
            return res;

        return (Result.Success, outputPath);
    }

    private async Task<(Result Result, string Text)> SaveContract(string output)
    {
        var outputDoc = output.Replace(Path.GetExtension(output), ".docx");

        // Заполнение полей для документа и сохранение
        var docType = _contract.Child.TypeDocument;

        if (!TypesDocuments.ContainsKey(docType == default ? "" : docType))
            return (Result.Error, "Отсутствует ТИП документа! Установите в таблице ДОКУМЕНТЫ туристу Паспорт или Свидетельство о рождении");

        var template = Path.Combine(TemplateDict, TypesDocuments[docType]);

        if (!File.Exists(template))
            return (Result.Error, "Шаблон для генерации договора не найден");

        // Сохранение параметров в файл
        await SaveDocument(template, outputDoc);

        // Конвертация файла docs в pdf
        ConvertToPdf(outputDoc);

        return (Result.Success, "");
    }

    private static void ConvertToPdf(string path)
    {
        if (Path.GetExtension(path).Remove(0, 1) is not "doc" and not "docx")
            return;

        // Получение пути до нового файла
        var pathSave = path.Replace(Path.GetExtension(path), ".pdf");

        // Удаление файла, если уже существует
        if (File.Exists(pathSave))
            File.Delete(pathSave);

        // Конвертация файла из docs в pdf
        if (OperatingSystem.IsLinux())
        {
            var startInfo = new ProcessStartInfo()
            {
                FileName = "soffice",
                Arguments = $"--headless --convert-to pdf --outdir {Path.GetDirectoryName(path)} " + path,
            };

            var proc = new Process() { StartInfo = startInfo, };
            proc.Start();
            proc.WaitForExit();
        }
        else if (OperatingSystem.IsWindows())
        {
            var doc = new Word2Pdf()
            {
                InputLocation = Path.GetFullPath(path),
                OutputLocation = Path.GetFullPath(pathSave)
            };

            doc.Word2PdfCOnversion();
        }
    }

    private async Task SaveDocument(string template, string output)
    {
        // Удаление файла, если уже существует
        if (File.Exists(output))
            File.Delete(output);

        // Открытье документа
        var document = new Spire.Doc.Document(template);

        // Изменение название файла(!= имени файла)
        var title = document.BuiltinDocumentProperties.Title;
        title = title.Replace("_", "");
        title += _contract.Number;
        document.BuiltinDocumentProperties.Title = title;

        var getter = Convert(_contract);
        var result = UpdateParams(getter);

        if (result.Result != Result.Success)
            throw new Exception(result.Text);

        getter = result.Getter;

        // Замена шаблонов на параметры
        foreach (var item in getter.Keys.ToList())
            document.Replace(item, getter[item], true, true);

        // Закрытие файла
        document.SaveToFile(output);
        document.Dispose();

        // Отчистка шапки файла
        await StrippingCaps(output);
    }

    private static Dictionary<string, string> Convert(object contract)
    {
        var result = new Dictionary<string, string>();

        foreach (var property in contract.GetType().GetProperties())
        {
            if (property.PropertyType.IsClass && property.PropertyType.GetCustomAttribute<SpecialClassAttribute>() != null)
            {
                var val = property.GetValue(contract);

                if (val == null)
                    continue;

                result.AddRange(Convert(val));
                continue;
            }

            var value = property.GetValue(contract)?.ToString() ?? "";
            var name = property.Name;

            if (property.HasAttribute<TemplateAttribute>())
            {
                var attr = property.GetCustomAttribute<TemplateAttribute>();
                name = attr.Template;
            }

            result.Add(name, value);
        }

        return result;
    }

    private static async Task StrippingCaps(string path)
    {
        // Открытие word документа и получение данных оттуда
        using var wordDoc = WordprocessingDocument.Open(path, true);
        using var sr = new StreamReader(wordDoc.MainDocumentPart?.GetStream());

        var text = await sr.ReadToEndAsync();
        sr.Close();

        text = text.Replace("Evaluation Warning: The document was created with Spire.Doc for .NET.", "");

        // Сохранение в файл
        await using var sw = new StreamWriter(wordDoc.MainDocumentPart.GetStream(FileMode.Create));
        await sw.WriteAsync(text);

        // Закрытие файла
        sw.Close();
    }

    private static (Result Result, string Text, Dictionary<string, string> Getter) UpdateParams(Dictionary<string, string> getter)
    {
        // Обновление стоимости
        if (!getter.ContainsKey("{{lead.price}}"))
            return (Result.Error, "Стоимость тура не найдена. Пожалуйста, заполните поле", getter);

        getter.TryAdd("{{lead.price_text}}", "");

        getter["{{lead.price_text}}"] = UpperFirst(RuDateAndMoneyConverter.CurrencyToTxt(double.Parse(getter.GetString("{{lead.price}}")), false));

        if (string.IsNullOrWhiteSpace(getter["{{lead.price_text}}"]))
            return (Result.Error, "Ошибка при конвертации стоимости в понятную строку", getter);

        // Обновление платёжного плана
        var payment_plan = getter.GetString("{{lead.payment_plan}}");

        while (payment_plan.Contains("  "))
            payment_plan = payment_plan.Replace("  ", " ");

        getter["{{lead.payment_plan_first}}"] = payment_plan;

        if (!string.IsNullOrWhiteSpace(payment_plan))
        {
            var payment_plan_array = payment_plan.Split(',');

            if (!CheckPaymentPlan(payment_plan_array))
                return (Result.Error, "Поле рассрочки сформировано неверно, надо указывать \"ДАТА ЦЕНА\"(Пример задания: \"25.10.2023 10475\")", getter);

            var payment_plan_dictionary = payment_plan_array.Select(t => t.Split()).ToDictionary(vals => vals[0], vals => int.Parse(vals[1]));

            var text = "";

            for (var i = 0; i < payment_plan_dictionary.Keys.Count; i++)
            {
                var key = payment_plan_dictionary.Keys.ToList()[i];
                var val = payment_plan_dictionary[key];

                text += $"- до {key} заказчик оплачивает денежные средства в размере {val.ToString()} руб.";
            }

            getter["{{lead.payment_plan}}"] = text;
        }
        else
            getter["{{lead.payment_plan}}"] = $"- до {getter.GetString("{{lead.pay_before}}")} заказчик оплачивает денежные средства в размере {getter.GetString("{{lead.price}}")} руб.";

        return (Result.Success, string.Empty, getter);
    }

    private static string UpperFirst(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "";

        if (text.Length < 2)
            return text;

        return char.ToUpper(text[0]) + text[1..];
    }

    // Проверка на правильность плана рассрочки
    private static bool CheckPaymentPlan(IEnumerable<string> arr) => arr.All(item => int.TryParse(item.Split()[1], out _));

    public static void Load()
    {
        if (!Directory.Exists(TemplateDict))
            Directory.CreateDirectory(TemplateDict);

        if (!Directory.Exists(OutputDict))
            Directory.CreateDirectory(OutputDict);
    }
}