namespace Library_Management_System;

public class IDGenerator
{
    // prop
    private readonly List<int> IDStore;
    private int ID { get; set; }

    // ctor
    public IDGenerator()
    {
        ID = 0;
        IDStore = [];
    }

    public int GenerateBookID()
    {
        if (IDStore.Count == 0)
        {
            ++ID;
        }
        else
        {
            ID = IDStore[^1] + 1;
        }

        IDStore.Add(ID);
        return ID;
    }
}