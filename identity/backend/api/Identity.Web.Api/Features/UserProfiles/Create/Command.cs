using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Identity.Web.Api.Features.UserProfiles.Create
{
    public sealed record Command(int userId, string firstName, string lastName);

}