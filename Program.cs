int[] v = new int[10];
int soma = 0;

for (int i = 0; i < 10; i++)
{
    Console.Write("Digite um  número: ");
    v[i] = int.Parse(Console.ReadLine());
    soma += v[i];
}
Console.WriteLine("A soma dos números é: " + soma);
