using Microsoft.AspNetCore.Mvc;

namespace MvcFiltersApp.Services
{
    public class LoggingService : ILoggingService
    {
        public void Log(string message)
        {
            Console.WriteLine("LOG: " + message);
        }
    }
}
