//task1
// int n = 5;

// bool a = IsEven(n);
// System.Console.WriteLine(a);

// bool IsEven(int n)
// {
//     if(n % 2 == 0)
//     {
//         return true;
//     }
//     return false;
// }

//task2
// using System.Data.Common;

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(Max(a,b,c));

// int Max(int a, int b, int c)
// {
//     if(a > b && a > c)
//     {
//         return a;
//     }
//     else if(b > a && b > c)
//     {
//         return b;
//     }
//     else
//     {
//         return c;
//     }
// }

//task3
// int a = Convert.ToInt32(Console.ReadLine());

// System.Console.WriteLine(SumOfDigits(a));

// int SumOfDigits(int a)
// {
//     int sum = 0;
//     for(int i = a; i > 0; i/=10)
//     {
//         sum+=i%10;
//     }
//     return sum;
// }

// //task4
// int n = Convert.ToInt32(Console.ReadLine());

// bool prime = IsPrime(n);
// System.Console.WriteLine(prime);

// bool IsPrime(int n)
// {
//     int cnt = 0;
//     for(int i = 1; i <= n; i++)
//     {
//         if(n % i == 0)
//         {
//             cnt++;
//         }
//     }
//     if(cnt == 2)
//     {
//         return true;
//     }
//     return false;
// }

//task5
// int a = int.Parse(Console.ReadLine());

// int p = ReverseNumber(a);
// System.Console.WriteLine(p);

// int ReverseNumber(int a)
// {
//     int rev = 0;
//     for(int i = a; i > 0; i/=10)
//     {
//         rev = rev * 10 + i % 10;
//     }
//     return rev;
// }

//task6
// int n = Convert.ToInt32(Console.ReadLine());

// bool a = IsPalindrom(n);
// System.Console.WriteLine(a);

// bool IsPalindrom(int n)
// {
//     int rev = 0;
//     for(int i = n; i > 0; i/=10)
//     {
//         rev = rev * 10 + i % 10;
//     }
//     if(rev == n)
//     {
//         return true;
//     }
//     else
//     {
//         return false;
//     }
// }

//task7
// int a = Convert.ToInt32(Console.ReadLine());

// int m = Factorial(a);
// System.Console.WriteLine(m);

// int Factorial(int a)
// {
//     int sum = 1;
//     for(int i = 1; i <= a; i++)
//     {
//         sum*=i;
//     }
//     return sum;
// }

//task8
// int a = int.Parse(Console.ReadLine());
// int b = int.Parse(Console.ReadLine());

// int s = Power(a,b);
// System.Console.WriteLine(s);

// int Power(int a, int b)
// {
//     int sum = 1;
//     for(int i = 1 ; i <= b; i++)
//     {
//         sum*=a;
//     }
//     return sum;
// }

//task9
// int c = int.Parse(Console.ReadLine());

// double result = Celcius(c);
// System.Console.WriteLine(result);

// double Celcius(int c)
// {
//     double f = c * 9/5 + 32;
//     return f;
// }

//task10
// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// bool res = IsFaster(a,b);
// System.Console.WriteLine(res);

// bool IsFaster(int a, int b)
// {
//     if(a < b)
//     {
//         return true;
//     }
//     return false;
// }