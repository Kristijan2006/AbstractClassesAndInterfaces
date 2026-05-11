using Class02_Homework;
using System;

class WebPage : ISearchable
{
    private string content;

    public WebPage(string content)
    {
        this.content = content;
    }

    public void Search(string word)
    {
        if (content.Contains(word))
        {
            Console.WriteLine($"WebPage contains: {word}");
        }
        else
        {
            Console.WriteLine($"WebPage does not contain: {word}");
        }
    }
}


