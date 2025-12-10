// Task5
int CountNum(int n)
{ 
    if (n < 10) return 1;
    else
    {
        return 1 + CountNum(n / 10);
    }
}
int n;
n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(CountNum(n));