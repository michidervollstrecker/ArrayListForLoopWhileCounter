using System.Collections;

namespace Console001
{
    internal class Program
    {
        static void Main(string[] args)
        {

            {
                string p = ".";
                Console.WriteLine("Press Any Button");
                Console.ReadKey();
                short i = 0;
                while (i <= 10)
                {
                    Console.WriteLine("While: {0}\n{1}", i, p);
                    i++;
                    p = p + p;
                }
                p = ".";
                short li = 0;
                List<short> listint = new List<short>();
                while (listint.Count <= 10)
                {
                    listint.Add(li);
                    Console.WriteLine("WhileList: {0}\n", li);
                    Console.WriteLine(listint[li]);

                    li++;

                }

                ArrayList arrlist = new ArrayList();
                for (short fi = 0; fi <= 10; fi++)
                {
                    arrlist.Add(fi);
                    Console.WriteLine("Array List For Loop: {0}\n{1}", fi, arrlist[fi]);
                    Console.WriteLine(p);
                    p = p + p;

                }
                GC.Collect();
            }
        }
    }
}
