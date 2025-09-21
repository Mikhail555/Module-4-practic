using System;

// Интерфейс/абстракт класс документа
public abstract class Document
{
    public abstract void Open();
}

// Конкретные доки
public class Report : Document
{
    public override void Open() => Console.WriteLine("📄 Открыт отчет.");
}

public class Resume : Document
{
    public override void Open() => Console.WriteLine("📄 Открыто резюме.");
}

public class Letter : Document
{
    public override void Open() => Console.WriteLine("📄 Открыто письмо.");
}

// Новый документ: Инвойс
public class Invoice : Document
{
    public override void Open() => Console.WriteLine("📄 Открыт счет (Invoice).");
}

// Абстракт Создатель
public abstract class DocumentCreator
{
    public abstract Document CreateDocument();
}

// Конкретные фабрики
public class ReportCreator : DocumentCreator
{
    public override Document CreateDocument() => new Report();
}

public class ResumeCreator : DocumentCreator
{
    public override Document CreateDocument() => new Resume();
}

public class LetterCreator : DocumentCreator
{
    public override Document CreateDocument() => new Letter();
}

public class InvoiceCreator : DocumentCreator
{
    public override Document CreateDocument() => new Invoice();
}

// Тестирую
class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите тип документа: report / resume / letter / invoice");
        string choice = Console.ReadLine()?.ToLower();

        DocumentCreator creator = choice switch
        {
            "report" => new ReportCreator(),
            "resume" => new ResumeCreator(),
            "letter" => new LetterCreator(),
            "invoice" => new InvoiceCreator(),
            _ => null
        };

        if (creator == null)
        {
            Console.WriteLine("❌ Неизвестный тип документа!");
            return;
        }

        Document doc = creator.CreateDocument();
        doc.Open();
    }
}



// Вывод

// Создан абстракт класс Document с методом Open()

// Реализованы конкретные документы репорт письмо и тд

// Создана абстракт фабрика DocumentCreator с методом CreateDocument()

// Для каждого документа — свой классфабрика

// В запуке юзер выбирает тип документа ну и выбирается фабрика и создает документ 