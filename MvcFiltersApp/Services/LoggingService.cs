using Microsoft.AspNetCore.Mvc;

namespace MvcFiltersApp.Services
{
    public interface ILoggingService
    {
        void Log(string message);
    }
}