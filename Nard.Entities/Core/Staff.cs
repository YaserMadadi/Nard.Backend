
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Staff : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Staff", "پرسنل", "core/staff");

    #region Constructor
    public Staff() : this(0)
    {

    }

    public Staff(int id) : this(id, default)
    {

    }

    public Staff(int id, byte[] timeStamp) : base(id, timeStamp, Staff.Informer)
    {

    }

    protected Staff(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Staff.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public App.UserCredential UserCredential { get; set; }
	
    public Gender Gender { get; set; }
	
	public string FirstName { get; set; }
	
	public string LastName { get; set; }
	
	public string Email { get; set; }

	#endregion

    #region    List Of ....

	public List<StaffPermission> ListOfStaffPermission { get; set; } = new();

	public List<StaffRole> ListOfStaffRole { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return UserCredential.Validate() &&
				Gender.Validate() &&
				FirstName.Validate() &&
				LastName.Validate() &&
				Email.Validate();
    }
}
