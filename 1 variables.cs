// C# dilində variable (dəyişən) yaratmaq üçün əsas qayda belədir:     [tip] [dəyişən_adı] = [dəyər];

// Variable nədir?

// Variable (dəyişən) – proqramın işləmə prosesində məlumatı (data) yadda saxlamaq üçün istifadə olunan adlandırılmış yaddaş sahəsidir.
// Sadə dillə desək: dəyişən – proqramda məlumatı qoyduğumuz bir qutu kimidir.



// 1. Tam Ədədlər (Integer Types)
byte myByte     = 255;                  // 0 → 255 (8-bit, unsigned)
sbyte mySByte   = -128;                 // -128 → 127 (8-bit, signed)

short myShort   = -32000;               // -32,768 → 32,767 (16-bit)
ushort myUShort = 65000;                // 0 → 65,535 (16-bit, unsigned)

int myInt       = 2147483647;           // -2,147,483,648 → 2,147,483,647 (32-bit)
uint myUInt     = 4294967295;           // 0 → 4,294,967,295 (32-bit, unsigned)

long myLong     = -9223372036854775808; // -9e18 → 9e18 (64-bit)
ulong myULong   = 18446744073709551615; // 0 → 18e18 (64-bit, unsigned)






// 2. Ondalıq Ədədlər (Floating-Point Types)
float myFloat     = 3.14f;              // 32-bit onluq kəsr (təxmini dəyər)
double myDouble   = 19.99;              // 64-bit onluq kəsr (təxmini dəyər)
decimal myDecimal = 1000.50m;           // 128-bit yüksək dəqiqlik (maliyyə üçün ideal)






// 3. Məntiqi və Simvol Tipləri
bool isActive = true;                   // Məntiqi (true / false)
char grade    = 'A';                    // Tək simvol (16-bit Unicode)






// 4. Mətn və Obyekt
string name     = "My Lord";            // Mətn (dəyişməz)
object anything = 123;                  // Ən ümumi tip (hər şey saxlaya bilər)







// 5. Nullable Types (null qəbul edənlər)
int?    optionalAge      = null;        // Null ola bilən int
double? optionalPrice    = 99.9;        // Null ola bilən double










// 6. Sual: “Bütün tiplərin qarşısında ? yazmaq olar?”

// Cavab: Value types (yəni int, double, bool, char, struct və s.) üçün mümkündür. Çünki 
// C#-da Value type (məsələn int, double, bool və s.) normalda null ola bilmir.  Ancaq bəzən 
// istəyirik ki, dəyişənin dəyəri olmaya da bilər. Bunun üçün ? işarəsi əlavə edilir.
int? number = null;     
double? price = null;   
bool? isAdmin = null;   
char? grade = null;     


// Reference types (yəni string, object, class, array və s.) onsuz da null ola bilir. Ona görə ? yazmağa ehtiyac yoxdur.
string name = null;     // normal işləyir
object obj = null;      // normal işləyir

// Ancaq, C# 8.0-dan sonra "nullable reference types" anlayışı gəlib. Onu aktivləşdirəndə string? yazmaqla kompilyatora 
// bildirirsən ki, bu string null ola bilər, yoxsa olmamalıdır. Bu artıq null-safety üçün əlavə qoruma mexanizmidir.


