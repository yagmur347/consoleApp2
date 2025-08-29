// using System;

// class Program
// {
//     static void Main(string[] args)
//     {
//         Random random = new Random();
//         int secretNumber = random.Next(1, 101);
//         int guess = 0;
//         int attempts = 0;

//         Console.WriteLine(" Sayı Tahmin Oyununa Hoşgeldin!");
//         Console.WriteLine("1 ile 100 arasında bir sayı tuttum. Hadi tahmin et!");

//         while (guess != secretNumber)
//         {
//             Console.Write("Tahminini gir: ");
//             guess = Convert.ToInt32(Console.ReadLine());
//             attempts++;

//             if (guess < secretNumber)
//             {
//                 Console.WriteLine("Daha büyük bir sayı dene.");
//             }
//             else if (guess > secretNumber)
//             {
//                 Console.WriteLine("Daha küçük bir sayı dene.");
//             }
//             else
//             {
//                 Console.WriteLine($"🎉 Tebrikler! {attempts} denemede bildin. Sayı: {secretNumber}");
//             }
//         }

//         Console.WriteLine("Oyun bitti, tekrar görüşürüz! 👋");
//     }
// }
