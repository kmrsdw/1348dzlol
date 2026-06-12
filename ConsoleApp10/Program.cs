using LibraryApp.Models;

using var db = new AppDbContext();

while (true)
{
    Console.WriteLine("\n1 - Добавить книгу");
    Console.WriteLine("2 - Показать книги");
    Console.WriteLine("3 - Удалить книгу");
    Console.WriteLine("0 - Выход");

    var choice = Console.ReadLine();

    if (choice == "1")
    {
        var book = new Book();

        Console.Write("Автор: ");
        book.Author = Console.ReadLine();

        Console.Write("Название: ");
        book.Title = Console.ReadLine();

        Console.Write("Категория: ");
        book.Category = Console.ReadLine();

        Console.Write("Издательство: ");
        book.Publisher = Console.ReadLine();

        Console.Write("Год: ");
        book.Year = int.Parse(Console.ReadLine());

        Console.Write("Страниц: ");
        book.Pages = int.Parse(Console.ReadLine());

        db.Books.Add(book);
        db.SaveChanges();
    }
    else if (choice == "2")
    {
        foreach (var b in db.Books.ToList())
        {
            Console.WriteLine($"{b.Id} | {b.Author} | {b.Title}");
        }
    }
    else if (choice == "3")
    {
        Console.Write("ID: ");
        int id = int.Parse(Console.ReadLine());

        var book = db.Books.Find(id);
        if (book != null)
        {
            db.Books.Remove(book);
            db.SaveChanges();
        }
    }
    else if (choice == "0")
    {
        break;
    }
}