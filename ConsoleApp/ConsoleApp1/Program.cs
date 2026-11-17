//1)E-mail ünvanının yoxlanılması. İstifadəçidən e-mail ünvanı daxil etməsini istəyin. Ünvanın @ simvolunu ehtiva etdiyini və .com ilə bitdiyini yoxlayın.
#region

//Console.Write("E-mail unvanini daxil edin: ");
//string email = Console.ReadLine();

//if (email.Contains("@") && email.EndsWith(".com"))
//{
//    Console.WriteLine("E-mail unvani duzgundur");
//}
//else
//{
//    Console.WriteLine("E-mail unvani duzgun deyil");
//}

#endregion

//2)Cümlədə müəyyən sözün dəyişdirilməsi. İstifadəçidən cümlə və dəyişdiriləcək söz daxil etməsini istəyin. Həmin sözün bütün uyğun hissələrini başqa sözlə əvəz edin.
#region

//Console.Write("Cumleni daxil edin: ");
//string sentence = Console.ReadLine();
//Console.Write("Deyisdirilecek sozu daxil edin: ");
//string oldWord = Console.ReadLine();
//Console.Write("Yeni sozu daxil edin: ");
//string newWord = Console.ReadLine();

//string result = sentence.Replace(oldWord, newWord);
//Console.WriteLine($"Yeni cumle: {result}");

#endregion

//3)İstifadəçi adının yaradılması. İstifadəçidən ad və soyad daxil etməsini istəyin. Adın ilk 3 hərfini və soyadın ilk 3 hərfini birləşdirərək kiçik hərflərlə username yaradın. Hər iki hissənin ən azı 3 simvoldan ibarət olduğunu yoxlayın.
#region

//Console.Write("Adi daxil edin: ");
//string name = Console.ReadLine().Trim();
//Console.Write("Soyadi daxil edin: ");
//string surname = Console.ReadLine().Trim();

//if (name.Length < 3 || surname.Length < 3)
//{
//    Console.WriteLine("Ad ve soyad en azi 3 simvoldan ibaret olmalidir");
//}
//else
//{
//    string username = (name.Substring(0, 3) + surname.Substring(0, 3)).ToLower();
//    Console.WriteLine($"Username: {username}");
//}

#endregion

//4)Massivdə təkrarlanan ədədləri müəyyən edin. Massivdə birdən çox rast gəlinən ədədləri tapın. Hər təkrarlanan ədəd nəticədə yalnız bir dəfə göstərilməlidir. Massiv: { 3, 7, 3, 9, 7, 5, 3 }
#region

//int[] arr = { 3, 7, 3, 9, 7, 5, 3 };
//Console.Write("Tekrarlanan ededler: ");

//for (int i = 0; i < arr.Length; i++)
//{
//    bool evvelGorulub = false;
//    for (int j = 0; j < i; j++)
//    {
//        if (arr[j] == arr[i])
//        {
//            evvelGorulub = true;
//            break;
//        }
//    }

//    if (evvelGorulub)
//    {
//        continue;
//    }

//    int say = 0;
//    for (int k = 0; k < arr.Length; k++)
//    {
//        if (arr[k] == arr[i])
//        {
//            say++;
//        }
//    }

//    if (say > 1)
//    {
//        Console.Write(arr[i] + " ");
//    }
//}

#endregion

//5)Massivdə mənfi ədədləri sıfırlayın. Massivdəki bütün mənfi ədədləri 0 ilə əvəz edin və yenilənmiş massivi ekrana çıxarın. Massiv: { 5, -3, 8, -1, 12, -7 }
#region

//int[] arr = { 5, -3, 8, -1, 12, -7 };

//for (int i = 0; i < arr.Length; i++)
//{
//    if (arr[i] < 0)
//    {
//        arr[i] = 0;
//    }
//}

//Console.WriteLine("Yenilenmis massiv: " + string.Join(", ", arr));

#endregion

