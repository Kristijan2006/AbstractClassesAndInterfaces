using System;

class Program
{
    static void Main(string[] args)
    {
        Document doc = new Document("C# is powerful");
        WebPage page = new WebPage("Learn C# online");

        doc.Search("powerful");
        page.Search("online");
    }
}
