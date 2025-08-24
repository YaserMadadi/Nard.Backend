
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

public class ContactTypeService : Service<ContactType>, IContactTypeService
{
    public ContactTypeService() : base()
    {
    }

    public override async Task<DataResult<ContactType>> SaveAttached(ContactType contactType, UserCredit userCredit)
    {
        return await contactType.SaveAttached(userCredit);
    }

    public DataResult<List<BusinessContact>> CollectionOfBusinessContact(int contactType_Id, BusinessContact businessContact, UserCredit userCredit)
    {
        var procedureName = "[Core].[ContactType.CollectionOfBusinessContact]";

        return this.CollectionOf<BusinessContact>(procedureName, 
                                                        new SqlParameter("@Id", contactType_Id), 
                                                        new SqlParameter("@jsonValue", businessContact.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
