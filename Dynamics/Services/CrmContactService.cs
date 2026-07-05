using Dynamics.Context;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Linq;

namespace Dynamics.Services
{
    public class CrmContactService
    {
        private readonly IOrganizationService _service;

        public CrmContactService(DynamicsContext context)
        {
            _service = context.Service;
        }

        public Entity GetContactByPhoneAndAccount(string phone, Guid accountId)
        {
            var query = new QueryExpression("contact")
            {
                ColumnSet = new ColumnSet(
                    "fullname",
                    "mobilephone",
                    "emailaddress1",
                    "contactid"
                )
            };

            // شرط شماره تلفن
            query.Criteria.AddCondition(
                "mobilephone",
                ConditionOperator.Equal,
                phone
            );

            // شرط شرکت (Account)
            query.Criteria.AddCondition(
                "parentcustomerid",
                ConditionOperator.Equal,
                accountId
            );

            var result = _service.RetrieveMultiple(query);

            return result.Entities.FirstOrDefault();
        }
    }
}
