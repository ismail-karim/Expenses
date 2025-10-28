using Microsoft.AspNetCore.Mvc;

namespace Lucca.Expences.API.Controllers
{
    [ApiController]
    [Consumes("application/json")]
    public class BaseController : ControllerBase
    {
        protected const string ApplicationJson = "application/json";
        protected const string ApplicationProblemJson = "application/problem+json";

        protected BaseController(ILogger logger)
        {
            Logger = logger;
        }

        public ILogger Logger { get; }
    }
}
