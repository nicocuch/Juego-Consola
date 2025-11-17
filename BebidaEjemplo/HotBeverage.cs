namespace BebidaEjemplo
{
    public abstract class HotBeverage
    {
        public void Prepare()
        {
            BoilWater();
            AddMainIngredient(); //Método abstracto obligatorio
            AddUserExtras(); //Método abstracto y virtual
            PourInCup();
            AddExtras(); //Método abstacto y virtual
        }
        private void BoilWater()
        {
            Console.WriteLine("Hirviendo agua...");
        }

        private void PourInCup()
        {
            Console.WriteLine("Sirviendo en la taza...");
        }

        // Métodos a implementar por subclases:
        protected abstract void AddMainIngredient();

        // Hook (opcional):
        protected virtual void AddExtras()
        {
            // vacío por defecto
        }
        protected virtual void AddUserExtras()
        {
            // Por defecto, nada
        }

    }
}

