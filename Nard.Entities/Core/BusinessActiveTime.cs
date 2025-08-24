
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessActiveTime : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessActiveTime", "Business Active Time", "core/businessactivetime");

    #region Constructor
    public BusinessActiveTime() : this(0)
    {

    }

    public BusinessActiveTime(int id) : this(id, default)
    {

    }

    public BusinessActiveTime(int id, byte[] timeStamp) : base(id, timeStamp, BusinessActiveTime.Informer)
    {

    }

    protected BusinessActiveTime(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessActiveTime.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Business Business { get; set; }
	
    public WeekDay WeekDay { get; set; }
	
    public TimeOnly? From { get; set; }
	
    public TimeOnly? To { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Business.Validate() &&
				WeekDay.Validate() &&
				From.Validate() &&
				To.Validate() &&
				IsActive.Validate();
    }
}
