namespace RDYAssesment.Api.Services
{
    public interface IDateTimeProvider
    {
        #region Properties

        DateTimeOffset Now { get; }

        #endregion Properties
    }
}