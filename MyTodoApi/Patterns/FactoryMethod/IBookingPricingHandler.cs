using MyTodoApi.Models;

namespace MyTodoApi.Patterns.FactoryMethod
{
    // Product (Інтерфейс продукту)
    public interface IBookingPricingHandler
    {
        string PlanName { get; }
        decimal CalculateFinalPrice(Booking booking);
        string GenerateInvoiceNote(Booking booking);
    }

    // ConcreteProduct A: Погодинний тариф
    public class HourlyPricingHandler : IBookingPricingHandler
    {
        private const decimal BaseHourlyRate = 200m;

        public string PlanName => "Погодинний стандарт";

        public decimal CalculateFinalPrice(Booking booking)
        {
            decimal hours = booking.TimeBooking / 60m;
            return Math.Round(hours * BaseHourlyRate, 2);
        }

        public string GenerateInvoiceNote(Booking booking) =>
            $"Рахунок за погодинним тарифом ({booking.TimeBooking} хв) для {booking.ResidentName}.";
    }

    // ConcreteProduct B: Денний абонемент (фіксована ціна від 4 годин)
    public class DailyPassPricingHandler : IBookingPricingHandler
    {
        private const decimal DailyPassFlatPrice = 650m;

        public string PlanName => "Денний абонемент (Day Pass)";

        public decimal CalculateFinalPrice(Booking booking)
        {
            return booking.TimeBooking >= 240 ? DailyPassFlatPrice : Math.Round((booking.TimeBooking / 60m) * 180m, 2);
        }

        public string GenerateInvoiceNote(Booking booking) =>
            $"Активовано тариф Day Pass. Фіксована ставка застосована для {booking.ResidentName}.";
    }

    // ConcreteProduct C: Корпоративний тариф (знижка 20% + груповий коефіцієнт)
    public class CorporatePricingHandler : IBookingPricingHandler
    {
        private const decimal BaseHourlyRate = 200m;
        private const decimal CorporateDiscount = 0.20m;

        public string PlanName => "Корпоративний пакет (-20%)";

        public decimal CalculateFinalPrice(Booking booking)
        {
            decimal hours = booking.TimeBooking / 60m;
            decimal rawPrice = hours * BaseHourlyRate;
            return Math.Round(rawPrice * (1 - CorporateDiscount), 2);
        }

        public string GenerateInvoiceNote(Booking booking) =>
            $"Корпоративне бронювання ({booking.ResidentMaxCount} місць) зі знижкою 20%.";
    }
}