// Task3
int SumNatNum(int n)
{
    if (n <= 1) return 1;
    else
    {
        return n + SumNatNum(n - 1);
    }
}
int n;
n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(SumNatNum(n));