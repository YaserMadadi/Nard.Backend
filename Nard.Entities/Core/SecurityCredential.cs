
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class SecurityCredential : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("core", "securityCredential", "اطلاعات امنیتی");

    #region Constructor
    public SecurityCredential() : this(0)
    {

    }

    public SecurityCredential(int id) : this(id, default)
    {

    }

    public SecurityCredential(int id, byte[] timeStamp) : base(id, timeStamp, SecurityCredential.Informer)
    {

    }

    protected SecurityCredential(int id, byte[] timeStamp, Info info) : base(id, timeStamp, SecurityCredential.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Core.SecurityCredential BusinessOwnerProfile { get; set; }
	
	public byte[] Password { get; set; }
	
	public byte[] Salt { get; set; }

	#endregion

    #region    List Of Related Entities

	#endregion

    
    public override bool Validate()
    {
        return BusinessOwnerProfile.Validate() &&
				Password.Validate() &&
				Salt.Validate();
    }
}
