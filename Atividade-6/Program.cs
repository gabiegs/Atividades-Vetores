double[] s = new double[10];

for (int i = 0; i < s.Length; i++)
{
    Console.WriteLine($"Salário {i + 1}:");
    s[i] = double.Parse(Console.ReadLine());
}
for (int i = 0; i < s.Length; i++)
{
    s[i] = s[i] + (s[i] * 0.05);
    Console.WriteLine($"Salário {i + 1} com reajuste: {s[i]}");
}