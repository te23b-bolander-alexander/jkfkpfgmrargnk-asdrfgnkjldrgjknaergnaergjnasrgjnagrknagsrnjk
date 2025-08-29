int p1Hp = 100;
int p2Hp = 100;
int p1dmg; 
int p2dmg; 
Console.WriteLine("Vad heter du?");
string p1Name = Console.ReadLine();
Console.WriteLine("This is my grandson ... erm what is his name again?");
string p2Name = Console.ReadLine();


Console.ReadLine();

while (p1Hp > 0 && p2Hp > 0)
{
    Console.WriteLine($"{p1Name}: {p1Hp}");
    Console.WriteLine($"{p2Name}: {p2Hp}");
    p1dmg = Random.Shared.Next(10, 25);
    p2dmg = Random.Shared.Next(10, 25);
    p1Hp -= p1dmg;
    p2Hp -= p2dmg;
    Console.WriteLine($"{p1Name} did {p1dmg} Damage");
    Console.WriteLine($"{p2Name} did {p2dmg} Damage");
    Console.ReadLine();


}
if (p1Hp > 0)
{
    Console.WriteLine($"{p1Name} vann!");
}
else if (p1Hp <= 0 && p2Hp <= 0)
{
    Console.WriteLine("OAVGJORT");
}
else
{
    Console.WriteLine($"{p2Name} vann!");
}

Console.ReadLine();