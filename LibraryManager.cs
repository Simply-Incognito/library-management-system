namespace Library_Management_System;

public class LibraryManager : ILibraryManager
{
    // props
    private readonly IDGenerator _idGenerator;

    public Dictionary<long, Book> BookStore;
    //public List<Book> BookStore;

    public LibraryManager()
    {
         _idGenerator = new IDGenerator();
        BookStore = [];
    }

    // Methods

    public Book RequestBookDetails()
    {
        Book _book = new()
        {
            ID = _idGenerator.GenerateBookID()
        }; // create new book instance and set ID
        
        // Book Title
        Console.Write("Enter the book title: ");
        string title = Console.ReadLine()!;

        while (string.IsNullOrEmpty(title))
        {
            Console.WriteLine("Invalid title. Title cannot be null or empty!");
            Console.Write("Enter the book title: ");
            title = Console.ReadLine()!;
        }

        _book.BookTitle = title;

        // Author name
        Console.Write("Enter the author's name: ");
        string authorName = Console.ReadLine()!;

        while (string.IsNullOrEmpty(authorName))
        {
            Console.WriteLine("Invalid author name. Author name cannot be null or empty!");
            Console.Write("Enter the author's name: ");
            authorName = Console.ReadLine()!;
        }

        _book.AuthorName = authorName;

        // publication year
        Console.Write("Enter the publication year: ");
        bool isValidInt = int.TryParse(Console.ReadLine()!, out int publicationYear);

        while (!isValidInt || publicationYear > DateTime.Now.Year)
        {
            Console.Write("Invalid year! Enter a valid publication year");
            isValidInt = int.TryParse(Console.ReadLine()!, out publicationYear);
        }

        _book.PublicationYear = publicationYear;
        return _book;

    }
    public void AddBook()
    {
        Book book = RequestBookDetails();
        book.Status = "Available";
        Console.WriteLine($"ID: {book.ID}");
        BookStore.Add(book.ID, book);
        Console.WriteLine($"\nNew book: '{book.BookTitle}' added successfully!\n");
    }
    public void ViewAllBooks()
    {
        if (BookStore.Count == 0)
        {
            Console.WriteLine("\nAll dusty here. No book to display.");
        }
        else
        {
            int index = 1;

            foreach (var bookRecord in BookStore)
            {
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine($"Book {index}:");
                Console.WriteLine($"* Book ID: {bookRecord.Key}\n* Book Title: {bookRecord.Value.BookTitle}\n* Book Author: {bookRecord.Value.AuthorName}\n* Publication Year: {bookRecord.Value.PublicationYear}\n* Availabilty Status: {bookRecord.Value.Status}\n");
                ++index;
            }
        }
    }
    public void BorrowBook()
    {
        // check if bookstore has any books
        if (BookStore.Count == 0)
        {
            Console.Error.WriteLine("\nNothing to borrow. Bookstore is empty.\n");
            return;
        }

        // Request book id
        Console.Write("\nEnter the Book ID: ");
        bool isValidLong = long.TryParse(Console.ReadLine(), out long id);

        while (!isValidLong)
        {
            Console.Write("\nInvalid Book ID. Try again: ");
            isValidLong = long.TryParse(Console.ReadLine(), out id);
        }

        if (!BookStore.TryGetValue(id, out Book? requestedBook))
        {
            Console.Error.WriteLine($"\nNothing to borrow. Book with ID {id} not found.\n");
        }
        else if (requestedBook.Status != "Available")
        {
            Console.WriteLine($"\nThe Book '{requestedBook.BookTitle}' is not available at the moment.\n");
        }
        else
        {
            requestedBook.Status = "Borrowed";
            Console.WriteLine($"\nThe Book '{requestedBook.BookTitle}' borrowed successfully!\n");
        }
    }
    public void ReturnBook()
    {
        // check if bookstore has any books
        if (BookStore.Count == 0)
        {
            Console.Error.WriteLine("\nNothing to borrow. Bookstore is empty.\n");
            return;
        }

        // Request book id
        Console.Write("\nEnter the Book ID: ");
        bool isValidLong = long.TryParse(Console.ReadLine(), out long id);

        while (!isValidLong)
        {
            Console.Write("\nInvalid Book ID. Try again: ");
            isValidLong = long.TryParse(Console.ReadLine(), out id);
        }

        if (!BookStore.TryGetValue(id, out Book? requestedBook))
        {
            Console.WriteLine($"\nNothing to show. Book with ID '{id}' not found.\n");
        }
        else
        {
            requestedBook.Status = "Available";
            Console.WriteLine($"\nThe Book '{requestedBook.BookTitle}' returned successfully!\n");
        }
    }

}