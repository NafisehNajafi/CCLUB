using CCLUB.API.Logic;
using Microsoft.AspNetCore.Authorization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;


namespace CCLUB.API.Attributes
{
    public class ShouldNotBlockedRequirement
: IAuthorizationRequirement
    {
    }
    public class ShouldNotBlockedRequirementHandler : AuthorizationHandler<ShouldNotBlockedRequirement>
    {
        protected override Task HandleRequirementAsync(
       AuthorizationHandlerContext context,
       ShouldNotBlockedRequirement requirement)
        {
           
            //check if Role claim exists -Else Return
            // (sort of Claim-based requirement)
            if (!context.User.HasClaim(x => x.Type == ClaimTypes.NameIdentifier))
                return Task.CompletedTask;

            // claim exists - retrieve the value
            var claim = context.User
                .Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);
            string moblie = claim.Value.ToString();

            // check if the claim equals to either Admin or Editor
            // if satisfied, set the requirement as success
        if( !DataIntract.IsBlocked(moblie)) context.Succeed(requirement);

          return Task.CompletedTask;
        }
    }



}



