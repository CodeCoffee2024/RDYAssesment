using RDYAssesment.Api.Models;

namespace RDYAssesment.Api.Services
{
    public interface ICoffeeService
    {
        #region Public Methods

        (int StatusCode, BrewResponse? Response) BrewCoffee();

        #endregion Public Methods
    }
}