//6)Mətnin palindrom olub-olmadığını yoxlayın. İstifadəçidən bir mətn daxil etməsini istəyin. Mətnin soldan sağa və sağdan sola eyni oxunub-oxunmadığını müəyyən edin. Böyük və kiçik hərfləri nəzərə almayın. Nümunə: "Level"
#region

//Console.Write("Metni daxil edin: ");
//string text = Console.ReadLine().ToLower();
//string ters = "";

//for (int i = text.Length - 1; i >= 0; i--)
//{
//    ters = ters + text[i];
//}

//if (text == ters)
//{
//    Console.WriteLine("Metn palindromdur");
//}
//else
//{
//    Console.WriteLine("Metn palindrom deyil");
//}

#endregion

//7)İki massivin eyni olub-olmadığını yoxlayın. Massivlərin element sayını və elementlərin ardıcıllığını müqayisə edin. Massiv 1: { 2, 4, 6, 8 } Massiv 2: { 2, 4, 6, 8 }
#region

//int[] arr1 = { 2, 4, 6, 8 };
//int[] arr2 = { 2, 4, 6, 8 };
//bool eyni = true;

//if (arr1.Length != arr2.Length)
//{
//    eyni = false;
//}
//else
//{
//    for (int i = 0; i < arr1.Length; i++)
//    {
//        if (arr1[i] != arr2[i])
//        {
//            eyni = false;
//            break;
//        }
//    }
//}

//if (eyni)
//{
//    Console.WriteLine("Massivler eynidir");
//}
//else
//{
//    Console.WriteLine("Massivler eyni deyil");
//}

#endregion

//8)Massivdəki müsbət və mənfi ədədləri ayırın. Müsbət ədədləri bir massivə, mənfi ədədləri başqa massivə yerləşdirin. Sıfır heç birinə daxil edilməməlidir. Massiv: { -4, 8, -2, 15, 0, -7, 3 }
#region

//int[] arr = { -4, 8, -2, 15, 0, -7, 3 };
//int musbetSay = 0;
//int menfiSay = 0;

//for (int i = 0; i < arr.Length; i++)
//{
//    if (arr[i] > 0)
//    {
//        musbetSay++;
//    }
//    else if (arr[i] < 0)
//    {
//        menfiSay++;
//    }
//}

//int[] musbetler = new int[musbetSay];
//int[] menfiler = new int[menfiSay];
//int m = 0;
//int n = 0;

//for (int i = 0; i < arr.Length; i++)
//{
//    if (arr[i] > 0)
//    {
//        musbetler[m] = arr[i];
//        m++;
//    }
//    else if (arr[i] < 0)
//    {
//        menfiler[n] = arr[i];
//        n++;
//    }
//}

//Console.WriteLine("Musbet ededler: " + string.Join(", ", musbetler));
//Console.WriteLine("Menfi ededler: " + string.Join(", ", menfiler));

#endregion

//9)Massivdə bütün elementlərin şərtə uyğunluğunu yoxlayın. Bütün elementlərin müsbət olub-olmadığını yoxlayın. Əlavə olaraq massivdə ən azı bir cüt ədədin olub-olmadığını müəyyən edin. Massiv: { 3, 7, 12, 5, 9 }
#region

//int[] arr = { 3, 7, 12, 5, 9 };
//bool hamisiMusbet = true;
//bool cutVar = false;

//for (int i = 0; i < arr.Length; i++)
//{
//    if (arr[i] <= 0)
//    {
//        hamisiMusbet = false;
//    }
//    if (arr[i] % 2 == 0)
//    {
//        cutVar = true;
//    }
//}

//if (hamisiMusbet)
//{
//    Console.WriteLine("Butun elementler musbetdir");
//}
//else
//{
//    Console.WriteLine("Butun elementler musbet deyil");
//}

//if (cutVar)
//{
//    Console.WriteLine("Massivde en azi bir cut eded var");
//}
//else
//{
//    Console.WriteLine("Massivde cut eded yoxdur");
//}

#endregion