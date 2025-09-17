int herohp = 100;
int villainhp = 100;

string HeroName;
Console.WriteLine("What is your name?");
HeroName = Console.ReadLine();

string villainname;
Console.WriteLine("What's the name of the opponent?");
villainname = Console.ReadLine();

while (herohp > 0 && villainhp > 0)
{
    Console.WriteLine("-----===== Ny Runda =====-----");
    Console.WriteLine($"{HeroName}: {herohp}  {villainname}: {villainhp}");

    int HeroDamage = Random.Shared.Next(20);
    villainhp -= HeroDamage;
    villainhp = Math.Max(0, villainhp);
    Console.WriteLine($"{HeroName} gör {HeroDamage} skada på {villainname}");

    int VillainDamage = Random.Shared.Next(20);
    herohp -= VillainDamage;
    herohp = Math.Max(0, herohp);
    Console.WriteLine($"{villainname} gör {VillainDamage} skada på {HeroName}");

    Console.WriteLine("Tryck på en valfri knapp för att forsätta");
    Console.ReadKey();
}

Console.WriteLine("-----===== Striden är slut =====-----");

if (herohp == 0 & villainhp == 0)
{
    Console.WriteLine("OAVGJORT");
}
else if (herohp == 0)
{
    Console.WriteLine($"{villainname} slog {HeroName}");
}
else
{
    Console.WriteLine($"{HeroName} slog {villainname}");
}

Console.WriteLine("Tryck på valfri knapp för att sluta");
Console.ReadKey();