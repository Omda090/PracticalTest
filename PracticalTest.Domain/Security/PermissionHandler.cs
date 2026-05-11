using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Domain.Security
{
    public sealed class PermissionHandler : AuthorizationHandler<PermissionRequirement>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            PermissionRequirement requirement)
        {
            // permission stored as claim type "perm"
            var has = context.User.Claims.Any(c => c.Type == "perm" && c.Value == requirement.Permission);
            if (has) context.Succeed(requirement);
            return Task.CompletedTask;
        }
    }
}
