
using System.Collections.Generic;
using EssentialCore.BusinessLogic;
using EssentialCore.Tools.Result;
using EssentialCore.Tools.Security.Entities;
using Nard.Entities.Core;

namespace Nard.Services.Core.Abstract;

public interface IBusinessService : IService<Business>
{
    DataResult<List<Advertisement>> CollectionOfAdvertisement(int advertisement_Id, Advertisement advertisement, UserCredit userCredit);

		DataResult<List<BusinessActiveTime>> CollectionOfBusinessActiveTime(int businessActiveTime_Id, BusinessActiveTime businessActiveTime, UserCredit userCredit);

		DataResult<List<BusinessBranch>> CollectionOfBusinessBranch(int businessBranch_Id, BusinessBranch businessBranch, UserCredit userCredit);

		DataResult<List<BusinessContact>> CollectionOfBusinessContact(int businessContact_Id, BusinessContact businessContact, UserCredit userCredit);

		DataResult<List<BusinessImage>> CollectionOfBusinessImage(int businessImage_Id, BusinessImage businessImage, UserCredit userCredit);

		DataResult<List<BusinessKeyword>> CollectionOfBusinessKeyword(int businessKeyword_Id, BusinessKeyword businessKeyword, UserCredit userCredit);

		DataResult<List<BusinessReview>> CollectionOfBusinessReview(int businessReview_Id, BusinessReview businessReview, UserCredit userCredit);

		DataResult<List<BusinessView>> CollectionOfBusinessView(int businessView_Id, BusinessView businessView, UserCredit userCredit);

		DataResult<List<DailyViewReport>> CollectionOfDailyViewReport(int dailyViewReport_Id, DailyViewReport dailyViewReport, UserCredit userCredit);

		DataResult<List<Testimonial>> CollectionOfTestimonial(int testimonial_Id, Testimonial testimonial, UserCredit userCredit);
}
