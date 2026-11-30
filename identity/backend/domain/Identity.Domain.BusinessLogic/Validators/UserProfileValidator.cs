using Identity.Domain.Models;

namespace Identity.Domain.BusinessLogic.Validators
{
    public class UserProfileValidator(UserProfile userProfile)
    {
        private readonly UserProfile _userProfile = userProfile;
        private readonly List<string> _errors = [];

        public (bool IsValid, IReadOnlyList<string> Errors) ValidateCreate()
        {
            return (_errors.Count == 0, _errors);
        }

        public (bool IsValid, IReadOnlyList<string> Errors) ValidateUpdate()
        {
            return (_errors.Count == 0, _errors);
        }
    }
}