int[] n1;
int[] n2;
int[] soma;
n1 = new int[10];
n2 = new int[10];
soma = new int[10];
Console.WriteLine("Digite os números do primeiro vetor:");
for (int i = 0; i < 10; i++)
{
    n1[i] = int.Parse(Console.ReadLine());
}
Console.WriteLine("Digite os números do segundo vetor:");
for (int i = 0; i < 10; i++)
{
    n2[i] = int.Parse(Console.ReadLine());
}
Console.WriteLine("A soma dos vetores de mesmo índice é:");
for (int i = 0; i < 10; i++)
{
    soma[i] = n1[i] + n2[i];
    Console.WriteLine(soma[i]);
}
