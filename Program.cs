using System;
using System.Collections.Generic;

// Class 1: Penjumlahan dengan Generic Method
class Penjumlahan
{
    // Generic method untuk menjumlahkan tiga angka
    public static void JumlahTigaAngka<T>(T a, T b, T c)
    {
        // Menggunakan dynamic untuk operasi penjumlahan
        dynamic result = (dynamic)a + (dynamic)b + (dynamic)c;
        Console.WriteLine($"Hasil penjumlahan: {result}");
    }
}

// Class 2: SimpleDataBase sebagai Generic Class
class SimpleDataBase<T>
{
    // Private field untuk menyimpan data generik
    private List<T> storedData;
    
    // Private field untuk menyimpan waktu input
    private List<DateTime> inputDates;

    // Constructor untuk menginisialisasi kedua list
    public SimpleDataBase()
    {
        storedData = new List<T>();
        inputDates = new List<DateTime>();
    }

    // Method untuk menambahkan data baru
    public void AddNewData(T newData)
    {
        storedData.Add(newData);
        inputDates.Add(DateTime.UtcNow);
    }

    // Method untuk mencetak semua data dengan format yang ditentukan
    public void PrintAllData()
    {
        for (int i = 0; i < storedData.Count; i++)
        {
            Console.WriteLine($"Data {i + 1} berisi: {storedData[i]}, yang disimpan pada waktu UTC: {inputDates[i]}");
        }
    }
}

// Main Program
class Program
{
    static void Main()
    {
        // CLASS 1: Pemanggilan Penjumlahan dengan Generic Method
        Console.WriteLine("=== CLASS 1: Penjumlahan (Generic Method) ===");
        Penjumlahan.JumlahTigaAngka<float>(10f, 30f, 82f);

        Console.WriteLine("\n=== CLASS 2: SimpleDataBase (Generic Class) ===");
        
        // CLASS 2: Pemanggilan SimpleDataBase dengan Generic Class
        // Membuat instance SimpleDataBase bertipe float
        SimpleDataBase<float> database = new SimpleDataBase<float>();

        // Menambahkan tiga data
        database.AddNewData(10f);
        database.AddNewData(30f);
        database.AddNewData(82f);

        // Mencetak semua data
        database.PrintAllData();
    }
}
