namespace Library_Management_System;

public class IDGenerator
{
    // prop
    public readonly List<int> IDStore;
    private int ID {get; set;}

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
        } else
        {
            ID = IDStore[^1] + 1;
        }
       
       IDStore.Add(ID);
        // long id = new Random().NextInt64(0, 9999);
        // while (IDStore.Contains(id))
        // {
        //     id = new Random().NextInt64(0, 9999);
        //     IDStore.Add(id);
        // }
        return ID;
    }
}