int[] n = new int[20];
int par = 0, impar = 0;
int maior50 = 0, menor7 = 0;

Console.WriteLine("Digite 20 números inteiros:");
for (int i = 0; i < 20; i++)
{
    n[i] = int.Parse(Console.ReadLine());
    if (n[i] % 2 == 0)
    {
        par++;
    }
    else
    {
        impar++;
    }
    if (n[i] > 50)
    {
        maior50++;
    }
    else if (n[i] < 7)
    {
        menor7++;
    }
}
Console.WriteLine("Quantidade de números pares: " + par);
Console.WriteLine("Quantidade de números ímpares: " + impar);
Console.WriteLine("Quantidade de números maiores que 50: " + maior50);
Console.WriteLine("Quantidade de números menores que 7: " + menor7);