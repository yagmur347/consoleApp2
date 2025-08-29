// class Program
// {
//     static void Main(string[]args)
//     {
//         double usdToTry = 41.03;
//         double eurToTry = 47.63;

//         Console.WriteLine("DÖVİZ ÇEVİRİCİ");
//         Console.WriteLine("1 - USD -> TRY");
//         Console.WriteLine("2 - EUR -> TRY");
//         Console.WriteLine("3 - TRY -> USD");
//         Console.WriteLine("4 - TRY -> EUR");

//         Console.Write("Seçiminizi yapın: ");
//         int secim = Convert.ToInt32(Console.ReadLine());

//         Console.Write("Miktarı girin: ");
//         double miktar = Convert.ToDouble(Console.ReadLine());

//         double sonuc = 0;

//         if (secim == 1)
//         {
//             sonuc = miktar * usdToTry;
//             Console.WriteLine($"{miktar} USD = {sonuc} TL");
//         }
//         else if (secim == 2)
//         {
//             sonuc = miktar * eurToTry;
//             Console.WriteLine($"{miktar} EUR = {sonuc} TL");
//         }
//         else if (secim == 3)
//         {
//             sonuc = miktar * usdToTry;
//             Console.WriteLine($"{miktar} TL = {sonuc:F2} USD");
//         }
//         else if (secim == 4)
//         {
//             sonuc = miktar * eurToTry;
//             Console.WriteLine($"{miktar} TL = {sonuc:F2} TL");
//         }
//         else
//         {
//             Console.WriteLine("❌ Geçersiz seçim!");
//         }
//     }
// }