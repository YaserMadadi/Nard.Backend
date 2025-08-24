using EssentialCore.DataAccess;
using EssentialCore.Entities;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Serializer;
using Microsoft.Data.SqlClient;
using Nard.Entities.App;
using Nard.Services.App;
using Nard.Services.PartialServices.App.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nard.Services.PartialServices.App;
public class MenuSectionServicePartial : MenuSectionService, IMenuSectionServicePartial
{

    public async Task<DataResult<List<MenuSection>>> LoadMenuSectionByUserType(int userType_id, UserCredit userCredit)
    {
        var command = UserClass.CreateCommand($"[App].[MenuSection.LoadByUserType_Id]",
                                                                        new SqlParameter("@UserType_Id", userType_id),
                                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));


        IDataResult<string> result = await command.ExecuteDataResult();

        var data = result.Data.Deserialize<List<MenuSection>>(JsonType.Collection);

        return data.ToListDataResult<MenuSection>();
    }
}
