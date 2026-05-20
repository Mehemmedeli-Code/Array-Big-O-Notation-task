using System.Security.Cryptography.X509Certificates;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1 ci task//
            //Program program = new Program();
            //program.EdediOrta();


            //2 ci task
            //Program program = new Program();
            //program.NameLength();

            //3 cu task
            Program program = new Program();
            program.EksikEded();

        }
        //1 ci task

        //int[] arr = [10,8,32,56,7,99];

        //public void EdediOrta()
        //{
        //    int i;

        //    for (i = 1; i < arr.Length; i++)
        //    {
        //        if (arr[i] < arr[0])
        //        {
        //            arr[0] = arr[i];
        //        }
        //    }

        //    Console.WriteLine(arr[0]);
        //}

        //2 ci task

        //string name;

        //public void NameLength()
        //{


        //    string name = Console.ReadLine();
        //    if(name.Length < 4)
        //    {
        //        Console.WriteLine();
        //        Console.WriteLine($"{name} adinda 4 den az herfi var");
        //    }
        //    else if(name.Length >= 4)
        //    {
        //        Console.WriteLine();
        //        Console.WriteLine($"{name} adinda 4 e beraber ve ya cox herfi var");
        //    }
        //}

        //3 cu task

        
        public void EksikEded()
        {
            int[] arr = { 3,4,10,1,9,6,7,5,8};

            int cemi = 0;

            for (int i = 0; i <= 10; i++)
            {
                cemi += i;
            }

            for (int i = 0; i<arr.Length; i++)
            {
               cemi = cemi - arr[i];
            }

            Console.WriteLine($"eksik reqem: {cemi} " );
        }
    }
}
