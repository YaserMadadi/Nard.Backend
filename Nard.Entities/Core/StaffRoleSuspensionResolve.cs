
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class StaffRoleSuspensionResolve : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "StaffRoleSuspensionResolve", "رفع تعلیق عضویت", "core/staffrolesuspensionresolve");

    #region Constructor
    public StaffRoleSuspensionResolve() : this(0)
    {

    }

    public StaffRoleSuspensionResolve(int id) : this(id, default)
    {

    }

    public StaffRoleSuspensionResolve(int id, byte[] timeStamp) : base(id, timeStamp, StaffRoleSuspensionResolve.Informer)
    {

    }

    protected StaffRoleSuspensionResolve(int id, byte[] timeStamp, Info info) : base(id, timeStamp, StaffRoleSuspensionResolve.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public StaffRoleSuspension StaffRoleSuspension { get; set; }
	
	public DateTime? Time { get; set; }
	
	public string Description { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return StaffRoleSuspension.Validate() &&
				Time.Validate();
    }
}
