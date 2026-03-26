int[] n;
n = new int[8];

for (int i = 0; i < 8; i++)
{
    Console.Write("Digite um número: ");
    n[i] = int.Parse(Console.ReadLine());
}
Console.Write("Qual número você deseja verificar a posição? ");
int p = int.Parse(Console.ReadLine());
for (int i = 0; i < 8; i++)
{
    if (n[i] == p)
    {
        Console.WriteLine($"O número {p} está na posição {i} do vetor.");
    }
    else
    {
        Console.WriteLine("O número não se encontra no vetor.");
    }
}