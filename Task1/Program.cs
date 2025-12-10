// Task1
string NaturalNumber(int n)
{
    if (n <= 1) return "1";
    else
    {
        return NaturalNumber(n - 1) +  " " + n;
    }
}
int n;
n = Convert.ToInt32(Console.ReadLine());
Console.WriteLine(NaturalNumber(n));