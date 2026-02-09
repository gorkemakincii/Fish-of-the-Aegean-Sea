using System;
using System.Collections;
using System.Collections.Generic;

//4. Soru
public class MyQueue<T> //Kendi kuyruk sınıfımızı oluşturuyoruz
{
    private Node front;  //Kuyruğun başı
    private Node rear;   //Kuyruğun sonu
    private int size;    //Kuyruğun boyutu

    //Node sınıfı, her bir elemanı tutacak
    private class Node
    {
        public T Data;
        public Node Next;

        public Node(T data)
        {
            Data = data;
            Next = null;
        }
    }

    public MyQueue()
    {
        front = null;
        rear = null;
        size = 0;
    }

    //Kuyruğa eleman eklemek
    public void Enqueue(T item)
    {
        Node newNode = new Node(item);

        if (rear == null)
        {
            front = rear = newNode;
        }
        else
        {
            rear.Next = newNode;
            rear = newNode;
        }

        size++;
    }

    //Kuyruktan eleman çıkarmak
    public T Dequeue()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Kuyruk boş.");

        T item = front.Data;
        front = front.Next;

        if (front == null)
            rear = null;

        size--;
        return item;
    }
    // Kuyruğun boş olup olmadığını kontrol etmek
    public bool IsEmpty()
    {
        return size == 0;
    }
}

public class Customer //Müşteri sınıfını oluşturuyoruz
{
    public int Products { get; set; }
    public double CompletionTime { get; set; }  //İşlem tamamlanma süresi
}

public class OncelikliKuyruk //Priority Queue sınıfını oluşturuyoruz
{
    private List<int> kuyruk; //Kuyruğu saklayacak liste 

    public OncelikliKuyruk() //Yapıcı metot
    {
        kuyruk = new List<int>();
    }

    public void Ekle(int eleman) //Kuyruğa eleman ekleme
    {
        kuyruk.Add(eleman);
    }

    public int Sil() //Kuyruktan en öncelikli (en küçük tamsayı) elemanı çıkarma
    {
        if (isEmpty())
        {
            Console.WriteLine("Kuyruk boş!");
            return -1;
        }


        kuyruk.Sort();  //Listeyi küçükten büyüğe sıralıyoruz
        int enOncelikliMusteri = kuyruk[0];  //İlk eleman en küçük olacak
        kuyruk.RemoveAt(0);  //En küçük elemanı listeden çıkarıyoruz
        return enOncelikliMusteri; //Çıkarılan elemanı döndürüyoruz
    }

    public bool isEmpty() // Kuyruk boş mu? kontrol etme
    {
        return kuyruk.Count == 0;
    }

    public void Yazdir() //Kuyruktaki elemanları yazdırma
    {
        Console.WriteLine("Kuyruktaki ürün sayıları:");
        foreach (var eleman in kuyruk)
        {
            Console.WriteLine(eleman); //Ürün sayısını yazdırıyoruz
            Console.WriteLine("-------------------");
        }
    }
}

