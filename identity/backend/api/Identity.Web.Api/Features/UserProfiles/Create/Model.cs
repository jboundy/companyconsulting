using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FastEndpoints;
using FluentValidation;
using Identity.Domain.ServiceWrapper;

namespace Identity.Web.Api.Features.UserProfiles.Create
{
    public sealed class Request
    {
        public required int UserId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
    }

    public sealed class Response
    {
        public required OperationResult Result { get; set; }
    }

    public sealed class Validator : Validator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.UserId).NotEqual(0).NotEmpty().WithMessage("Must Provide User Id");
        }
    }
}