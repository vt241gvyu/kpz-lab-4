namespace Lab4.Tasks.Task5;

class TextEditor
{
    private readonly Stack<TextDocumentMemento> _history = new();

    public TextDocument Document { get; }

    public TextEditor(TextDocument document)
    {
        Document = document;
        Save();
    }

    public void Write(string text)
    {
        Document.SetText(text);
        Save();
    }

    public void Add(string text)
    {
        Document.AppendText(text);
        Save();
    }

    public void Save()
    {
        _history.Push(Document.Save());
    }

    public void Undo()
    {
        if (_history.Count <= 1)
        {
            Console.WriteLine("Немає попереднього стану документа.");
            return;
        }

        _history.Pop();
        Document.Restore(_history.Peek());
    }
}
