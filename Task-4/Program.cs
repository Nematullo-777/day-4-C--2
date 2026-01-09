
void PrintDigits(int n)
{
    if (n < 10)
    {
        Console.Write(n + " ");
        return;
    }

    PrintDigits(n / 10);
    Console.Write((n % 10) + " ");
}
PrintDigits(Convert.ToInt32(Console.ReadLine()));