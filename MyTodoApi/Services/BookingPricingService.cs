using MyTodoApi.Models;
using MyTodoApi.Patterns.FactoryMethod;
using MyTodoApi.Repositories;

namespace MyTodoApi.Services
{
    public interface IBookingPricingService
    {
        Task<object> CreateBookingWithPlanAsync(Booking booking, string planType);
    }

    public class BookingPricingService : IBookingPricingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IReadOnlyDictionary<string, BookingPricingCreator> _creators;

        public BookingPricingService(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;

            // Реєстр фабрик за типом тарифу
            _creators = new Dictionary<string, BookingPricingCreator>(StringComparer.OrdinalIgnoreCase)
            {
                ["hourly"] = new HourlyPricingCreator(),
                ["daily"] = new DailyPassPricingCreator(),
                ["corporate"] = new CorporatePricingCreator()
            };
        }

        public async Task<object> CreateBookingWithPlanAsync(Booking booking, string planType)
        {
            if (!_creators.TryGetValue(planType ?? "hourly", out var creator))
            {
                throw new ArgumentException($"Невідомий тип тарифного плану: '{planType}'. Доступні: hourly, daily, corporate.");
            }

            // Виклик бізнес-логіки через Factory Method
            var (finalPrice, planName, invoiceNote) = creator.ProcessPricing(booking);

            booking.TotalPrice = finalPrice;
            await _bookingRepository.CreateAsync(booking);

            return new
            {
                Booking = booking,
                AppliedPlan = planName,
                InvoiceNote = invoiceNote
            };
        }
    }
}