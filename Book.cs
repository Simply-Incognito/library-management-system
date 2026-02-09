using System.Runtime.Serialization;

namespace Library_Management_System;

public class Book
{
    // Fields
    // private readonly IDGenerator _idGenerator;

    // props
    public int ID {get; set;}
    public string BookTitle {get; set;} = string.Empty;
    public string AuthorName {get; set;} = string.Empty;
    public int PublicationYear {get; set;} = default;
    public string Status {get; set;} = "Available";

    // ctor
    public Book()
    {
        // _idGenerator = new IDGenerator();
        // ID = _idGenerator.GenerateBookID();
    }

}
