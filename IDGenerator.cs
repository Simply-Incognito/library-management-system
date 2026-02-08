namespace Library_Management_System;

public class IDGenerator
{
    // prop
    private readonly List<long> IDStore;

    // ctor
    public IDGenerator()
    {
        IDStore = [];
    }

    public long GenerateBookID()
    {
        long id = new Random().NextInt64(0, 9999);
        while (IDStore.Contains(id))
        {
            id = new Random().NextInt64(0, 9999);
            IDStore.Add(id);
        }
        return id;
    }
}