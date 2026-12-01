using FastEndpoints;
using Wolverine;

namespace Identity.Web.Api.Features.UserProfiles.GetDetail
{
    public sealed class Endpoint(IMessageBus messageBus) : Endpoint<Request, Response>
    {
        private IMessageBus _messageBus = messageBus;

        public override void Configure()
        {
            Get("userProfiles/{userId}");
        }

        public override async Task HandleAsync(Request req, CancellationToken ct)
        {
            var response = await _messageBus.InvokeAsync<Response>(new Command(req.UserId), ct);
            await Send.OkAsync(response, ct);
        }
    }
}