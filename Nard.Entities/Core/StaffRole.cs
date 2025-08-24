
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class StaffRole : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "StaffRole", "گروه های کاربری پرسنل", "core/staffrole");

    #region Constructor
    public StaffRole() : this(0)
    {

    }

    public StaffRole(int id) : this(id, default)
    {

    }

    public StaffRole(int id, byte[] timeStamp) : base(id, timeStamp, StaffRole.Informer)
    {

    }

    protected StaffRole(int id, byte[] timeStamp, Info info) : base(id, timeStamp, StaffRole.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Staff Staff { get; set; }
	
    public Role Role { get; set; }
	
	public bool? IsSuspend { get; set; }
	
	public DateTime? AssignDate { get; set; }

	#endregion

    #region    List Of ....

	public List<StaffRoleSuspension> ListOfStaffRoleSuspension { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Staff.Validate() &&
				Role.Validate() &&
				IsSuspend.Validate() &&
				AssignDate.Validate();
    }
}
