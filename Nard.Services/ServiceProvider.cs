
using Microsoft.Extensions.DependencyInjection;
using EssentialCore.DataAccess;
using EssentialCore.Tools.Security.JWT;
using EssentialCore.Tools.Security.Service;
using Nard.Services.App.Abstract;
using Nard.Services.App;
using Nard.Services.Core.Abstract;
using Nard.Services.Core;
using Nard.Services.Infra.Abstract;
using Nard.Services.Infra;


using Nard.Services.Trade.Abstract;
using Nard.Services.Trade;

namespace Nard.Services;

public static class ServiceProvider
{
	public static void Load(IServiceCollection services)
	{
		services.AddScoped<IAuthService, AuthService>();
		services.AddScoped<ITokenHelper, TokenHelper>();
		services.AddScoped<IUserService, UserService>();

		services.AddScoped<IUserClass, UserClass>();



		#region App

		// App Services
		services.AddScoped<App.Abstract.ICredentialConfirmationService, App.CredentialConfirmationService>();
		services.AddScoped<App.Abstract.IMenuService, App.MenuService>();
		services.AddScoped<App.Abstract.IMenuItemService, App.MenuItemService>();
		services.AddScoped<App.Abstract.IMenuSectionService, App.MenuSectionService>();
		services.AddScoped<App.Abstract.IMessageTypeService, App.MessageTypeService>();
		services.AddScoped<App.Abstract.IUserCredentialService, App.UserCredentialService>();
		services.AddScoped<App.Abstract.IUserTypeService, App.UserTypeService>();

		#endregion

		#region Core

		// Core Services
		services.AddScoped<Core.Abstract.IAdvertisementService, Core.AdvertisementService>();
		services.AddScoped<Core.Abstract.IAdvertisementPlanService, Core.AdvertisementPlanService>();
		services.AddScoped<Core.Abstract.IAdvertisementTypeService, Core.AdvertisementTypeService>();
		services.AddScoped<Core.Abstract.IAdvertismentImageService, Core.AdvertismentImageService>();
		services.AddScoped<Core.Abstract.IBusinessService, Core.BusinessService>();
		services.AddScoped<Core.Abstract.IBusinessActiveTimeService, Core.BusinessActiveTimeService>();
		services.AddScoped<Core.Abstract.IBusinessBranchService, Core.BusinessBranchService>();
		services.AddScoped<Core.Abstract.IBusinessContactService, Core.BusinessContactService>();
		services.AddScoped<Core.Abstract.IBusinessImageService, Core.BusinessImageService>();
		services.AddScoped<Core.Abstract.IBusinessKeywordService, Core.BusinessKeywordService>();
		services.AddScoped<Core.Abstract.IBusinessOwnerMessageService, Core.BusinessOwnerMessageService>();
		services.AddScoped<Core.Abstract.IBusinessOwnerProfileService, Core.BusinessOwnerProfileService>();
		services.AddScoped<Core.Abstract.IBusinessReviewService, Core.BusinessReviewService>();
		services.AddScoped<Core.Abstract.IBusinessVerificationCodeService, Core.BusinessVerificationCodeService>();
		services.AddScoped<Core.Abstract.IBusinessViewService, Core.BusinessViewService>();
		services.AddScoped<Core.Abstract.ICategoryService, Core.CategoryService>();
		services.AddScoped<Core.Abstract.ICityService, Core.CityService>();
		services.AddScoped<Core.Abstract.IContactTypeService, Core.ContactTypeService>();
		services.AddScoped<Core.Abstract.ICountryService, Core.CountryService>();
		services.AddScoped<Core.Abstract.IDailyViewReportService, Core.DailyViewReportService>();
		services.AddScoped<Core.Abstract.IDurationService, Core.DurationService>();
		services.AddScoped<Core.Abstract.IGenderService, Core.GenderService>();
		services.AddScoped<Core.Abstract.IIndustryService, Core.IndustryService>();
		services.AddScoped<Core.Abstract.IPlacementService, Core.PlacementService>();
		services.AddScoped<Core.Abstract.IPlanService, Core.PlanService>();
		services.AddScoped<Core.Abstract.IPromotionService, Core.PromotionService>();
		services.AddScoped<Core.Abstract.IProvinceService, Core.ProvinceService>();
		services.AddScoped<Core.Abstract.IRoleService, Core.RoleService>();
		services.AddScoped<Core.Abstract.IRolePermissionService, Core.RolePermissionService>();
		services.AddScoped<Core.Abstract.IStaffService, Core.StaffService>();
		services.AddScoped<Core.Abstract.IStaffPermissionService, Core.StaffPermissionService>();
		services.AddScoped<Core.Abstract.IStaffRoleService, Core.StaffRoleService>();
		services.AddScoped<Core.Abstract.IStaffRoleSuspensionService, Core.StaffRoleSuspensionService>();
		services.AddScoped<Core.Abstract.IStaffRoleSuspensionResolveService, Core.StaffRoleSuspensionResolveService>();
		services.AddScoped<Core.Abstract.IStatusService, Core.StatusService>();
		services.AddScoped<Core.Abstract.ISubCategoryService, Core.SubCategoryService>();
		services.AddScoped<Core.Abstract.ITestimonialService, Core.TestimonialService>();
		services.AddScoped<Core.Abstract.IUserMessageService, Core.UserMessageService>();
		services.AddScoped<Core.Abstract.IUserProfileService, Core.UserProfileService>();
		services.AddScoped<Core.Abstract.IVerificationTypeService, Core.VerificationTypeService>();
		services.AddScoped<Core.Abstract.IWeekDayService, Core.WeekDayService>();

		#endregion

		#region Infra

		// Infra Services
		services.AddScoped<Infra.Abstract.ICheckConstraintService, Infra.CheckConstraintService>();
		services.AddScoped<Infra.Abstract.IEntityService, Infra.EntityService>();
		services.AddScoped<Infra.Abstract.IExceptionBackendService, Infra.ExceptionBackendService>();
		services.AddScoped<Infra.Abstract.IExceptionProcedureService, Infra.ExceptionProcedureService>();
		services.AddScoped<Infra.Abstract.IHubMenuService, Infra.HubMenuService>();
		services.AddScoped<Infra.Abstract.IMessageTypeService, Infra.MessageTypeService>();
		services.AddScoped<Infra.Abstract.IRecordLogService, Infra.RecordLogService>();
		services.AddScoped<Infra.Abstract.IResultMessageService, Infra.ResultMessageService>();

		#endregion

		#region Trade

		// Trade Services
		services.AddScoped<Trade.Abstract.IApplyDiscountCreditService, Trade.ApplyDiscountCreditService>();
		services.AddScoped<Trade.Abstract.IDiscountService, Trade.DiscountService>();
		services.AddScoped<Trade.Abstract.IDiscountCreditService, Trade.DiscountCreditService>();
		services.AddScoped<Trade.Abstract.IDiscountTypeService, Trade.DiscountTypeService>();
		services.AddScoped<Trade.Abstract.IInvoiceService, Trade.InvoiceService>();
		services.AddScoped<Trade.Abstract.IPaymentService, Trade.PaymentService>();
		services.AddScoped<Trade.Abstract.IPaymentStatusService, Trade.PaymentStatusService>();
		services.AddScoped<Trade.Abstract.IPaymentTypeService, Trade.PaymentTypeService>();
		services.AddScoped<Trade.Abstract.IRefundService, Trade.RefundService>();

		#endregion

	}
}
