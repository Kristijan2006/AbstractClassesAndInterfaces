using Class02_Homework;

class Document : ISearchable
{
    private string text;

    public Document(string text)
    {
        this.text = text;
    }

    public void Search(string word)
    {
        if (text.Contains(word))
        {
            Console.WriteLine($"Document contains: {word}");
        }
        else
        {
            Console.WriteLine($"Document does not contain: {word}");
        }
    }
}









                