using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Contracts.Responses
{
    public class ApiStatus
    {
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;

        public ApiStatus(int code, string message)
        {
            Code = code;
            Message = message;
        }

        public static ApiStatus Success =>
            new(200, "Success");

        public static ApiStatus Created =>
            new(201, "Created successfully");

        public static ApiStatus BadRequest =>
            new(400, "Bad request");

        public static ApiStatus Unauthorized =>
            new(401, "Unauthorized");

        public static ApiStatus Forbidden =>
            new(403, "Forbidden");

        public static ApiStatus NotFound =>
            new(404, "Resource not found");

        public static ApiStatus InternalServerError =>
            new(500, "Internal server error");
    }
}
