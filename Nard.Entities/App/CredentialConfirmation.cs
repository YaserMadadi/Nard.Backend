
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.App;

public class CredentialConfirmation : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("App", "CredentialConfirmation", "Credential Confirmation", "app/credentialconfirmation");

    #region Constructor
    public CredentialConfirmation() : this(0)
    {

    }

    public CredentialConfirmation(int id) : this(id, default)
    {

    }

    public CredentialConfirmation(int id, byte[] timeStamp) : base(id, timeStamp, CredentialConfirmation.Informer)
    {

    }

    protected CredentialConfirmation(int id, byte[] timeStamp, Info info) : base(id, timeStamp, CredentialConfirmation.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public UserCredential UserCredential { get; set; }
	
	public string Code { get; set; }
	
	public DateTime? CreationTime { get; set; }
	
	public DateTime? ExpireTime { get; set; }
	
	public bool? IsDone { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return UserCredential.Validate() &&
				Code.Validate() &&
				CreationTime.Validate() &&
				ExpireTime.Validate() &&
				IsDone.Validate();
    }
}
