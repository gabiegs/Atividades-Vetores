int[] v = new int[10];
int[] v2 = new int[10];
for (int i = 0; i < 10; i++)
{
    v[i] = int.Parse(Console.ReadLine());
}
for (int i = 0; i < 10; i++)
{
    v2[i] = v[9 - i];
}
for (int i = 0; i < 10; i++)
{
    Console.WriteLine(v2[i]);
}