

using Haceb.InnovaHaceb.Domain.Models;

namespace Haceb.InnovaHaceb.Application.Features
{
    public class ResponseApiServices
    {
        public static BaseResponseModel Response(int statusCode, object Data = null, string message = null) { 

            bool sucess = false;
            if (statusCode >= 200 && statusCode < 300)
            {
                sucess = true;
            }

            return new BaseResponseModel
            {
                StatusCode = statusCode,
                Sucess = sucess,
                Message = message,
                Data = Data
            };
        }
    }
}
