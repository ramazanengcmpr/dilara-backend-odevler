Console.WriteLine("Sayı Tahmin Oyunu");

while (true)
{
    Console.WriteLine("1. Kolay (1–50, 10 hak)");
    Console.WriteLine("2. Normal (1–100, 7 hak)");
    Console.WriteLine("3. Zor (1–1000, 10 hak)");
    Console.Write("Zorluk seç (1/2/3): ");

    string? secim = Console.ReadLine()?.Trim();
    if (secim is null)
        return;

    (int ustSinir, int toplamHak) = secim switch
    {
        "1" => (50, 10),
        "2" => (100, 7),
        "3" => (1000, 10),
        _ => (0, 0)
    };

    if (toplamHak == 0)
    {
        Console.WriteLine("Lütfen 1, 2 veya 3 gir.");
        continue;
    }

    int tutulanSayi = Random.Shared.Next(1, ustSinir + 1);
    int kalanHak = toplamHak;
    Console.WriteLine($"1 ile {ustSinir} arasında bir sayı tuttum. {toplamHak} hakkın var.");

    while (kalanHak > 0)
    {
        Console.Write("Tahminin: ");
        string? girdi = Console.ReadLine();
        if (girdi is null)
            return;

        if (!int.TryParse(girdi, out int tahmin) || tahmin < 1 || tahmin > ustSinir)
        {
            Console.WriteLine($"1 ile {ustSinir} arasında bir tam sayı gir. Kalan hakkın: {kalanHak}");
            continue;
        }

        kalanHak--;
        if (tahmin == tutulanSayi)
        {
            Console.WriteLine($"Tebrikler! {toplamHak - kalanHak}. denemede bildin.");
            break;
        }

        Console.WriteLine(tahmin < tutulanSayi ? "Daha büyük" : "Daha küçük");
        Console.WriteLine($"Kalan hakkın: {kalanHak}");
        if (kalanHak == 0)
            Console.WriteLine($"Hakkın bitti. Tutulan sayı: {tutulanSayi}");
    }

    while (true)
    {
        Console.WriteLine("Tekrar oynamak ister misin? (e/h)");
        string? cevap = Console.ReadLine()?.Trim().ToLowerInvariant();
        if (cevap is null or "h")
            return;
        if (cevap == "e")
            break;

        Console.WriteLine("Lütfen e veya h yaz.");
    }
}
