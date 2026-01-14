namespace CoffeeDecoratorExample
{
    public class Mleko : Decorator
    {
        public Mleko(IKawa kawa) : base(kawa)
        {
        }

        public override double Koszt()
        {
            return kawa.Koszt() + 2.50;
        }

        public override string Opis()
        {
            return kawa.Opis() + " + mleko";
        }
    }
}
