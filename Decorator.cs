namespace CoffeeDecoratorExample
{
    public abstract class Decorator : IKawa
    {
        protected IKawa kawa;

        protected Decorator(IKawa kawa)
        {
            this.kawa = kawa;
        }

        public abstract double Koszt();
        public abstract string Opis();
    }
}
