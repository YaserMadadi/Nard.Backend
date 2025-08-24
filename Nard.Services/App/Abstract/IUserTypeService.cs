
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.App;

namespace Nard.Services.App.Abstract;

public interface IUserTypeService : IService<UserType>
{
    DataResult<List<MenuSection>> CollectionOfMenuSection(int menuSection_Id, MenuSection menuSection, UserCredit userCredit);
}
