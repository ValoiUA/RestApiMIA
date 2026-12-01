namespace MyTodoApi.Patterns.FactoryMethod
{
    // Creator (Абстрактний клас із Factory Method)
    public abstract class BookingPricingCreator
    {
        // Фабричний метод
        public abstract IBookingPricingHandler CreateHandler();

        // Шаблонна бізнес-операція, яка використовує продукт, створений фабричним методом
        public (decimal FinalPrice, string Plan, string Note) ProcessPricing(Models.Booking booking)
        {
            var handler = CreateHandler();
            decimal price = handler.CalculateFinalPrice(booking);
            string note = handler.GenerateInvoiceNote(booking);

            return (price, handler.PlanName, note);
        }
    }

    // ConcreteCreator A
    public class HourlyPricingCreator : BookingPricingCreator
    {
        public override IBookingPricingHandler CreateHandler() => new HourlyPricingHandler();
    }

    // ConcreteCreator B
    public class DailyPassPricingCreator : BookingPricingCreator
    {
        public override IBookingPricingHandler CreateHandler() => new DailyPassPricingHandler();
    }

    // ConcreteCreator C
    public class CorporatePricingCreator : BookingPricingCreator
    {
        public override IBookingPricingHandler CreateHandler() => new CorporatePricingHandler();
    }
}