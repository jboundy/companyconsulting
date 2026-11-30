using Identity.Domain.Models;

namespace Identity.Domain.ServiceWrapper.UserProfileWrapper
{
    public interface IUserProfileService
    {
        Task<OperationResult> CreateUserProfileAsync(UserProfile entity, CancellationToken ct);
    }
}