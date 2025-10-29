//    int[] numbers;
//    int[] nums = new int[4];
//    int[] nums2 = new int[4] { 1, 2, 3, 5 };
//    int[] nums3 = new int[] { 1, 2, 3, 5 };
//    int[] nums4 = new[] { 1, 2, 3, 5 };
//    int[] nums5 = { 1, 2, 3, 5 };
//    int[] nums6 = [1, 2, 3, 5];

//int[] numbers = [1, 2, 3, 5];
//Console.WriteLine(numbers[3]); 
//var n = numbers[1]; 
//Console.WriteLine(n); 
//numbers[1] = 505;
//Console.WriteLine(numbers[1]);
//int[] numbers = [1, 2, 3, 5];
//Console.WriteLine(numbers[6]); 
//int[] numbers = [1, 2, 3, 5];
//Console.WriteLine(numbers.Length); 
//Console.WriteLine(numbers[numbers.Length - 1]); 
//Console.WriteLine(numbers[numbers.Length - 2]); 
//Console.WriteLine(numbers[numbers.Length - 3]); 
//Console.WriteLine(numbers[^1]);
//Console.WriteLine(numbers[^2]);
//Console.WriteLine(numbers[^3]);
//int[] numbers = [1, 2, 3, 5];
//foreach(int i in  numbers)
//{
//    Console.WriteLine(i);
//}
//for (int i = 0; i < numbers.Length; i++)
//{
//    Console.WriteLine(numbers[i]);
//}
//for (int i = 0; i < numbers.Length; i++)
//{
//    numbers[i] = numbers[i] * 2;
//    Console.WriteLine(numbers[i]);
//}
//int[] numbers = [1, 2, 3, 5];
//int i = 0;
//while (i < numbers.Length)
//{
//    Console.WriteLine(numbers[i]);
//    i++;
//}
//int[] nums1 = [0, 1, 2, 3, 4, 5];
//int[,] nums2 = { { 0, 1, 2}, { 3, 4, 5 } };
//object[] student = ["Ivan", "Igor", 4, 4.6, 'c'];
//student[4] = 4;
//dynamic[] student2 = ["Ivan", "Igor", 4, 4.6, 'c'];
//student2[4] = 4;
//Console.WriteLine(student[4].GetType());
//Console.WriteLine(student2[4].GetType());
//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
//45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int result = 0;
//foreach (var number in numbers)
//{
//    if(number > 0)
//        result++;
//}
//Console.WriteLine($"Число эл > 0: {result}");
//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
//45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int result = 0;
//for (int i = 0; i < numbers.Length; i++)
//{
//    if (numbers[i] > 0)
//        result++;
//}
//Console.WriteLine($"Число эл > 0: {result}");
//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
//45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int result = 0;
//int i = 0;
//while (i < numbers.Length)
//{
//    if (numbers[i] > 0)
//        result++;
//    i++;
//}
//Console.WriteLine($"Число эл > 0: {result}");
//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
//45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int n = numbers.Length;
//int k = n / 2;
//int temp;
//for (int i = 0; i < k; i++)
//{
//    temp = numbers[i];
//    numbers[i] = numbers[n - i - 1];
//    numbers[n - i - 1] = temp;
//}
//foreach (int i in numbers)
//{
//    Console.WriteLine($"{i} \t");
//}
//int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
//int temp; 
//for (int i = 0;i < nums.Length - 1;i++)
//{
//    for (int j = i+1;j < nums.Length;j++)
//    {
//        if(nums[j] < nums[i])
//        {
//            temp = nums[i];
//            nums[i] = nums[j];
//            nums[j] = temp;
//        }
//    }
//}
//Console.WriteLine("Вывод отсортированного массива");
//for(int i = 0; i < nums.Length;i++)
//{
//    Console.WriteLine(nums[i]);
//}
////List<string> people = new List<string>();
//List<string> people = [];
////List<string> student = new List<string>() { "Иван", "Игорь", "Александр" };
//List<string> student = [ "Иван", "Игорь", "Александр" ];
//var yourStudent = new List<string>(student);

////List<string> stugs = new List<string>(10);
//List<string> stugs = new(10);

//List<string> student = ["Билли", "Игорь", "Степан"];
//string firstStudent = student[0];
//Console.WriteLine(firstStudent);
//student[0] = "Богдан";
//Console.WriteLine(student[0]);
//Console.WriteLine(student.Count);
//foreach(var person in student)
//{
//    Console.WriteLine(person);
//}
//List<string> student = ["Билли", "Игорь", "Степан"];
//student.Add("Van");
//student.AddRange(["Anton", "Denis"]);
//student.Insert(1, "Kirill");
//student.InsertRange(2, ["Mike", "Kate"]);
//student.Insert(7, "Mihail");
//foreach(var person in student)
//{
//    Console.WriteLine(person);
//}
//var people = new List<string>() { "Eugene", "Mike",
//"Kate", "Tom", "Bob", "Sam", "Tom", "Alice" };
//people.RemoveAt(1);
//people.Remove("Tom");
//people.RemoveRange(1, 2);
//people.Clear();
// задание 1
//string[] a = { "sword", "shield", "potion", "sword", "potion", "potion" };
//Console.WriteLine("Предметы: " + string.Join(", ", a));
// задание 2
//int[] b = [10, 20, 15, 30, 25];
//int c = b.Sum();
//Console.WriteLine($"Всего очков: {c}");
// задание 3
//int[] d = [1, 3, 7, 2, 5];
//int e = -100;
//for (int f = 0; f < d.Length; f++)
//{
//    if (d[f] > e)
//    {
//        e = d[f];
//    }
//}
//Console.WriteLine($"Максимум: {e}");
//задание 4
//int[] g = [1, 2, 3, 4, 5];
//int h = 0;
//int i = 0;
//for (int j = 0; j < g.Length; j++)
//{
//    if (g[j] % 2 == 0)
//    {
//        h++;
//    }
//    else
//    {
//        i++;
//    }
//}
//Console.WriteLine($"четных: {h}, нечетных: {i}");
//задание 5
//int[] k = [120, 95, 110, 105, 100];
//int l = k.Max();
//for (int m = 0; m < k.Length; m++)
//{
//    if (k[m] < l)
//    {
//        l = k[m];
//    }
//}
//Console.WriteLine($"самое быстрое: {l}");
//задание 6
//string[] n = ["win", "loss", "win", "win", "loss"];
//int o = 0;
//int p = 0;
//for (int q = 0; q < n.Length; q++)
//{
//    if (n[q] == "пабеда")
//    {
//        o++;
//    }
//    else
//    {
//        p++;
//    }
//}
//Console.WriteLine($"побед: {o}, поражений: {p}");
//задание 7
//int[] r = [15, 20, 25, 30, 10];
//int s = 0;
//int t = r.Length;
//for (int u = 0; u < t; u++)
//{
//    s += r[u];
//}
//int v = s / t;
//Console.WriteLine($"среднее: {v}");
//задание 8
//string[] w = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
//Console.WriteLine("было: " + string.Join(", ", w));

//for (int x = 0; x < w.Length; x++)
//{
//    if (w[x] == "ласточка")
//    {
//        w[x] = "кошка";
//    }
//}
//Console.WriteLine("Стало: " + string.Join(", ", w));
//задание 9
//string[] y = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
//string[] z = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];

//for (int a1 = 0; aa < y.Length; aa++)
//{
//    Console.WriteLine($"{z[a1]}: {y[a1]}");
//}