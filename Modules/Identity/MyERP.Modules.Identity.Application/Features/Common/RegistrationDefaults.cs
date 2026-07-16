using MyERP.Modules.Identity.Domain.Entities;

namespace MyERP.Modules.Identity.Application.Features.Common
{
    internal static class RegistrationDefaults
    {
        public const string SelfRegisteredRole = RoleNames.User;
        public const string AdminCreatedDefaultRole = RoleNames.User;
    }
}
