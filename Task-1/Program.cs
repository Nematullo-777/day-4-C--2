
void PrintNumbers(int n)
{
    if (n == 0)
    {
        return;
    }

    PrintNumbers(n - 1);
    Console.Write(n + " ");
}

PrintNumbers(Convert.ToInt32(Console.ReadLine()));