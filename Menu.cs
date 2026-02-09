namespace Library_Management_System;

public class Menu
{
    // Fields
    private readonly LibraryManager _libraryManager;

    // ctor
    public Menu()
    {
        _libraryManager = new();
    }

    // Methods
    public void GetUserChoice()
    {
        bool exit = false;

        while (!exit)
        {
            DisplayMenu();
            Console.Write("\nReply:   ");
            bool isValidInt = int.TryParse(Console.ReadLine(), out int choice);

            while (!isValidInt)
            {
                Console.Error.WriteLine("\nInvalid input. Try again.");
                Console.Write("\nReply:   ");
                isValidInt = int.TryParse(Console.ReadLine(), out choice);
            }

            switch (choice)
            {
                case 1:
                    _libraryManager.AddBook();
                    break;

                case 2:
                    _libraryManager.ViewAllBooks();
                    break;

                case 3:
                    _libraryManager.BorrowBook();
                    break;

                case 4:
                    _libraryManager.ReturnBook();
                    break;

                case 5:
                    Console.WriteLine($"Exiting...");
                    exit = true;
                    break;

                default:
                    Console.Error.WriteLine("Invalid input. Try again.");
                    break;
            }
        }
    }

    public void DisplayMenu()
    {
        Console.WriteLine($"\n==================== Welcome to the Library Management System ====================\n");
        Console.WriteLine($"Please select an option: \n1. Add a Book\n2. View All Books\n3. Borrow a Book\n4. Return a Book\n5. Exit");
    }
}