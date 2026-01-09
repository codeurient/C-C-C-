// 1. var açar sözü ilə də variable yaradılır və əgər tip aydındırsa, var açar sözü istifadə etdikdə C# avtomatik tip təyin edə bilir. 
// Məhdudiyyət: Tip sonradan dəyişmir.

var city = "Baku";   // city → string
var count = 100;     // count → int

// Sonradan tip dəyişmək olmaz
// age = "text"; ❌ xəta (çünki artıq x int-dir)























// 2. dynamic - Tip runtime zamanı müəyyənləşdirilir (yəni proqram işlədiyi an). 
// Fərqi: Tip dəyişə bilir, ancaq təhlükəlidir.

dynamic variable = 42;   
Console.WriteLine(variable); // int kimi işləyir

variable = "Hello";         
Console.WriteLine(variable); // indi string oldu



// Runtime nədir?
// Compile-time → kod yazılıb compiler tərəfindən yoxlanılır və proqram faylı yaranır.
// Runtime      → Proqram işləyən vaxt (exe açılır, kod icra olunur). Səhvləri ancaq proqram 
//                işləyərkən görə bilərik. Bu isə risklidir.


// Compile-time nədir?
//      - Compile-time, proqramın yazdığın kodunun "tərcümə olunduğu" və ya "yığıldığı" (build edildiyi) zamandır. 
//        Yəni, sən C# kodunu yazırsan, sonra bu kod kompilyator tərəfindən yoxlanılır və maşının başa düşəcəyi bir 
//        formaya (məsələn, .exe faylına) çevrilir. Bu proses zamanı kompilyator kodunda səhvləri (sintaksis səhvləri, 
//        yanlış yazılmış dəyişənlər və s.) tapır və sənə xəbərdarlıq edir.

// Real həyat misalı: 
//      - Təsəvvür et ki, sən bir tort bişirmək istəyirsən. Compile-time, tortun reseptini hazırladığın 
//        və bütün inqrediyentləri (un, şəkər, yumurta və s.) düzgün qaydada yığdığın vaxtdır. Əgər reseptdə səhv etsən 
//        (məsələn, şəkər əvəzinə duz yazsan), sobaya qoymadan əvvəl bu səhvi tapırsan. Bu səhv compile-time səhvidir, çünki 
//        tort hələ bişməyib, amma sən artıq səhvi görmüsən.


// Runtime nədir?
//      - Runtime, proqramın artıq işə salındığı və icra olunduğu zamandır. Yəni, .exe faylı işə düşür və kod sətir-sətir çalışır. 
//        Bu zaman proqram istifadəçidən daxil olan məlumatlarla işləyir, hesablamalar aparır və nəticələr göstərir. Lakin bəzən bu 
//        mərhələdə gözlənilməz səhvlər (məsələn, sıfıra bölmə, yaddaşın dolması və ya yanlış istifadəçi daxiletməsi) baş verə bilər. 

// Bunlar runtime səhvləridir.
//      - Real həyat misalı: İndi tortu sobaya qoymusan və bişirirsən. Amma bişən zaman sobanın istiliyi çox yüksək olub və tort yanıb. 
//        Yaxud, kimsə tortdan bir dilim kəsərkən səhvən bıçağı əlinə vurub. Bu səhvlər runtime səhvləridir, çünki resept (kod) artıq 
//        düzgün idi, amma işləyən zaman (proqram icra olunarkən) problem çıxdı.





// Fərqlər sadə formada:

// Compile-time:
//      - Kod yazıldıqdan sonra yoxlanılır.
//      - Proqram hələ işə düşməyib.
//      - Səhvlər kodun yazılmasında olan problemlərdir (sintaksis səhvləri, yanlış dəyişən adları və s.).
//      - Misal: int x = "salam"; yazsan, kompilyator bunu dərhal səhv kimi göstərəcək, çünki string-i int-ə mənimsətmək olmaz.


// Runtime:
//      - Proqram işə düşəndən sonra baş verir.
//      - Səhvlər proqram işləyərkən ortaya çıxır (məsələn, istifadəçi səhv daxil etdi, yaxud resurslar çatışmadı).
//      - Misal: İstifadəçi bir ədəd daxil etməli olduğu halda “abc” yazsa, proqram çalışarkən xəta verəcək.





















// 3. const - Sabit dəyər (dəyişdirilə bilməz) 
// Xüsusiyyət: Dəyəri, compile-time zamanı təyin etməlisən, dəyişdirilə bilməz.
// Misal: const adətən matematik sabitlər və dəyişməyən konfiqurasiyalar üçün istifadə olunur.
const double PI = 3.14;
const int year = 2025; 



// C#-da const yalnız compile-time da məlum olan sabitlərdə işləyir. 
// İcazə verilənlər: 
//      - əsas (primitive) tip sabitləri: bool, byte, sbyte, short, ushort, int, uint, long, ulong, char, float, double, decimal string
//      - enum dəyərləri (hələki buna fikir vermək lazım deyil).
//      - null (hələki buna fikir vermək lazım deyil).






















































// 4. readonly - Yalnız konstruktor zamanı təyin oluna bilər. 

readonly int year = 2025;     // ❌ class-dan kənarda işləməyəcək


// C#-da readonly sadəcə `class`, `struct` və ya `record`-un field-lərinə aid olur. Yəni əslində yuxarıdakı kimi bir kod yaza bilməzsən.




// ✅ Düzgün istifadəsi
class Example
{
    public readonly int year = 2025; // burda olar
}



// və ya constructor-da dəyər verməklə:
class Example
{
    public readonly int year;
    public Example()
    {
        year = 2025;
    }
}




























// Müqayisə cədvəli

// | Xüsusiyyət                 | `const`                                                      | `readonly`                                      | `static readonly`                                    |
// | -------------------------- | -----------------------------------------------------------  | ----------------------------------------------- | ---------------------------------------------------  |
// | Harada elan edilə bilər?   | Class/struct içində və ya global səviyyədə                   | Yalniz class/struct içində                      | Yalnız class/struct içində                           |
// | Dəyər nə vaxt verilir?     | Compile time (kod yazılarkən sabitdir)                       | Runtime (obyekt yaradilarkən)                   | Runtime (class ilk dəfə yüklənəndə)                  |
// | Dəyər dəyişdirilə bilərmi? | ❌ Heç vaxt                                                  | ✅ Yalniz constructor-da və ya elan edilərkən    | ✅ Yalnız static constructor-da və ya elan edilərkən |
// | Obyektdən asilidirmi?      | ❌ Obyektdən asılı deyil                                     | ✅ Obyektə aiddir (hər obyekt üçün ayrıca dəyər) | ❌ Class-a aiddir (bütün obyektlərdə eyni dəyər)     |
// | Tipi necə olmalidirmi?     | Yalniz primitive və ya string (nümunə: int, double, string)  | İstənilən tip (obyekt ola bilər)                | İstənilən tip (obyekt ola bilər)                     |
