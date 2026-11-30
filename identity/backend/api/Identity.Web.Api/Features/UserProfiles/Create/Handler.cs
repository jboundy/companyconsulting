using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Identity.Domain.Models;
using Identity.Domain.ServiceWrapper.UserProfileWrapper;
using Wolverine;

namespace Identity.Web.Api.Features.UserProfiles.Create
{
    public sealed class Handler(IUserProfileService service) : IWolverineHandler
    {
        IUserProfileService _service = service;

        public async Task<Response> Handle(Command command, CancellationToken ct)
        {
            var entity = new UserProfile
            {
                UserId = command.userId,
                FirstName = command.firstName,
                LastName = command.lastName
            };
            var result = await _service.CreateUserProfileAsync(entity, ct);
            return new Response { Result = result };
        }
    }
}