public class Program
{
    //Main metot
    public static void Main(string[] args)
    {
        MyQueue<Customer> queue = new MyQueue<Customer>(); //Müşteri kuyruğunu oluşturuyoruz

        //Müşterilerin sepetlerindeki ürün sayıları 
        int[] products = { 15, 1, 12, 8, 7, 4, 21, 3, 2, 6, 5, 9, 11 };
        double productProcessingTime = 3.3;  //Her ürünün okutulma süresi 

        //Kuyruğa müşterileri ekliyoruz
        foreach (int productCount in products)
        {
            queue.Enqueue(new Customer { Products = productCount });
        }

        double totalCompletionTime = 0;
        double previousCompletionTime = 0;

        //Kuyruktaki her müşteri için işlem süresini hesaplıyoruz (4.a)
        Console.WriteLine("\nKuyruk (FIFO) veri yapısı kullanılarak hesaplanan işlem süreleri:");
        while (!queue.IsEmpty())
        {
            Customer customer = queue.Dequeue();
            double customerProcessingTime = customer.Products * productProcessingTime;
            customer.CompletionTime = previousCompletionTime + customerProcessingTime;
            previousCompletionTime = customer.CompletionTime;

            totalCompletionTime += customer.CompletionTime;


            Console.WriteLine($"Müşteri ürün sayısı: {customer.Products}, İşlem tamamlanma süresi: {customer.CompletionTime:F2} saniye");
        }

        double averageCompletionTime = totalCompletionTime / products.Length;
        Console.WriteLine($"\nOrtalama işlem tamamlanma süresi: {averageCompletionTime:F2} saniye");

        Console.WriteLine("\n****************************************************************\n");

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        OncelikliKuyruk priorityQueue = new OncelikliKuyruk(); //PQ sınıfından bir adet PQ nesnesi oluşturuyoruz

        //Kuyruğa müşterileri ürün sayısına göre ekliyoruz
        foreach (int productCount in products)
        {
            priorityQueue.Ekle(productCount);
        }

        double totalCompletionTimee = 0;
        double previousCompletionTimee = 0;

        //Öncelikli kuyruktaki her müşteri için işlem süresi hesaplıyoruz (4.b)
        Console.WriteLine("\nÖncelikli Kuyruk (PQ) kullanılarak hesaplanan işlem süreleri:");
        while (!priorityQueue.isEmpty())
        {
            int productCount = priorityQueue.Sil(); //En küçük ürün sayısına sahip müşteriyi ilk işleme sokuyoruz
            double customerProcessingTimee = productCount * productProcessingTime;
            double completionTimee = previousCompletionTimee + customerProcessingTimee;
            previousCompletionTimee = completionTimee;

            totalCompletionTimee += completionTimee;

            Console.WriteLine($"Müşteri ürün sayısı: {productCount}, İşlem tamamlanma süresi: {completionTimee:F2} saniye");
        }

        double averageCompletionTimee = totalCompletionTimee / products.Length;
        Console.WriteLine($"\nOrtalama işlem tamamlanma süresi: {averageCompletionTimee:F2} saniye");


        //Kasalarda Queue ve PQ veri yapıları kullanımının sonuçlarını karşılaştırıyoruz (4.c)

        Console.WriteLine("\n\n");

        Console.WriteLine("--------------- 4. Soru c şıkkı (Queue ve PQ karşılaştırma) ---------------");
        Console.WriteLine($"Queue kullanımı sonucu ortalama işlem tamamlanma süresi = {averageCompletionTime:F2}\n" +
    $"Priority Queue sonucu ortalama işlem tamamlanma süresi = {averageCompletionTimee:F2}\nAradaki fark = {(averageCompletionTime - averageCompletionTimee):F2}");


        Console.WriteLine("\nQueue veri yapısında FIFO prensibi uygulandığı için ilk gelen müşteri haklı olarak ilk işleme alınır ve ondan sonra gelen müşteriler daha az eşyası olsa dahi beklemek zorundadırlar");
        Console.WriteLine("Fakat Priority Queue (Öncelik Kuyruğu) veri yapısında kimin ilk önce geldiğinden bağımsız olarak en az eşyası olan ilk işleme alınır ve böylelikle az eşyası olanlar fazladan sırada beklemek" +
            "zorunda kalmazlar ve ortalama işlem süresi azalır.");

        Console.WriteLine("\n\n");

        // 5.Soru (Yorum sorusu)

        Console.WriteLine("--------------- 5. Soru (Yorum Sorusuna Cevabım) ---------------");
        Console.WriteLine("Eğer bilgileri bir internet sayfası yerine chatbot'a sorarak çekseydik zaman açısından büyük bir tasarruf etmiş (1. örnek) " +
            "ve herhangi bir internet sitesinin bize verebileceği bilgilerden daha detaylı ve spesifik bilgilere erişim imkanımız olurdu(2. örnek). " +
            "Fakat bunu yapsaydık dezavantaj olarak verilen bilgilerin doğruluğu konusunda emin olamazdık çünkü chatbotlar her nekadar bir çok konuda yardımcı olabilseler de " +
            "yanlış bilgiler verme olasılığı bir hayli yüksektir.");

        Console.ReadLine();
    }
}

