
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

public class BusinessService : Service<Business>, IBusinessService
{
    public BusinessService() : base()
    {
    }

    public override async Task<DataResult<Business>> SaveAttached(Business business, UserCredit userCredit)
    {
        return await business.SaveAttached(userCredit);
    }

    public DataResult<List<Advertisement>> CollectionOfAdvertisement(int business_Id, Advertisement advertisement, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfAdvertisement]";

        return this.CollectionOf<Advertisement>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", advertisement.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessActiveTime>> CollectionOfBusinessActiveTime(int business_Id, BusinessActiveTime businessActiveTime, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfBusinessActiveTime]";

        return this.CollectionOf<BusinessActiveTime>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", businessActiveTime.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessBranch>> CollectionOfBusinessBranch(int business_Id, BusinessBranch businessBranch, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfBusinessBranch]";

        return this.CollectionOf<BusinessBranch>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", businessBranch.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessContact>> CollectionOfBusinessContact(int business_Id, BusinessContact businessContact, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfBusinessContact]";

        return this.CollectionOf<BusinessContact>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", businessContact.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessImage>> CollectionOfBusinessImage(int business_Id, BusinessImage businessImage, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfBusinessImage]";

        return this.CollectionOf<BusinessImage>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", businessImage.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessKeyword>> CollectionOfBusinessKeyword(int business_Id, BusinessKeyword businessKeyword, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfBusinessKeyword]";

        return this.CollectionOf<BusinessKeyword>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", businessKeyword.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessReview>> CollectionOfBusinessReview(int business_Id, BusinessReview businessReview, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfBusinessReview]";

        return this.CollectionOf<BusinessReview>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", businessReview.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<BusinessView>> CollectionOfBusinessView(int business_Id, BusinessView businessView, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfBusinessView]";

        return this.CollectionOf<BusinessView>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", businessView.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<DailyViewReport>> CollectionOfDailyViewReport(int business_Id, DailyViewReport dailyViewReport, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfDailyViewReport]";

        return this.CollectionOf<DailyViewReport>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", dailyViewReport.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }

		public DataResult<List<Testimonial>> CollectionOfTestimonial(int business_Id, Testimonial testimonial, UserCredit userCredit)
    {
        var procedureName = "[Core].[Business.CollectionOfTestimonial]";

        return this.CollectionOf<Testimonial>(procedureName, 
                                                        new SqlParameter("@Id", business_Id), 
                                                        new SqlParameter("@jsonValue", testimonial.ToJson()), 
                                                        new SqlParameter("@CurrentUser_Id", userCredit.UserAccount_Id));
    }
}
