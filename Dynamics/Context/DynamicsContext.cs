
using Microsoft.Extensions.Options;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Client;
using System;
using System.ServiceModel.Description;
using System.ServiceModel;
using System.Runtime.Serialization;

namespace Dynamics.Context
{
    public class DynamicsContext
    {
        public IOrganizationService Service { get; }

        public DynamicsContext(IOptions<DynamicsSettings> settings)
        {
            var cfg = settings.Value;

            var credentials = new ClientCredentials();
            credentials.UserName.UserName = @"lunatest\administrator";
            credentials.UserName.Password = cfg.Password;

            var serviceUri = new Uri($"{cfg.Url}");
            Console.WriteLine(credentials.UserName.UserName);

            var proxy = new OrganizationServiceProxy(
                serviceUri,
                null,
                credentials,
                null);

            proxy.EnableProxyTypes();

            Service = proxy;
        }
    }
}
