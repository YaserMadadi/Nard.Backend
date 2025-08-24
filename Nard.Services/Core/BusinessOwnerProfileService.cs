
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.BusinessLogic;
using EssentialCore.Entities;
using Nard.Entities.Core;
using Nard.Services.Core.Actions;
using Nard.Services.Core.Abstract;
using Nard.Entities.Trade;

namespace Nard.Services.Core;

public class BusinessOwnerProfileService : Service<BusinessOwnerProfile>, IBusinessOwnerProfileService
{
    public BusinessOwnerProfileService() : base()
    {
    }

    public override async Task<DataResult<BusinessOwnerProfile>> SaveAttached(BusinessOwnerProfile businessOwnerProfile, UserCredit userCredit)
    {
        return await businessOwnerProfile.SaveAttached(userCredit);
    }

    public DataResult<List<Business>> CollectionOfBusiness(int businessOwnerProfile_Id, Business business, UserCredit userCredit)
    {
        var procedureName = "[Core].[BusinessOwnerProfile.CollectionOfBusiness]";

        return this.CollectionOf<Business>(procedureName, 
                                                        new SqlParameter("@Id", businessOwnerProfile_Id), 
                                                        new SqlParameter("@jsonValue", business.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessOwnerMessage>> CollectionOfBusinessOwnerMessage(int businessOwnerProfile_Id, BusinessOwnerMessage businessOwnerMessage, UserCredit userCredit)
    {
        var procedureName = "[Core].[BusinessOwnerProfile.CollectionOfBusinessOwnerMessage]";

        return this.CollectionOf<BusinessOwnerMessage>(procedureName, 
                                                        new SqlParameter("@Id", businessOwnerProfile_Id), 
                                                        new SqlParameter("@jsonValue", businessOwnerMessage.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessVerificationCode>> CollectionOfBusinessVerificationCode(int businessOwnerProfile_Id, BusinessVerificationCode businessVerificationCode, UserCredit userCredit)
    {
        var procedureName = "[Core].[BusinessOwnerProfile.CollectionOfBusinessVerificationCode]";

        return this.CollectionOf<BusinessVerificationCode>(procedureName, 
                                                        new SqlParameter("@Id", businessOwnerProfile_Id), 
                                                        new SqlParameter("@jsonValue", businessVerificationCode.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<DiscountCredit>> CollectionOfDiscountCredit(int businessOwnerProfile_Id, DiscountCredit discountCredit, UserCredit userCredit)
    {
        var procedureName = "[Core].[BusinessOwnerProfile.CollectionOfDiscountCredit]";

        return this.CollectionOf<DiscountCredit>(procedureName, 
                                                        new SqlParameter("@Id", businessOwnerProfile_Id), 
                                                        new SqlParameter("@jsonValue", discountCredit.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
