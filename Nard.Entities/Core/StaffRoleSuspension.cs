
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class StaffRoleSuspension : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "StaffRoleSuspension", "تعلیق عضویت در گروه", "core/staffrolesuspension");

    #region Constructor
    public StaffRoleSuspension() : this(0)
    {

    }

    public StaffRoleSuspension(int id) : this(id, default)
    {

    }

    public StaffRoleSuspension(int id, byte[] timeStamp) : base(id, timeStamp, StaffRoleSuspension.Informer)
    {

    }

    protected StaffRoleSuspension(int id, byte[] timeStamp, Info info) : base(id, timeStamp, StaffRoleSuspension.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public StaffRole StaffRole { get; set; }
	
	public DateTime? Time { get; set; }
	
	public string Description { get; set; }
	
	public bool? IsSolved { get; set; }

	#endregion

    #region    List Of ....

	public List<StaffRoleSuspensionResolve> ListOfStaffRoleSuspensionResolve { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return StaffRole.Validate() &&
				Time.Validate() &&
				IsSolved.Validate();
    }
}
