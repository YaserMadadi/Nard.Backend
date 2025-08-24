
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class UserProfile : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "UserProfile", "پروفایل کاربر", "core/userprofile");

    #region Constructor
    public UserProfile() : this(0)
    {

    }

    public UserProfile(int id) : this(id, default)
    {

    }

    public UserProfile(int id, byte[] timeStamp) : base(id, timeStamp, UserProfile.Informer)
    {

    }

    protected UserProfile(int id, byte[] timeStamp, Info info) : base(id, timeStamp, UserProfile.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Gender Gender { get; set; }
	
	public string FirstName { get; set; }
	
	public string LastName { get; set; }
	
	public string CountryCode { get; set; }
	
	public string PhoneNumber { get; set; }
	
	public bool? PhoneNumberIsVerified { get; set; }

	#endregion

    #region    List Of ....

	public List<BusinessReview> ListOfBusinessReview { get; set; } = new();

	public List<UserMessage> ListOfUserMessage { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Gender.Validate() &&
				FirstName.Validate() &&
				LastName.Validate() &&
				CountryCode.Validate() &&
				PhoneNumber.Validate() &&
				PhoneNumberIsVerified.Validate();
    }
}
