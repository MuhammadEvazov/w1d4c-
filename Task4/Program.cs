// Task4
string SepNum(int n)
{
    if (n < 10) return n.ToString();
    else
    {
        return SepNum(n / 10) + " " + SepNum(n % 10);
    }
}
int n;
n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(SepNum(n));