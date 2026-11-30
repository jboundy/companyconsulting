using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Identity.Domain.BusinessLogic.Validators;
using Identity.Domain.DataAccess;
using Identity.Domain.Models;

namespace Identity.Domain.ServiceWrapper.UserProfileWrapper
{
    public class UserProfileService(IIdentityContext context) : IUserProfileService
    {
        public async Task<OperationResult> CreateUserProfileAsync(UserProfile entity, CancellationToken ct)
        {
            var allErrors = new List<string>();
            var (isValid, errors) = new UserProfileValidator(entity).ValidateCreate();
            if (!isValid)
            {
                allErrors.AddRange(errors.Select(e => $"'{entity.FirstName} {entity.LastName}': {e}"));
            }

            if (allErrors.Count > 0)
            {
                return OperationResult.Failure(allErrors);
            }

            context.Create(entity);
            await context.SaveChanges(ct);
            return OperationResult.Success();
        }
    }
}