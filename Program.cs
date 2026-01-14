using System;

namespace CoffeeDecoratorExample
{
    class Program
    {
        static void Main(string[] args)
        {
            IKawa kawa1 = new KawaNaked();
            Console.WriteLine($"{kawa1.Opis()} | Koszt: {kawa1.Koszt():0.00} zł");

            IKawa kawa2 = new Mleko(new KawaNaked());
            Console.WriteLine($"{kawa2.Opis()} | Koszt: {kawa2.Koszt():0.00} zł");

            IKawa kawa3 = new Cukier(new Mleko(new KawaNaked()));
            Console.WriteLine($"{kawa3.Opis()} | Koszt: {kawa3.Koszt():0.00} zł");
        }
    }
}
