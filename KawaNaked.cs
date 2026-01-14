namespace CoffeeDecoratorExample
{
    public class KawaNaked : IKawa
    {
        public double Koszt()
        {
            return 10.00;
        }

        public string Opis()
        {
            return "Kawa czarna";
        }
    }
}
