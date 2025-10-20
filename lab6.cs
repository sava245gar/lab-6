Console.WriteLine("Введите кол-во элементов");
int n = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[n];
int c = 0;
for (int i = 0; i < n; i++)
{
    Console.WriteLine($"введите {i + 1} элемент");
    arr[i] = Convert.ToInt32(Console.ReadLine());
    if (arr [i] != 0)
    {
        c++;
    }
}
int[] arr1 = new int[c];
int a = 0;
foreach (int i  in arr)
{
    if (i != 0)
    {
        arr1[a] = i; 
        a++;
    }
}
foreach (int i in arr1)
{
    Console.WriteLine(i);
}