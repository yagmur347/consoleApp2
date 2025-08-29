// class program2cle
// {
//     static void Main() {
        
//         Console.WriteLine("=====HESAP MAKİNESİ=====");
//         Console.WriteLine("Toplama için: +");
//         Console.WriteLine("Çıkarma için: -");
//         Console.WriteLine("Çarpma için: *");
//         Console.WriteLine("Bölme için: /");

//         Console.Write("Seçiminiz");
//         string secim = Console.ReadLine();

//         Console.Write("1. Sayıyı Giriniz:  ");
//         int sayi1 = Convert.ToInt32(Console.ReadLine());


//         Console.Write("2. Sayıyı Giriniz:  ");
//         int sayi2 = Convert.ToInt32(Console.ReadLine());
         
//          int sonuc  = 0;

//         switch (secim)
//         {
//             case "+":
//              sonuc = sayi1 + sayi2;
//              Console.WriteLine("Sonuç: " + sonuc);
//              break;
            
//             case "-":
//             sonuc = sayi1 - sayi2;
//             Console.WriteLine("Sonuç: " + sonuc);
//             break;

//             case "*":
//             sonuc = sayi1 * sayi2;
//             Console.WriteLine("Sonuç: " + sonuc);
//             break;

//             case "/":
//             if (sayi2 != 0)
//             {
//                 sonuc = sayi1 / sayi2;
//                 Console.WriteLine("Sonuç: " + sonuc);
//             }
//             else
//             {
//                 Console.WriteLine("Hata: 0'a bölme yapılamaz!");
//             }
//             sonuc = sayi1 / sayi2;
//             Console.WriteLine("Sonuç: " + sonuc);
//             break;



//             default:
//             Console.WriteLine("Geçersiz Seçim!");
//             break;
//         }

//     }
// }