using Microsoft.EntityFrameworkCore.Internal;
using System.Collections.Generic;

namespace MyFinances.WebApi.Models.Response
{
    public class Response
    {
        public Response()
        {
            Errors = new List<Error>();
        }

        public List<Error> Errors { get; set; }

        public bool IsSuccess => Errors == null || !Errors.Any();
    }
}
