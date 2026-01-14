namespace CoffeeDecoratorExample
{
    public class Cukier : Decorator
    {
        public Cukier(IKawa kawa) : base(kawa)
        {
        }

        public override double Koszt()
        {
            return kawa.Koszt() + 1.00;
        }

        public override string Opis()
        {
            return kawa.Opis() + " + cukier";
        }
    }
}
