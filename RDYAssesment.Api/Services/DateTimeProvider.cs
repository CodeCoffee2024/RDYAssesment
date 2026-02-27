namespace RDYAssesment.Api.Services
{
    public class DateTimeProvider : IDateTimeProvider
    {
        #region Properties

        public DateTimeOffset Now => DateTimeOffset.Now;

        #endregion Properties
    }
}