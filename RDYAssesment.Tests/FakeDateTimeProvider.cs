using RDYAssesment.Api.Services;
using System;

namespace RDYAssesment.Tests
{
    public class FakeDateTimeProvider : IDateTimeProvider
    {
        #region Fields

        private readonly DateTimeOffset _now;

        #endregion Fields

        #region Public Constructors

        public FakeDateTimeProvider(DateTimeOffset now)
        {
            _now = now;
        }

        #endregion Public Constructors

        #region Properties

        public DateTimeOffset Now => _now;

        #endregion Properties
    }
}