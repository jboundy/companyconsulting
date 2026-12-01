using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Identity.Web.Api.Features.Account.ForgotPassword
{
    public sealed record Command(string passwordResetToken);
}