using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Contracts.Responses
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public ApiStatus Status { get; set; }
        public T? Data { get; set; } = default!;
        public ApiResponse(T? data, ApiStatus status)
        {
            Success = true;
            Data = data;
            Status = status;
        }
        public ApiResponse(ApiStatus status)
        {
            Success = false;
            Status = status;
        }
    }
}
