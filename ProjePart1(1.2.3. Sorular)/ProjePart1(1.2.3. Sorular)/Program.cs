using System;
using System.Collections.Generic;

//Sınıflar

public class EgeDeniziB //EgeDeniziB sınıfı oluşturuyoruz (1.a)
{
    public string Balık_Adı { get; set; }
    public string Diğer_Adı { get; set; }
    public string Boyut { get; set; }
    public string Bilgi { get; set; }
    public List<string> Ortam { get; set; }

    public EgeDeniziB(string balıkAdı, string diğerAdı, string boyut, string bilgi, List<string> ortam)
    {
        Balık_Adı = balıkAdı;
        Diğer_Adı = diğerAdı;
        Boyut = boyut;
        Bilgi = bilgi;
        Ortam = ortam;
    }

    public override string ToString()
    {
        var result = "";

        if (!string.IsNullOrEmpty(Balık_Adı))
            result += $"Balık Adı: {Balık_Adı}\n";
        if (!string.IsNullOrEmpty(Diğer_Adı) && Diğer_Adı != "Yok")
            result += $"Diğer Adı: {Diğer_Adı}\n";
        if (!string.IsNullOrEmpty(Boyut))
            result += $"Boyut: {Boyut}\n";
        if (!string.IsNullOrEmpty(Bilgi))
            result += $"Bilgi: {Bilgi}\n";
        if (Ortam != null && Ortam.Count > 0)
            result += $"Ortam: {string.Join(", ", Ortam)}\n";

        return result.Trim(); // Fazladan boşluk olmasın
    }
}

class StackX //Kendi yığıt sınıfımızı oluşturuyoruz 
{
    private int maxSize; // stack array size
    private EgeDeniziB[] stackArray; // array to hold EgeDeniziB objects
    private int top; // top of stack

    public StackX(int s) // constructor
    {
        maxSize = s; // set array size
        stackArray = new EgeDeniziB[maxSize]; // create array
        top = -1; // no items yet
    }

    public void Push(EgeDeniziB item) // add item to stack
    {
        if (isFull())
        {
            Console.WriteLine("Stack is full, cannot push.");
            return;
        }
        stackArray[++top] = item; // increment top, insert item
    }

    public EgeDeniziB Pop() // remove item from stack
    {
        if (isEmpty())
        {
            Console.WriteLine("Stack is empty, cannot pop.");
            return null;
        }
        return stackArray[top--]; // access item, decrement top
    }

    public EgeDeniziB Peek() // view item at top of stack
    {
        if (isEmpty())
        {
            Console.WriteLine("Stack is empty.");
            return null;
        }
        return stackArray[top];
    }

    public bool isEmpty() // true if stack is empty
    {
        return (top == -1);
    }

    public bool isFull() // true if stack is full
    {
        return (top == maxSize - 1);
    }
}

public class OncelikliKuyruk //PQ sınıfı oluşturuyoruz.
{
    private List<EgeDeniziB> kuyruk; // Kuyruğu saklayacak liste

    public OncelikliKuyruk() // Yapıcı metod
    {
        kuyruk = new List<EgeDeniziB>();
    }

    public void Ekle(EgeDeniziB eleman) // Kuyruğa eleman ekleme
    {
        kuyruk.Add(eleman); // Eleman kuyruğa ekleniyor
    }

    public EgeDeniziB Sil() // Kuyruktan en öncelikli (alfabetik olarak en küçük) elemanı çıkarma
    {
        if (isEmpty())
        {
            Console.WriteLine("Kuyruk boş!");
            return null;
        }

        // En küçük (alfabetik olarak en önce gelen) elemanı buluyoruz
        EgeDeniziB enOncelikliBalik = kuyruk[0];
        foreach (var balık in kuyruk)
        {
            if (string.Compare(balık.Balık_Adı, enOncelikliBalik.Balık_Adı) < 0)
            {
                enOncelikliBalik = balık; // Yeni en küçük balığı bulduk
            }
        }

        // En küçük balığı kuyruğumuzdan çıkarıyoruz
        kuyruk.Remove(enOncelikliBalik);
        return enOncelikliBalik; // Çıkarılan balığı döndürüyoruz
    }

    public bool isEmpty() // Kuyruk boş mu?
    {
        return kuyruk.Count == 0;
    }

    public void Yazdir() // Kuyruktaki elemanları yazdırma
    {
        Console.WriteLine("Kuyruktaki balıklar:");
        foreach (var balık in kuyruk)
        {
            Console.WriteLine(balık); // Balık bilgilerini yazdırıyoruz
            Console.WriteLine("-------------------");
        }
    }
}

class QueueX //Kendi kuyruk sınıfımızı oluşturuyoruz
{
    private int maxSize;
    private EgeDeniziB[] queArray; //Kuyrukta EgeDeniziB nesnelerini sakla
    private int front;
    private int rear;
    private int nItems;

    public QueueX(int s) 
    {
        maxSize = s;
        queArray = new EgeDeniziB[maxSize];
        front = 0;
        rear = -1;
        nItems = 0;
    }

    public void Insert(EgeDeniziB item) //Kuyruğa eleman ekle
    {
        if (isFull())
        {
            Console.WriteLine("Queue is full, cannot insert.");
            return;
        }
        if (rear == maxSize - 1) 
            rear = -1;
        queArray[++rear] = item; //Arka uca eleman ekle
        nItems++;
    }

    public EgeDeniziB Remove() //Kuyruktan eleman çıkar
    {
        if (isEmpty())
        {
            Console.WriteLine("Queue is empty, cannot remove.");
            return null;
        }
        EgeDeniziB temp = queArray[front++]; //Ön uca eriş ve artır
        if (front == maxSize) 
            front = 0;
        nItems--;
        return temp;
    }
    public bool isEmpty() //Kuyruk boş mu?
    {
        return (nItems == 0);
    }

