
Console.Write("Введите число: ");
double m = Convert.ToDouble(Console.ReadLine());

double o;
o = m % 2;
double f = Math.Round(o, 2);
double u;
u = m % 10;
double g = Math.Round(u, 2);

if (f == 0)
{
    Console.WriteLine($"Число чётное.");
}
else if (g == 7)
{
    Console.WriteLine($"Число оканчивается на 7.");
}