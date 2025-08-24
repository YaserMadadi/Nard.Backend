
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Role : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Role", "گروه کاربری", "core/role");

    #region Constructor
    public Role() : this(0)
    {

    }

    public Role(int id) : this(id, default)
    {

    }

    public Role(int id, byte[] timeStamp) : base(id, timeStamp, Role.Informer)
    {

    }

    protected Role(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Role.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public string Description { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<RolePermission> ListOfRolePermission { get; set; } = new();

	public List<StaffRole> ListOfStaffRole { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				IsActive.Validate();
    }
}
