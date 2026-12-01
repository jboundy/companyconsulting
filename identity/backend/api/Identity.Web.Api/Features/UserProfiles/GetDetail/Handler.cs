using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Identity.Domain.DataAccess;
using Identity.Domain.Models;
using Wolverine;

namespace Identity.Web.Api.Features.UserProfiles.GetDetail
{
    public sealed class Handler(IIdentityContext context) : IWolverineHandler
    {
        IIdentityContext _context = context;

        public async Task<Response> Handle(Command cmd, CancellationToken ct)
        {
            var userProfile = await _context.QueryRecords<UserProfile, UserProfileDTO>(
                    user => user.UserId == cmd.userId,
                    profile => new UserProfileDTO
                    {
                        FirstName = profile.FirstName,
                        LastName = profile.LastName,
                        DisplayName = profile.DisplayName,
                        Locale = profile.Locale,
                        TimeZone = profile.TimeZone,
                        Preferences = profile.Preferences
                    },
                    ct);

            return new Response
            {
                UserProfileDTO = userProfile.First()
            };
        }
    }
}
