using FastEndpoints;
using Identity.Domain.Models;
using Identity.Domain.ServiceWrapper;
using Microsoft.AspNetCore.Identity;
using Wolverine;

namespace Identity.Web.Api.Features.Account.Create
{
    public class Endpoint(UserManager<DomainUser> userManager, IMessageBus messageBus) : Endpoint<Request, Response, CreateDomainUserMapper>
    {
        private readonly UserManager<DomainUser> _userManager = userManager;
        private readonly IMessageBus _messageBus = messageBus;

        public override void Configure()
        {
            Post("account/create");
        }

        public override async Task HandleAsync(Request req, CancellationToken ct)
        {
            var domainUser = await _userManager.FindByEmailAsync(req.Email);
            var errors = new List<string>();
            var response = new Response();
            if (domainUser != null)
            {
                errors.Add("User email already exists");
                response.Result = OperationResult.Failure(errors);
                await Send.ResponseAsync(response, 400, ct);
                return;
            }

            var newUser = Map.ToEntity(req);
            var result = await _userManager.CreateAsync(newUser, req.Password);

            if (!result.Succeeded)
            {
                errors.AddRange(result.Errors.Select(x => x.Description));
                response.Result = OperationResult.Failure(errors);
                await Send.ResponseAsync(response, 400, ct);
                return;
            }

            var userProfileCreateCommand = new UserProfiles.Create.Command(Convert.ToInt32(newUser.Id), req.FirstName, req.LastName);
            var userProfileCreateResponse = await _messageBus.InvokeAsync<UserProfiles.Create.Response>(userProfileCreateCommand, ct);

            if (userProfileCreateResponse?.Result is not { IsSuccess: true })
            {
                response.Result = userProfileCreateResponse?.Result ?? null;
                await _userManager.DeleteAsync(newUser);
                await Send.ResponseAsync(response, 400, ct);
                return;
            }

            await Send.OkAsync(null, ct);
        }
    }
}