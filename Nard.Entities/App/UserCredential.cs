
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.App;

public class UserCredential : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("App", "UserCredential", "اطلاعات امنیتی", "app/usercredential");

    #region Constructor
    public UserCredential() : this(0)
    {

    }

    public UserCredential(int id) : this(id, default)
    {

    }

    public UserCredential(int id, byte[] timeStamp) : base(id, timeStamp, UserCredential.Informer)
    {

    }

    protected UserCredential(int id, byte[] timeStamp, Info info) : base(id, timeStamp, UserCredential.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Email { get; set; }
	
	public byte[] Password { get; set; }
	
	public byte[] Salt { get; set; }
	
	public bool? IsVerified { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Core.BusinessOwnerProfile> ListOfBusinessOwnerProfile { get; set; } = new();

	public List<CredentialConfirmation> ListOfCredentialConfirmation { get; set; } = new();

	public List<Core.Staff> ListOfStaff { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Email.Validate() &&
				Password.Validate() &&
				Salt.Validate() &&
				IsVerified.Validate() &&
				IsActive.Validate();
    }
}
