
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class RolePermission : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "RolePermission", "مجوز گروه کاربری", "core/rolepermission");

    #region Constructor
    public RolePermission() : this(0)
    {

    }

    public RolePermission(int id) : this(id, default)
    {

    }

    public RolePermission(int id, byte[] timeStamp) : base(id, timeStamp, RolePermission.Informer)
    {

    }

    protected RolePermission(int id, byte[] timeStamp, Info info) : base(id, timeStamp, RolePermission.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Role Role { get; set; }
	
    public Infra.Entity Entity { get; set; }
	
	public bool? AddPermission { get; set; }
	
	public bool? EditPermission { get; set; }
	
	public bool? DeletePermission { get; set; }
	
	public bool? ViewPermission { get; set; }
	
	public bool? IsActive { get; set; }
	
	public string Description { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Role.Validate() &&
				Entity.Validate() &&
				AddPermission.Validate() &&
				EditPermission.Validate() &&
				DeletePermission.Validate() &&
				ViewPermission.Validate() &&
				IsActive.Validate();
    }
}
