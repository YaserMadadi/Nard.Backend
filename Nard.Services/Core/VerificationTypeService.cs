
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

namespace Nard.Services.Core;

public class VerificationTypeService : Service<VerificationType>, IVerificationTypeService
{
    public VerificationTypeService() : base()
    {
    }

    public override async Task<DataResult<VerificationType>> SaveAttached(VerificationType verificationType, UserCredit userCredit)
    {
        return await verificationType.SaveAttached(userCredit);
    }

    public DataResult<List<BusinessVerificationCode>> CollectionOfBusinessVerificationCode(int verificationType_Id, BusinessVerificationCode businessVerificationCode, UserCredit userCredit)
    {
        var procedureName = "[Core].[VerificationType.CollectionOfBusinessVerificationCode]";

        return this.CollectionOf<BusinessVerificationCode>(procedureName, 
                                                        new SqlParameter("@Id", verificationType_Id), 
                                                        new SqlParameter("@jsonValue", businessVerificationCode.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
