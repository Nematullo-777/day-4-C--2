
int CountDigits(int n)
{
    if (n < 10)
    {
        return 1;
    }
    return 1 + CountDigits(n / 10);
}
Console.WriteLine(CountDigits(Convert.ToInt32(Console.ReadLine())));