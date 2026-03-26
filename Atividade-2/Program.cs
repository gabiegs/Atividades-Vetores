int[] n;
n = new int[15];

for (int i = 0; i <15; i++)
{
    Console.Write("Digite um número: ");
    n[i] = int.Parse(Console.ReadLine());
}
Console.WriteLine("Números positivos: ");
for  (int i = 0;i < 15; i++)
{
    if (n[i] > 0 )
    {
        Console.WriteLine(n[i]);
    }
}
