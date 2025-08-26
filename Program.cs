namespace SQRT_Kullanimi_ile_Karakoku_Bulma
{
    internal class Program
    {
        static void Main(string[] args)
        {   // Kakarakü bulma için bir program yazalım.

            Console.Write("Bir sayi Giriniz: ");
            int sayi = Convert.ToInt32(Console.ReadLine());

            double sonuc = Math.Sqrt(sayi);

            Console.Write($"Girdiğiniz sayının karekökü: {sonuc}");
            Console.Read();

        }
    }
}
