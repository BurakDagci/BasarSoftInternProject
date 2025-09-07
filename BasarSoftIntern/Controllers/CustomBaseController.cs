using BasarSoftIntern.Responses;
using Microsoft.AspNetCore.Mvc;

namespace BasarSoftIntern.Controllers
{
    public class CustomBaseController : ControllerBase
    {

        public IActionResult CreateApiResponse<T>(ApiResponse<T> response)
        {
            if (response.StatusCode == 204)
            {
                return new NoContentResult();
            }

            return new ObjectResult(response)
            {
                StatusCode = response.StatusCode
            };
        }
    }
}