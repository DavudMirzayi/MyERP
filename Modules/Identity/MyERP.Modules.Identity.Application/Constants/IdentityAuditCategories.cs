using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Modules.Identity.Application.Constants
{
    /// <summary>
    /// دسته‌بندی رخدادهای Audit در ماژول Identity.
    /// 
    /// استفاده از این کلاس باعث جلوگیری از Magic String می‌شود.
    /// </summary>
    public static class IdentityAuditCategories
    {
        public const string Authentication = "Authentication";
        public const string Authorization = "Authorization";
        public const string UserManagement = "UserManagement";
        public const string RoleManagement = "RoleManagement";
        public const string Token = "Token";
        public const string Password = "Password";
        public const string Security = "Security";
        public const string Tenant = "Tenant";
        public const string Profile = "Profile";
    }

}
