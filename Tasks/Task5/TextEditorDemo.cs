namespace Lab4.Tasks.Task5;

static class TextEditorDemo
{
    public static void Run()
    {
        TextDocument document = new();
        TextEditor editor = new(document);

        editor.Write("Перший варіант тексту.");
        Print(document);

        editor.Add(" Додано друге речення.");
        Print(document);

        editor.Write("Текст повністю змінено.");
        Print(document);

        Console.WriteLine("Скасування останньої зміни:");
        editor.Undo();
        Print(document);

        Console.WriteLine("Ще одне скасування:");
        editor.Undo();
        Print(document);
    }

    private static void Print(TextDocument document)
    {
        Console.WriteLine($"Поточний документ: {document.Text}");
    }
}
