
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class VerificationType : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "VerificationType", "انواع تایید", "core/verificationtype");

    #region Constructor
    public VerificationType() : this(0)
    {

    }

    public VerificationType(int id) : this(id, default)
    {

    }

    public VerificationType(int id, byte[] timeStamp) : base(id, timeStamp, VerificationType.Informer)
    {

    }

    protected VerificationType(int id, byte[] timeStamp, Info info) : base(id, timeStamp, VerificationType.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public int? Id { get; set; }
	
	public string Title { get; set; }

	#endregion

    #region    List Of ....

	public List<BusinessVerificationCode> ListOfBusinessVerificationCode { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate();
    }
}
