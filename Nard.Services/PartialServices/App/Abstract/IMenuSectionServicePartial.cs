using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.App;
using Nard.Services.App.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nard.Services.PartialServices.App.Abstract;
public interface IMenuSectionServicePartial : IMenuSectionService
{

    public Task<DataResult<List<MenuSection>>> LoadMenuSectionByUserType(int userType_id, UserCredit userCredit);

}
