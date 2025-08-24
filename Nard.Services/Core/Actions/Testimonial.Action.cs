

using Microsoft.Data.SqlClient;
using System.Threading.Tasks;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.DataAccess;
using EssentialCore.Tools.Permission;
using EssentialCore.Tools.Security.Entities;
using EssentialCore.Tools.Result;
using Nard.Entities.Core;
using Nard.Services.Core.Abstract;


namespace Nard.Services.Core.Actions;

public static class Testimonial_Action
{
	
    public static async Task<DataResult<Testimonial>> SaveAttached(this Testimonial testimonial, UserCredit userCredit)
    {
        var permissionType = testimonial.IsNew ? PermissionType.Add : PermissionType.Edit;

        var hasPermission = permissionType.CheckPermission(testimonial.Info, userCredit);

        if (!hasPermission)

            return new ErrorDataResult<Testimonial>(-1, "You don't have Save Permission for ''Testimonial''", testimonial);

        return await testimonial.SaveAttached(userCredit, new CoreTransaction());
    }

    public static async Task<DataResult<Testimonial>> SaveAttached(this Testimonial testimonial, UserCredit userCredit, CoreTransaction transaction, int depth = 0)
    {
        ITestimonialService testimonialService = new TestimonialService();

        var result = await testimonialService.Save(testimonial, userCredit, transaction);

        if (result.Id <= 0)

            return result;

        

        if (depth > 0)

            return new SuccessfulDataResult<Testimonial>(testimonial);

        transaction.Commit();

        result = await testimonialService.RetrieveById(result.Id, Testimonial.Informer, userCredit);

        return result;
    }


    
    public static async Task<DataResult<Testimonial>> SaveCollection(this List<Testimonial> list, UserCredit userCredit, CoreTransaction transaction, int depth)
    {
        DataResult<Testimonial> result = new SuccessfulDataResult<Testimonial>();

        foreach (var item in list)
        {
            result = await item.SaveAttached(userCredit, transaction, depth + 1);

            if (result.Id <= 0)

                break;
        }

        return result;
    }
}
