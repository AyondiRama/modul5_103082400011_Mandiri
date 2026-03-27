// Program: tpmodul5_10308240011
// Implementasi Generic Method dan Generic Class

class Program
{
    static void Main(string[] args)
    {
        // Memanggil HaloGeneric dengan generic method
        HaloGeneric.SapaUser("Muhammad Ayondi Ramadhan");

        // Memanggil DataGeneric dengan generic class
        var dataUser = new DataGeneric<string>("10308240011");
        dataUser.PrintData();
    }
}

// CLASS 1: HaloGeneric - Implementasi Generic Method
class HaloGeneric
{
    // Generic method yang menerima parameter bertipe T
    public static void SapaUser<T>(T nama)
    {
        Console.WriteLine($"Halo user {nama}");
    }
}

// CLASS 2: DataGeneric - Implementasi Generic Class
class DataGeneric<T>
{
    // Private field untuk menyimpan data bertipe T
    private T data;

    // Constructor yang menerima parameter bertipe T
    public DataGeneric(T data)
    {
        this.data = data;
    }

    // Method untuk mencetak data yang tersimpan
    public void PrintData()
    {
        Console.WriteLine($"Data yang tersimpan adalah: {data}");
    }
}
