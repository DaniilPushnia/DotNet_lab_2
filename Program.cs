using System;
using System.Reflection; 

namespace DllClient
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; 
            
            Console.WriteLine("Завантаження бібліотеки");

            try
            {
                Assembly a = Assembly.LoadFrom("MyLibrary.dll");

                Type t = a.GetType("MyFunctions");
                Object o = a.CreateInstance("MyFunctions");

                Console.WriteLine("\n--- Тестування функції ReverseString ---");
                MethodInfo miReverse = t.GetMethod("ReverseString"); 
                
                Object[] stringArgs = new Object[1];
                stringArgs[0] = "Привіт!";
                
                Console.WriteLine("Оригінал: " + stringArgs[0]);
                Console.Write("Перевернутий рядок: ");
                Console.WriteLine(miReverse.Invoke(o, stringArgs));

                Console.WriteLine("\n--- Тестування функції PrintArray ---");
                MethodInfo miPrint = t.GetMethod("PrintArray"); 
                
                int[] myArray = { 5, 10, 15, 20, 25 };
                
                Object[] arrayArgs = new Object[1]; 
                arrayArgs[0] = myArray;
                
                miPrint.Invoke(o, arrayArgs);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }

            Console.ReadLine();
        }
    }
}