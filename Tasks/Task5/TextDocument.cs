namespace Lab4.Tasks.Task5;

class TextDocument
{
    public string Text { get; private set; }

    public TextDocument(string text = "")
    {
        Text = text;
    }

    public void SetText(string text)
    {
        Text = text;
    }

    public void AppendText(string text)
    {
        Text += text;
    }

    public TextDocumentMemento Save()
    {
        return new TextDocumentMemento(Text);
    }

    public void Restore(TextDocumentMemento memento)
    {
        Text = memento.Text;
    }
}
