using RDYAssesment.Api.Models;

namespace RDYAssesment.Api.Services
{
    public class CoffeeService : ICoffeeService
    {
        #region Fields

        private readonly IDateTimeProvider _dateTimeProvider;
        private int _counter = 0;

        #endregion Fields

        #region Public Constructors

        public CoffeeService(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        #endregion Public Constructors

        #region Public Methods

        public (int StatusCode, BrewResponse? Response) BrewCoffee()
        {
            var now = _dateTimeProvider.Now;

            // April 1st override
            if (now.Month == 4 && now.Day == 1)
                return (418, null);

            _counter++;

            // Every 5th call returns 503
            if (_counter % 5 == 0)
                return (503, null);

            return (200, new BrewResponse
            {
                Message = "Your piping hot coffee is ready",
                Prepared = now.ToString("yyyy-MM-ddTHH:mm:sszzz")
            });
        }

        #endregion Public Methods
    }
}