
void PrintNumbers(int n)
{
    if (n == 0)
    {
        return;
    }

    Console.Write(n + " ");
    PrintNumbers(n - 1);
}

PrintNumbers(Convert.ToInt32(Console.ReadLine()));