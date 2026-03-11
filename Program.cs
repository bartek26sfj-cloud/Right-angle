// See https://aka.ms/new-console-template for more information

int n = 5;

for (int row = 1; row <= n; row++)
{
    for (int star = 1; star <= row; star++)
    {
        Console.Write("*");
    }

    Console.WriteLine();
}

