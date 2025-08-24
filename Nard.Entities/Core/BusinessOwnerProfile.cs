
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessOwnerProfile : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessOwnerProfile", "پروفایل صاحب بیزینس", "core/businessownerprofile");

    #region Constructor
    public BusinessOwnerProfile() : this(0)
    {

    }

    public BusinessOwnerProfile(int id) : this(id, default)
    {

    }

    public BusinessOwnerProfile(int id, byte[] timeStamp) : base(id, timeStamp, BusinessOwnerProfile.Informer)
    {

    }

    protected BusinessOwnerProfile(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessOwnerProfile.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public App.UserCredential UserCredential { get; set; }
	
    public int? Code { get; set; }
	
    public Gender Gender { get; set; }
	
	public string FirstName { get; set; }
	
	public string LastName { get; set; }
	
	public string Email { get; set; }
	
	public string PhoneNumber { get; set; }
	
	public string AboutMe { get; set; }
	
	public bool? EmailIsVerified { get; set; }
	
	public bool? PhoneNumberIsVerified { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Business> ListOfBusiness { get; set; } = new();

	public List<BusinessOwnerMessage> ListOfBusinessOwnerMessage { get; set; } = new();

	public List<BusinessVerificationCode> ListOfBusinessVerificationCode { get; set; } = new();

	public List<Trade.DiscountCredit> ListOfDiscountCredit { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return UserCredential.Validate() &&
				Code.Validate() &&
				Gender.Validate() &&
				FirstName.Validate() &&
				LastName.Validate() &&
				Email.Validate() &&
				PhoneNumber.Validate() &&
				AboutMe.Validate() &&
				EmailIsVerified.Validate() &&
				PhoneNumberIsVerified.Validate() &&
				IsActive.Validate();
    }
}
