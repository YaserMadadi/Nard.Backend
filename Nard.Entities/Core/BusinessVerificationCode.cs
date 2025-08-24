
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessVerificationCode : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessVerificationCode", "Business Verification Code", "core/businessverificationcode");

    #region Constructor
    public BusinessVerificationCode() : this(0)
    {

    }

    public BusinessVerificationCode(int id) : this(id, default)
    {

    }

    public BusinessVerificationCode(int id, byte[] timeStamp) : base(id, timeStamp, BusinessVerificationCode.Informer)
    {

    }

    protected BusinessVerificationCode(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessVerificationCode.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public BusinessOwnerProfile BusinessOwnerProfile { get; set; }
	
    public VerificationType VerificationType { get; set; }
	
	public string Code { get; set; }
	
	public DateTime? GenerateTime { get; set; }
	
	public DateTime? ExpireTime { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return BusinessOwnerProfile.Validate() &&
				VerificationType.Validate() &&
				Code.Validate() &&
				GenerateTime.Validate() &&
				ExpireTime.Validate();
    }
}