    public bool isFull() //Kuyruk dolu mu?
    {
        return (nItems == maxSize);
    }
} 



class Program
{
    //Main metodu
    static void Main(string[] args)
    {

        //1. Soru (EGE Denizi Balıkları Listesi)

        string balikVerisi = @"
Akya Balığı;Carangida familyasının bir üyesi olan akya balığı, boyutları ve zevkli avcılığı ile olta balıkçılarının avlanırken en çok heyecanlandığı deniz balıklarından biridir. Akya olarak bilinen bu tür, aynı zamanda liça balığı olarak da adlandırılır.;Maksimum yetişkin boyutları, 200 cm uzunluk ve 50 kg ağırlıktır. Ancak, genellikle Ege denizinde bulunanların 120 cm civarına kadar büyüdükleri görülmüştür.;Üreme dönemleri olan Mayıs ve Ağustos arasında yumurtlamak için gittikleri nehir birleşimlerinde kefaller ve sardalyaları yiyerek güç toplarlar. Ana besinleri kefal yavrularıdır.;Nehir ağızlarına yakın alanlarda daha küçük boyuttakiler bulunurken büyük boyutlu akyalar, 40-50 metre derinlikte ve kıyıya uzak olmayan alanlarda yaşar.
Yaygın Aslan Balığı (Şeytan ateş balığı);Hint-Pasifik bölgesine özgü bir aslan balığı varyantı olan bu tür, bilimsel olarak Pterois miles olarak adlandırılmıştır. Benzerlikleri dolayısıyla kırmızı aslan balığı ile karıştırılırlar.;Hint-Pasifik bölgesinin yanı sıra ülkemiz sularından Ege denizinde de yaşadıkları biliniyor. Genel aslan balığı çeşitleri gibi bu tür de zehirli bir türdür.;Sırtında toplamda 13 adet diken bulunur. Renkleri kırmızı, gri veya ten rengi tonlarındadır. Geceleri avlandıklarından gündüzleri pek aktif bir tür değillerdir. Küçük kabuklular ve balıklar ile beslenirler.;Yetişkin boyutları 35 cm’ye kadar ulaşabilir. Ege balıkları arasında olsalar da yaygın olarak Kızıldeniz’de ve Endenozya sularında görülürler.
Barbunya (Barbun);Gerçek adı Barbunya balığı olsa da halk arasında Barbun adı ile bilinir. Mullidae familyasından olan bu türe Mullus barbatus bilimsel adı verilmiştir.;Ege denizi gibi sıcak ve ılıman suların kıyıya yakın kumlu ve çamurlu bölgelerinde yaşarlar. Nadiren de olsa kayalık alanlarda görülmektedirler. Tekir balığına benzerlikleri ile bilinirler. Aradaki farkı anlamak için burun, göz altı ve sırt yüzgecine bakılmalıdır.;Maksimum boyutları 40 cm’dir ancak, Ege Denizi bölgesindekiler genellikle 18-20 cm civarında olurlar. Ege balıkları arasında ticari öneme sahip, eti lezzetli balıklardandır.
Çipura;Çipura balığı diğer adıyla Çupra, Ege denizi balık türleri arasında yer alsa da aslında Akdeniz bölgesinde de yaşarlar.;Ilıman sulara sahip bölgelerin, kumlu ve çamurlu bölgelerinde yaşarlar. Zaman zaman nehir ağızları ve lagünlerde bulundukları da olur.;200 gr. ve üzeri olanlar Çipura, bunun altında olanlar ise Lidaki olarak isimlendirilir. Kuvvetli bir çeneye sahiptir ve bu sayede kabukluları kolayca yiyebilir.;Avlanmak isteniyorsa yaz aylarında kıyıya yakın, kış aylarında 30-40 metre derinlikte avlanabilirler. Kışın boyut olarak daha iri Çipuralar daha derin noktalara inerler. Ticari değeri yüksek ve eti oldukça lezzetli ege denizi balıklarındandır.
Çitari (Sarpa);Görüntü olarak Çipura balığına çok benzerdir. Halk arasında Sarpa balığı olarak bilinirler. Yüzeyden 70 metre derinliğe kadar uzanan yaşam alanları vardır.;Maviye çalan gri renkli üst kısımları, gümüş renkli yan kısımları vardır. Maksimum olarak 51 cm uzunluk ölçülmüş olup, genellikle 15-30 cm civarında görülürler.;Ege denizi balık türleri arasında ticari değeri yoktur. Yapılan araştırmalarda tam olarak tespit edilemese de balığın tükettiği bir alg neticesinde, sarpa yiyen insanlarda halüsinojenik balık sarhoşluğu denilen rahatsızlığa sebep olur.
Çizgili Hani Balığı (Yazılı Hani);Hani balığı, Orfoz’un da içinde bulunduğu Serranidae familyasından ve Levreğin içinde bulunduğu Serraninae alt türünden bir balıktır. Bilimsel adı Serranus scriba’dır. Çizgili hani balığı Ege denizi balıkları arasında yer almaktadır ancak hani balıkları genel olarak Akdeniz ve Karadeniz’de yaygındırlar.;Ülkemiz denizlerinden Ege Denizi’ne özgü Çizgili hani, 5 ila 150 metre arasında yaşam alanına sahiptir. Gündüzleri kayalıkların oluşturduğu mağaralarda geçirirken, alacakaranlık ve geceleri avlanmak için ortaya çıkar.;Genellikle yalnız yaşadıkları görülse de küçük sürüler halinde yüzdüklerine de rastlanmaktadır. Uzunlukları en fazla 25 cm’ye ulaşır. Kabuklular, kafadanbacaklılar ve küçük balıklar ile beslenir. Ticari değeri olmayan, eti lezzetli Ege balıklarından biridir.
Dikenli vatoz;Dikenli vatoz, Dasyatidae familyasından bir vatoz balığı türüdür. Akdeniz ve Karadeniz bölgelerimizde de görülen bu tür, daha fazla görülmesi sebebiyle Ege Denizi balık türleri arasında bulunmalıdır.;Çok derin sularda değil, genellikle 60 metre civarı derinlikte ve çamurlu alanlarda yaşarlar. Ana besinleri dipte yaşayan kabuklu türleridir. Ek olarak yumuşakçalar, solucanlar ve küçük balıklarla da beslenir.;Ege denizinde bulunan dikenli vatozlar, genellikle 40-45 cm civarında veya daha küçük boyuttadır. Tırtırlı kuyruk ve iğneleri yüzünden insanlar için tehlikeli balık türleri arasındadır. Ticari değeri yoktur.
Eşkina;Eşina balığı, Sciaenidae familyasından bir deniz balığı türüdür. Bilimsel adı Sciaena umbra olan bu tür, Akdeniz ve Ege Denizi bölgelerimizde bulunmaktadır. Eşkina balığı amatör avcılık yapanların sıklıkla karşılaştığı bir türdür.;Yavru eşkinalar kıyı şeritlere yakın nehir ağızlarında yaşarken, yetişkinler 5 metre ile 200 metre arasında yaşarlar. Ege balıkları listemize dahil ettiğimiz eşkina, en fazla 60 cm boyuta ulaşabilir ancak, ülkemiz sularında genellikle 30-40 cm civarında görülürler.;Bu balığı sıradışı kılan bir özelliği de vardır. Balığın kafasından, alın bölgesinden 1 cm çapında taş çıkar. Bilimsel olarak kanıtlanmamış olsa da bu taş limon ile eritilerek tüketildiğinde böbrek taşı rahatsızlığına iyi geldiği düşünülür.;Ticari değer açısından orta seviyelerdedir. Genellikle balık lokantalarında servis edilen, lezzetli bir türdür.
Horozbina Balığı;Horozbina, Blenniidae familyasından 900 civarı alt türe sahip hem tuzlu hem de tatlı sularda (küçük bir bölümü) yaşayan alt varyantlara sahip balık türlerinin ortak adıdır.;Horozbina tür adı altında 150 farklı cins ve 900 civarı da varyant tanımlanmıştır. Tatlı su blennysi olarak bilinen bir türü, nadiren de olsa akvaryumlarda beslenmektedir.;Genellikle küçük boyutlara sahip olabilen bu balığın, yılan balığına benzer varyantlarıyla 55 cm boyutuna ulaştığı görülmüştür. İri bir göz ve ağız yapısına sahiptir.;Zamanlarının büyük kısmını deniz tabanında ve kayalık yarıklarında geçirirler. Ticari değeri olmayan, Akdeniz ve Ege Denizi balıklarından biridir.
İskaroz (Papağan Balığı);Genellikle ılıman ve sıcak sulara sahip denizlerde yaşarlar. Bilimsel adı Sparisoma cretense olan tür Scaridae familyasındandır.;Parlak renklere sahip bir balıktır. Görünüşü itibariyle sazan balığının tropik halini andırır. Papağan isminin verilmesi ağızlarının papağan gagasına benzemesindendir.;Erkekler daha koyu tondaki renklere sahipken dişiler, kırmızı-turuncu tonlarındadır. Zamanlarının çoğu mercan resiflerinde geçer. Burada deniz yosunu ile beslenirler.;Yetişkin dönemlerinde en fazla 50 cm olabilirler ancak, ülkemizdeki iskaroz balıkları 20-30 cm civarındadır. Ticari değeri bulunmayan iskarozun eti orta lezzettedir.
İskorpit Balığı;İskorpit, Ege balıkları arasında zehirli türlerden biridir. Yüzgeçlerinde bulunan dikenlere dokunulduğunda kişiyi zehirler ve bölgede kızarıklık, şişlik görülür.;Bu etki 2-3 gün devam eder. Amonyak kullanılarak tedavi edilebilir. Özellikle amatör balıkçılar tarafından kırlangıç balığı ile karıştırılıp yaralanmalara sebep olmaktadır. Tutulduğunda dikenlerine dokunmamaya dikkat edilmelidir.;Kaydedilmiş maksimum uzunluk 37 cm iken, ülkemiz sularında yetişkin olanları 20-25 cm civarında görülürler. Akdeniz, Karadeniz ve Ege denizi balık türlerinden biridir.;İskorpit, zehirli balıklardan biri olsa da eti lezzetli olan ve barındırdığı vitamin ve yağlar ile insan sağlığına çok yararlı bir balıktır.
İsparoz (İspari Balığı);Sparidae familyasından olan isparinin bilimsel adı Diplodus annularis’dir. Bu balık genellikle ılıman sahil bölgelerine yakın alanlarda yaşar. Ege balıklarından biridir ve diğer denizlerimizde de bulunur.;Maksimum 25 cm uzunluğa erişebilirler. Ülkemiz sularında 15-18 cm civarında ispariler bulunur. Sportif balıkçılıkta sevilen bir balık türüdür. Genç olanları kışın lagünlere giderek beslenirler. Karides, yavru balıklar ve kurtçuklar ana besinleridir.;Ticari değeri düşüktür ve genellikle olta balıkçılığı ile avlanırlar. Eti lezzetli ve az kılçıklı bir balıktır.
İzmarit Balığı (İstrongilos);İzmarit balığı, Ege denizi balık türleri arasında yer alıyor ancak Akdeniz bölgelerimizde daha yaygın bulunur. Bilimsel adı Spicara smaris olan izmarit, Sparidae familyasından bir deniz balığı türüdür.;Ilık sulara sahip bölgelerin kayalık, çamurlu dip kısımlarında yaşamaktadır. En fazla 25 cm boyutuna (erkekler) ulaşan bu tür, ülkemizde genellikle 15 cm civarında görülür.;Ülkemiz sularında iki tür izmarit yaşamaktadır; İstargilos ve Menekşe izmarit. Eti lezzetli bir balıktır ve genellikle önce pişirilip sonra ayıklanır.
Kalkan Balığı;Kalkan balığı (Scophthalmus maximus), gözleri vücudunun solunda olan, Scophthalmidae familyasından bir deniz balığı türüdür. Vücudunun sağını deniz tabanına yatmak için kullanır.;Ülkemizin tüm denizlerinde yaşayan bir türdür. Yaşam alanları 20 metre ile 70 metre arasındadır. Tipik balık türlerinden farklı olarak yuvarlak bir vücuda sahiptir. Maksimum 1 metre uzunluğa erişebilirler. Ülkemiz denizlerinde ise yetişkinler 60-70 cm civarında görülür.;Henüz yavruyken gözleri sağda ve solda ayrı durmaktadır. 8-10 cm civarına ulaştıklarında sağ göz vücutlarının sol tarafına kaymaya başlar.;Ticari değeri yüksek, eti çok lezzetli ege balıkları arasındadır.
Karagöz Balığı;Karagöz balığının Çipura ile yakın akrabalığı bulunmaktadır. Sarmos, mırmır, sivri gaga gibi birkaç çeşidi vardır.;Maksimum 50 cm boyutuna ulaşabilir. Ülkemizde Akdeniz, Karadeniz ve Ege Denizi bölgelerimizde yaşarlar. Bu bölgelerde yaygın olarak 25 cm civarında görülür. Kayalık, kumlu alanlarda yaşarlar.;Görünüşü ile Çupra balığına benzemesinin yanı sıra lezzet olarak da benzerdir. Serin dönemlerde tüketilmesi tavsiye edilir bu dönemlerde eti daha yağlı ve lezzetli olmaktadır.
Kolyoz Balığı;Uskumsugillerden olan kolyoz, Scombridae familyasından bir deniz balığıdır. Uskumruya çok benzeyen bir balıktır. Kuyruk yüzgecine bakılarak ayırt edilebilir. Bu türün kuyruk yüzgecinin ucu daha sivridir.;Genç olanlar kıyılara yakın kumlu alanlar ve yosun yataklarında yaşarken, yetişkin olanlar daha açıkta derin sularda yaşar.;Sürüler halinde yaşamlarını sürdürürler. En fazla 50 cm uzunluğa kadar büyüyebilir ancak ülkemiz sularında görülen yetişkinler ortalama 20-25 cm civarındadır. Eti lezzetli ege balıkları arasındadır.
Kırma Mercan;Kırma mercan balığı (Pagellus erythrinus) çipura ailesinden, Sparidae familyası mensubu, Akdeniz ve Ege balıklarından biridir. Özellikle Akdeniz ülkelerinde bolca tüketilen lezzetli bir balık türüdür.;İnce, oval yapıda bir vücuda sahip olan kırma mercan en fazla 50 cm boyutuna ulaşabilir. Genel olarak 15-30 cm arasında görülürler. Bu tür bir hermafrodittir; sonradan cinsiyet değiştirebilirler.;Genellikle hayatlarının ilk yıllarında dişi, sonraki yıllarında ise erkek olurlar. Hepçil bir balıktır ve ana besinleri küçük balıklar ve omurgasızlardan oluşur. Akdeniz ülkelerinde ticari değere sahip, lezzetli bir balıktır.
Lahoz Balığı (Grida balığı);Lahoz balığı Hani balıkları ailesinden, Ege ve Akdeniz bölgelerinde bulunan bir türdür. Bu tür iri ege balıkları arasındadır. En fazla 125 cm uzunluk ve 25 kg ağırlığa ulaşabilirler.;Yaşam alanları 20-250 metre arasında kayalık, çakıllı ve taşlı alanlardır. Son derece yırtıcı etçil balıklardan biridir. Yiyebileceği her türlü balık, omurgasız ve kabuklu türleri ile beslenir.;Orfoz balığı ile yakından akrabadır ve ticari değeri bulunduğu bölgeye göre değişir. Özellikle Akdeniz bölgesinde etinin lezzetli ile bilinir.;Bu tür birkaç farklı isimle bilinir.
Levrek;Birçoğumuzun da yakından tanıdığı Levrek balığı, Dicentrarchus familyasından bir balık türüdür. Bilimsel olarak ilk kez 1758 yılında Dicentrarchus labrax olarak tanımlanmıştır.;Şimdiye kadar kayıt altına alınan en büyük boyutları 1m ve 12 kg olsa da yaygın olarak 50 cm ve 5 kg civarında görülürler. Akdeniz ve Ege başta olmak üzere tüm denizlerimizde yaşadıkları biliniyor.;Haliçler, lagünler, akarsuların denize döküldüğü yerler ana yaşam alanlarıdır. Kısa bir süreliğine tatlı sulara geçtikleri de bilinmektedir (tatlı su levreklerinin dışında).;Ticari değeri yüksek, etinin lezzetini kanıtlamış Ege denizi balık türlerinden biridir.
Lipsoz Balığı;Lipsoz balığı, görünümü ile iskorpit balığına benzeyen Scorpaenidae familyasından bir balık türüdür. Lipsos ismiyle de bilinen bu türün bilimsel adı Scorpaena scrofa’dır.;Ülkemiz sularında Akdeniz ve Ege Denizi türlerinden biridir, Karadeniz bölgesinde bulunmaz. S. porcus türü Karadeniz bölgesinde görülebilir. İskorpit balığı gibi bu balık da zehirli balıklardan biridir.;Vücut rengi kiremit rengi tonlarından, pembemsi tonlara kadar değişebilir. En fazla 50 cm ve 3 kg ağırlığa ulaştığı biliniyor ancak, sularımızdaki yetişkin lipsoz balıkları genellikle 25-30 cm civarındadır.;Yenilebilir balıklardan biridir, en çok çorba ve buğulama yapıldığında lezzetlidir.
Lüfer Balığı;Lüfer, Pomatomidae familyasından bir balık türüdür. Ege balıkları arasında ekonomik değeri yüksek ve çok lezzetli bir balıktır. Bilimsel adı Pomatomus saltatrix olan lüfer, ülkemizin tüm denizlerinde bulunmaktadır.;Maksimum ölçülen boyutları 120 cm ve 14 kg’dır. Bölgemizde yaşayan yetişkin lüferler 30-60 cm arasında bulunurlar. Lüfer, gevşek ve küçük gruplar halinde yaşayan yırtıcı deniz balıklarından balıklardan biridir.;Lüfer çeşitli boyutlara göre farklı isimler almıştır: Sarıkanat: 18 – 25 cm boyutlarında olan lüfer yavrusudur. 18 cm altının avlanması veya satılması yasaktır. Lüfer: 28 – 35 cm boyutlarına ulaştığında lüfer adı verilir. Avlamak ve satış serbesttir. Kofana: 35 cm üzerine çıkan lüferlere bu ad verilmiştir. Avlanması ve satılması serbesttir. Sırtıkara: 50 cm’nin üzerindeki lüferlere verilmiş isimdir. Ülkemiz denizlerinde uzun süredir görülmemiştir. Avlamak ve satışını yapmak serbesttir.;Lüfer bir dönem koruma altına alınarak avlanılması ve satışı yapılması yasaklanmış balık türlerindendir. Ancak, günümüzde yasak bitirilerek 18 cm ve üzeri olanların avlanması ve satılması serbest bırakılmıştır.
Mahmuzlu camgöz köpek balığı;Mahmuzlu camgöz Squalidae familyasından, Akdeniz ve Ege Denizi başta olmak üzere ülkemiz sularında bulunmaktadır. Ülkemizde tüketilmese de Avrupa ülkelerinde tüketildiği bilinmektedir.;Ana besinleri balık sürüleri ve ahtapotlar olan bu türün, profesyonel balıkçıların ağlarına ciddi hasar verdiği biliniyor. Nadiren de olsa dip balıklarını avlayan amatör balıkçıların oltasına takıldığı görülmektedir.;En fazla 150 cm ve 10 kg boyutlarına eriştikleri tespit edilmiştir ancak, genellikle 80 cm ve 4 kg civarlarına ulaşırlar. Ticari değeri yoktur.
Mandagöz Mercan Balığı;Kırmızı (kızıl) çipura olarak da bilinen mandagöz mercan (Pagellus bogaraveo) Sparidae familyasından bir deniz balığıdır.;Akdeniz başta olmak üzere ılıman ve sıcak denizleri tercih eden bir türdür, ılıman ısısıyla Ege balıklarından da biridir. Bulunduğu bölgeye göre en fazla 400 ila 700 metre derine inebilen bir balıktır.;Kaydedilen en büyük uzunluk 70 cm, yaygın olarak da 30 cm ve 4 kg’dır. Eti lezzetli, ızgarada pişirilmesi tercih edilen bir mercan varyantıdır.
Melanur Balığı (Melanurya);Melanur diğer adıyla Melanurya, Sparidae familyasından bir deniz türüdür. Ülkemizde Akdeniz, Marmara ve Ege bölgelerinde bulunur. Bilimsel adı Oblada melanura olan melanur, Ege denizi balık türleri arasında yer alıyor.;Çok iri boyutlara ulaşabilen bir tür değildir. Kaydedilen maksimum boyutları, 38 cm ve 930 gr.dır. Ülkemiz sularında yaygın olarak 20 cm civarında görülürler. Hepçil olan türün ana besini omurgasızlardır.;Eti lezzetli türlerden biri olan melanurun ticari değeri orta seviyelerdedir.
Mersin Balığı;Mersin balığı birçok farklı türün ortak adıdır. Mersin balığı adı altında 19 farklı cins balık bulunmaktadır. Görünümlerindeki ufak farklılar ile ayrılırlar. Bu balıklar Acipenseridae familyasına aittir. Akdeniz bölgemizde daha yaygın olan tür, Ege balıkları arasında da bulunmaktadır.;Türe göre boyutları fark etmektedir. Yetişkin mersin balıkları ortalama 140 ila 300 cm uzunluğa, 100 ila 200 kg ağırlığa ulaşabilirler. Şimdiye kadarki ölçülen en büyük boyutlar; 7,2 metre ve 1571 kilogramdır.;Mersin balığı altında bulunan 19 farklı tür şu şekildedir: 1- Sibirya mersini  2- Kısa burunlu mersin balığı  3- Yangtze mersin balığı  4- Göl mersin balığı  5- Rus mersin balığı  6- Yeşil mersin balığı  7- Sakhalin mersin balığı  8- Japon mersin balığı  9- Adriyatik mersin balığı  10- Şip balığı  11- Körfez mersinbalığı  12- Atlantik mersin balığı  13- İran mersin balığı  14- Çuka balığı  15- Amur mersin balığı  16- Çin mersin balığı  17- Yıldızlı mersin balığı  18- Kolan balığı  19- Beyaz mersin balığı
Mürekkepbalığı;Mürekkepbalığı Cephalopoda (Kafadanbacaklılar) sınıfından, deniz türleri arasında olan bir yumuşakça türüdür. İkisi diğerlerinden daha uzun olan toplam 10 adet kolları vardır ve iç bölgelerinde çok sayıda vantuz bulunur.;Ege denizi balıkları arasında yer alan mürekkepbalığı, sıcak sularda yaşayan bir türdür. Bu türün boyutları çok değişkendir. Cinse göre 20 cm ile 17 metre arasında değişen çeşitleri vardır. Yaygın olarak yetişkin olanları 50-60 cm arasındadır.;Ticari değeri olan, eti lezzetli bir yumuşakça türüdür.
Mırmır Balığı;Sparidae familyasından olan mırmır balığı, ekonomik değeri yüksek lezzetli balık türlerinden biridir. Denizin diplerinde ve kumlu kısımlarda yaşayan mırmır balığı sıklıkla avlanan Ege balıkları arasındadır.;Ülkemizde Ege, Akdeniz ve Marmara bölgelerinde bolca bulunurlar. Ana besinlerini kabuklular, solucanlar ve yumuşakçalar oluşturur.;En fazla 55 cm ve 1 kg ağırlığa ulaşmaktadırlar ancak, yaygın boyutları 30 cm civarındadır. Ticari değeri yüksek Ege denizi balık türlerinden biridir.
Orfoz Balığı;Serranidae familyasından Orfoz, Taş hanisi adıyla da bilinir. Bilimsel adı Epinephelus marginatus’dur. Orfozlar hermafrodit (çift cinsiyetli) deniz balıkları arasındadır.;Orfoz balığı neslinin tükenmesiyle karşı karşıya olduğu için avlanması yasak türlerdendir. Ülkemizde Akdeniz ve Ege denizlerinin güney kısımlarında yaşarlar.;En fazla 140 cm ve 60 kg boyutlarına ulaşabilirler. Boyutları ile iri ege balıklarından biridir. Ülkemiz denizlerinde yaygın görülen boyutları ortalama 60 cm ve 15 kg’dır.
Orkinos (Ton balığı);Çoğumuzun marketlerde konserve içerinde gördüğü Orkinos, Uskumrugiller (Scombridae) ailesinin üyesidir. Kendi aralarında farklı türlere sahip olan, Orkinos ortak adı verilen bu balık denizlerdeki en iri balıklardan biridir.;Ege denizi balıkları arasında en büyük türlerden biridir. Yetişkin bir ton balığı, 6 metre uzunluğa ve 1 ton ağırlığa ulaşmaktadır. Ancak, bu boyutlarda Orkinos bulma ihtimali çok düşüktür genellikle 3-4 metre ve 400-600 kg arasında avlanırlar.;Ekonomik değeri çok yüksek ve son derece lezzetli balıklardandır.
Pisi Balığı;Pisi balığı kalkan ile karıştırılabilir ancak resimlerine bakıldığında kolayca ayırt edilebilir. Pleuronectidae familyasından olan pisi balığının vücudu kalkana göre daha elips şeklindedir ve kalkanın sırtında olan düğme diye tabir edilen kemikli yapılar yoktur.;Yine pisi balığının gözleri de vücudun sağ tarafındadır. En fazla 60 cm boyut ölçülmüştür ancak, yaygın boyutları 30 cm civarındadır.;Ülkemizde Akdeniz, Ege, Karadeniz ve Marmara bölgelerimizde bulunur.
Sardalya Balığı;Sardalya hamsi ile yakından akraba, Clupeinae familyasından bir balık türüdür. Sürüler halinde kıyıya yakın geçerek göç ederek yaşamlarını sürdürürler.;Akdeniz ve Karadeniz’de daha yaygın görülen sardalya, Ege denizi balık türleri arasında da yer almaktadır. Denizlerimizde 15-20 cm boyutlara ulaşırlar ancak okyanus bölgelerindeki sardalyalar 30 cm uzunluğa kadar büyümektedir.;Ticari değeri çok yüksek, lezzetli balık türlerindendir.
Sargan Balığı (Zargana);Tipik balık görünümünün dışında uzun ve ince bir vücuda sahip sargan (Belone belone), Belonidae familyasının üyesidir. Vücut yapıları sayesinde hızlı ve çevik deniz balıklarındandır.;Yaşadıkları bölgeye göre 1 metre uzunluğa erişmektedirler ancak Akdeniz ve Ege denizlerimizde 60 cm civarına kadar büyümektedirler.;Ana besinleri küçük balıklardır ve hamsi, çaça gibi balık türleri ile beslenir. Ticari değeri yüksek, lezzetli Akdeniz ve Ege balıkları arasındadır.
Sargoz Balığı;Sargoz, Akdeniz ve Ege bölgelerinde sıklıkla Karagöz ile karıştırılır. Diplodus sargus bilimsel adı verilmiştir ve Sparidae ailesinden bir deniz balığı türüdür.;Bu balık bölgeye göre farklı isimler almıştır. Baltabaş, Sargos ve Ak Karagöz olarak da bilinirler. Ülkemizde Akdeniz ve Ege bölgelerimizde yaygındır.;Güçlü çeneye sahiptirler ana besinleri; kabuklular, yumuşakçalar ve deniz yosunları. Ekonomik değeri yüksek, lezzetli bir balıktır.
Sinarit Balığı;Sparidae familyasından olan Sinarit’in bilimsel adı Dentex dentex’dir. Akdeniz’de yaygındır ancak Karadeniz, Marmara ve Ege balıkları arasında da yer alırlar.;Taşlı ve kumlu bölgelerde 200 metre derinliğe kadar yaşarlar. Ana besinleri kafadanbacaklılar ve yumuşakçalardır. Genellikle yalnız yaşarlar ancak üreme dönemlerinde küçük sürüler halinde görülmektedirler.;1 metre uzunluğa, 20 kg ağırlığa ulaşırlar. Olta avcılığı son derece zevkli, eti lezzetli ama az bulunan bir balıktır.
Tekir Balığı;Bilimsel adı Mullus surmuletus olan Tekir, Mullidae familyasından bir deniz balığıdır. Akdeniz, Karadeniz ve Ege denizi balık türleri arasındadır.;5 metrelik sığ sulardan 400 metre derinlikteki sulara kadar uzanan yaşam alanları vardır. Kaydedilmiş en büyük boyutları 40 cm ve 1 kg’dır ancak sularımızda yaygın olarak 25 cm civarında görülürler. Ticari değeri olan bir balıktır ve av balığı olarak da kullanılmaktadır.
Trakonya Balığı;Trakonya balığı halk arasında dragon balığı olarak da bilinmektedir. Trachinidae ailesinden olan balığın bilimsel adı Trachinus draco’dur.;Vücudunda zehirli dikenlere sahiptir ve dokunulduğunda toksik bir madde salgılar. Zehirli Ege balıkları arasındadır. Zehri kuvvetlidir, uzuv kaybı veya kalp krizine neden olabilmektedir.;1 metre ile 150 metre arasında kumlu, çakıllı alanlarda yaşamaktadır. Küçük balıklar, omurgasızlar ve kabuklular ana besinleridir. En fazla 55 cm boyuta ulaşabilirler ve genellikle 25 cm civarında görülürler. Ticari değer yoktur.
Trança;Ege balıkları arasında meşhurlaşmış türlerden biridir. Bölgede Çavuş, Antenli mercan, Altınkaş isimleri ile de bilinir. Bilimsel adı Pagrus caeruleostictus’dur ve mercan familyasından bir türdür.;Sığ ve sıcak sularda tek olarak yaşayan iri bir balıktır. Etçil bir balıktır ve kafadanbacaklılar, küçük balıklar ana besinleridir. Okyanuslara ve farklı denizlere sürekli göç eden balıklardandır.;Yetişkin boyutları 60-75 cm civarındadır ancak 1 metre üzerine de çıkabilmektedir. Ekonomik değeri yüksek, lezzetli bir balıktır.
Zurna Balığı;Zurna balığı (Scomberesox saurus), Scomberesocidae familyasından bir deniz balığıdır. Açık denizlerde yaşayan bu tür, Süveyş kanalının açılmasından sonra Akdeniz ve Ege denizlerinde görülmüştür.;En fazla 50 cm, ortalama 35 cm boyutlarındadır. Balık yavruları ve plankton ile beslenir. Avlanmadıkları için herhangi bir ticari değeri yoktur.

"; //Balıkların verisi

        //Satırları ayırıyoruz
        string[] satirlar = balikVerisi.Split(new[] { "\n" }, StringSplitOptions.RemoveEmptyEntries);

        //38 elemanlı bir Generic List oluşturup EgeDeniziB nesnelerimizi ekliyoruz (1.b)
        List<EgeDeniziB> Ege_Balıkları = new List<EgeDeniziB>(); //

        //38 balık nesnesini döngü ile ekliyoruz
        for (int i = 0; i <= 38; i++)
        {
            string[] parcalar = satirlar[i].Split(';'); // Satırdaki bilgileri ayırıyoruz

            //1. Balık Adı ve Diğer Adı 
            string balıkAdı = parcalar[0].Split('(')[0].Trim(); // İlk kısmı alıyoruz
            string diğerAdı = parcalar[0].Contains("(")
                ? parcalar[0].Substring(parcalar[0].IndexOf("(") + 1, parcalar[0].IndexOf(")") - parcalar[0].IndexOf("(") - 1).Trim() //Parantez içindeki adı alıyoruz
                : "Yok"; //Diğer adı yoksa "Yok" yazıyoruz

            //2. Boyut 
            string boyut = "";
            string[] boyutAnahtar = { "metre", "cm", "kg", "boyut" };

            //Sadece boyutla ilgili cümleleri alacak
            foreach (var paragraf in parcalar)
            {
                bool boyutCumu = false;
                foreach (var kelime in boyutAnahtar)
                {
                    if (paragraf.Contains(kelime))
                    {
                        boyutCumu = true;
                        break;
                    }
                }
                if (boyutCumu)
                {
                    boyut += paragraf.Trim() + " ";
                }
            }

            //3. Bilgi 
            string bilgi = "";
            if (parcalar.Length > 2)
            {
                string[] bilgiParcalar = string.Join(" ", parcalar, 1, parcalar.Length - 1).Trim().Split('.');

                bilgi = string.Join(". ", bilgiParcalar, 1, bilgiParcalar.Length - 1).Trim();
            }
            else
            {
                bilgi = parcalar.Length > 1 ? parcalar[1].Trim() : ""; // Eğer sadece 2 parça varsa, sadece boyut kısmı alınır
            }

            //4. Ortam
            List<string> ortam = new List<string>();
            string[] denizler = { "Ege", "Akdeniz", "Karadeniz", "Marmara" };
            foreach (var deniz in denizler)
            {
                if (bilgi.Contains(deniz) && !ortam.Contains(deniz))
                {
                    ortam.Add(deniz);
                }
            }

            //Nesneyi oluşturuyoruz
            EgeDeniziB balık = new EgeDeniziB(balıkAdı, diğerAdı, boyut, bilgi, ortam);
            //Balıkları listeye ekliyoruz
            Ege_Balıkları.Add(balık);

        }

        Ege_Balıkları.RemoveAt(0);  //Baştaki boş elemanı siliyoruz

        //38 balığı yazdırıyoruz
        Console.WriteLine("\n\nGeneric Listte bulunan balıklar\n\n");
        foreach (var balık in Ege_Balıkları)
        {
            Console.WriteLine(balık);
            Console.WriteLine("-------------------");
        }
        Console.WriteLine("\n\n\n*****************************************************************************************************************************************************************************************************************\n\n\n");

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        //4 elemanlı bir Generic List dizisi oluşturuyoruz (1.c)
        List<EgeDeniziB>[] gruplar = new List<EgeDeniziB>[4];

        for (int i = 0; i < 4; i++)
        {
            gruplar[i] = new List<EgeDeniziB>();
        }

        int balıkIndex = 0;

        //1. grup
        while (gruplar[0].Count < 10 && balıkIndex < Ege_Balıkları.Count)
        {
            gruplar[0].Add(Ege_Balıkları[balıkIndex]);
            balıkIndex++;
        }

        //2. grup
        while (gruplar[1].Count < 10 && balıkIndex < Ege_Balıkları.Count)
        {
            gruplar[1].Add(Ege_Balıkları[balıkIndex]);
            balıkIndex++;
        }

        //3. grup
        while (gruplar[2].Count < 10 && balıkIndex < Ege_Balıkları.Count)
        {
            gruplar[2].Add(Ege_Balıkları[balıkIndex]);
            balıkIndex++;
        }

        //4. grup
        while (gruplar[3].Count < 8 && balıkIndex < Ege_Balıkları.Count)
        {
            gruplar[3].Add(Ege_Balıkları[balıkIndex]);
            balıkIndex++;
        }

        //Grupları ekrana yazdırıyoruz
        Console.WriteLine("\n\nGruplara ayrılmış şekilde balıklar\n\n");
        for (int i = 0; i < gruplar.Length; i++)
        {
            Console.WriteLine($"Grup {i + 1}:");
            foreach (var balık in gruplar[i])
            {
                Console.WriteLine(balık);
                Console.WriteLine("-------------------");
            }
        }

        Console.WriteLine("\n\n\n*****************************************************************************************************************************************************************************************************************\n\n\n");


        //Gruptaki elemanları indisleri ile birlikte ve her bir grupta kaçar adet balığın diğer adı olduğunu yazdırıyoruz (1.d)
        Console.WriteLine("\n\nİndisleriyle birlikte gruptaki balıklar\n\n");
        for (int i = 0; i < gruplar.Length; i++)
        {
            Console.WriteLine($"Grup {i + 1}:");

            //Grup içindeki balıkları yazdırıyoruz
            int diğerAdıSayısı = 0;
            for (int j = 0; j < gruplar[i].Count; j++)
            {
                var balık = gruplar[i][j];
                Console.WriteLine($"  Balık {j + 1}: {balık.Balık_Adı}");
                if (balık.Diğer_Adı != "Yok")
                {
                    diğerAdıSayısı++;
                }
            }

            //Her grup için kaç balığın diğer adı olduğunu yazdırıyoruz
            Console.WriteLine($"  Grup {i + 1}'de {diğerAdıSayısı} balığın diğer adı var.");
            Console.WriteLine("-------------------");
        }
        Console.WriteLine("\n\n\n*****************************************************************************************************************************************************************************************************************\n\n\n");

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        // 2. Soru (YIĞIT ve KUYRUK)

        //Yığıt oluşturuluyor 
        StackX stack = new StackX(Ege_Balıkları.Count);

        //EgeDeniziB nesnelerini yığıta ekliyoruz
        foreach (var balık in Ege_Balıkları)
        {
            stack.Push(balık); //Yığıta ekliyoruz
        }

        //Yığıttaki elemanları çıkarıp bilgilerini yazdırıyoruz (2.a)
        Console.WriteLine("\n\nYığıttan çıkarılan balıklar (LIFO)\n\n");
        while (!stack.isEmpty())
        {
            var balık = stack.Pop(); //Yığıttan çıkarıyoruz
            Console.WriteLine(balık); //Balık bilgilerini ekrana yazdırıyoruz
            Console.WriteLine("-------------------");
        }
        Console.WriteLine("\n\n\n*****************************************************************************************************************************************************************************************************************\n\n\n");

        //////////////////////////////////////////////////////////////

        //Kuyruk oluşturuluyor
        QueueX queue = new QueueX(Ege_Balıkları.Count);

        //EgeDeniziB nesnelerini kuyruğa ekliyoruz
        foreach (var balık in Ege_Balıkları)
        {
            queue.Insert(balık); //Kuyruğa ekliyoruz
        }

        //Kuyruktaki elemanları çıkarıp bilgilerini yazdırıyoruz (2.b)
        Console.WriteLine("\n\nKuyruktan çıkarılan balıklar (FIFO)\n\n");
        while (!queue.isEmpty())
        {
            var balık = queue.Remove(); //Kuyruktan çıkarıyoruz
            Console.WriteLine(balık); //Balık bilgilerini ekrana yazdırıyoruz
            Console.WriteLine("-------------------");
        }
        Console.WriteLine("\n\n\n*****************************************************************************************************************************************************************************************************************\n\n\n");

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        // 3. Soru (ÖNCELİKLİ KUYRUK)

        //Öncelikli Kuyruk (Priority Queue) oluşturuluyor
        OncelikliKuyruk kuyruk = new OncelikliKuyruk();

        //Balıkları kuyruğa ekliyoruz
        foreach (var balık in Ege_Balıkları)
        {
            kuyruk.Ekle(balık);
        }

        //Kuyruktaki balıkları alfabetik olarak sırasıyla silip yazdırıyoruz
        Console.WriteLine("\n\nÖncelikli Kuyruktan çıkarılan balıklar\n\n");
        while (!kuyruk.isEmpty())
        {
            var balık = kuyruk.Sil(); //En öncelikli balığı siliyoruz
            Console.WriteLine(balık); //Balığın bilgilerini yazdırıyoruz
            Console.WriteLine("-------------------");
        }
        Console.ReadLine();
    }
}
