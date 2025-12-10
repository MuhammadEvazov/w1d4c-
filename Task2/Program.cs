// Task2
string NaturalNumber(int n)
{
    if (n <= 1) return "1";
    else
    {
        return n + " " + NaturalNumber(n - 1);
    }
}
int n;
n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(NaturalNumber(n));