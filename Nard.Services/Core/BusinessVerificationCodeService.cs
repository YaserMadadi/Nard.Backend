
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

public class BusinessVerificationCodeService : Service<BusinessVerificationCode>, IBusinessVerificationCodeService
{
    public BusinessVerificationCodeService() : base()
    {
    }

    public override async Task<DataResult<BusinessVerificationCode>> SaveAttached(BusinessVerificationCode businessVerificationCode, UserCredit userCredit)
    {
        return await businessVerificationCode.SaveAttached(userCredit);
    }

    
}
