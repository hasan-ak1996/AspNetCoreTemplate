using System;
using System.Collections.Generic;
using System.Text;

namespace AspNetCoreTemplate.Application.Contract.Authorization
{
    public static class PermissionNames
    {
        public static class Users
        {
            public const string Default = "Users";
            public const string View = "Users.View";
            public const string Create = "Users.Create";
            public const string Update = "Users.Update";
            public const string Delete = "Users.Delete";
        }

        public static class Roles
        {
            public const string Default = "Roles";
            public const string View = "Roles.View";
            public const string Create = "Roles.Create";
            public const string Update = "Roles.Update";
            public const string Delete = "Roles.Delete";
        }
    }
}
