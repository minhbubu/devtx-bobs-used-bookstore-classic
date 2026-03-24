using System.Security.Claims;
using System.Threading.Tasks;
using Bookstore.Data;
using Bookstore.Domain.Customers;
using Bookstore.Web.Helpers;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

namespace Bookstore.Web
{
    public static class AuthenticationConfig
    {
        public static void ConfigureOpenIdConnect(OpenIdConnectOptions options, IConfiguration configuration)
        {
            if (BookstoreConfiguration.GetSetting("Services/Authentication") != "aws")
            {
                return;
            }

            options.ClientId = BookstoreConfiguration.GetSetting("Authentication/Cognito/LocalClientId");
            options.MetadataAddress = BookstoreConfiguration.GetSetting("Authentication/Cognito/MetadataAddress");
            options.ResponseType = OpenIdConnectResponseType.Code;
            options.GetClaimsFromUserInfoEndpoint = true;
            options.Scope.Add("openid");
            options.Scope.Add("profile");
            options.SaveTokens = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                NameClaimType = "cognito:username",
                RoleClaimType = "cognito:groups"
            };

            options.Events = new OpenIdConnectEvents
            {
                OnTokenValidated = async context =>
                {
                    var service = context.HttpContext.RequestServices.GetService(typeof(ICustomerService)) as ICustomerService;
                    if (service != null)
                    {
                        var identity = (ClaimsIdentity)context.Principal.Identity;

                        var dto = new CreateOrUpdateCustomerDto(
                            identity.GetSub(),
                            identity.Name,
                            identity.FindFirst(y => y.Type.Contains("givenname"))?.Value,
                            identity.FindFirst(y => y.Type.Contains("surname"))?.Value);

                        await service.CreateOrUpdateCustomerAsync(dto);
                    }
                }
            };
        }
    }
}
