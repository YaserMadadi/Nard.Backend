
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class UserVerificationCode : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("core", "userVerificationCode", "کد تایید کاربر");

    #region Constructor
    public UserVerificationCode() : this(0)
    {

    }

    public UserVerificationCode(int id) : this(id, default)
    {

    }

    public UserVerificationCode(int id, byte[] timeStamp) : base(id, timeStamp, UserVerificationCode.Informer)
    {

    }

    protected UserVerificationCode(int id, byte[] timeStamp, Info info) : base(id, timeStamp, UserVerificationCode.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Core.UserVerificationCode UserProfile { get; set; }
	
	public string Code { get; set; }
	
	public DateTime? GenerateTime { get; set; }
	
	public DateTime? ExpireTime { get; set; }

	#endregion

    #region    List Of Related Entities

	#endregion

    
    public override bool Validate()
    {
        return UserProfile.Validate() &&
				Code.Validate() &&
				GenerateTime.Validate() &&
				ExpireTime.Validate();
    }
}
