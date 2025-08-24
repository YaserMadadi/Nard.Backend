
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.App;

namespace Nard.Services.App.Abstract;

public interface IMenuService : IService<Menu>
{
    DataResult<List<MenuItem>> CollectionOfMenuItem(int menuItem_Id, MenuItem menuItem, UserCredit userCredit);
}
