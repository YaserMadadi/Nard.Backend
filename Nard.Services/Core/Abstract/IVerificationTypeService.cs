
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IVerificationTypeService : IService<VerificationType>
{
    DataResult<List<BusinessVerificationCode>> CollectionOfBusinessVerificationCode(int businessVerificationCode_Id, BusinessVerificationCode businessVerificationCode, UserCredit userCredit);
}
