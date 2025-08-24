
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Duration : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Duration", "مدت زمان", "core/duration");

    #region Constructor
    public Duration() : this(0)
    {

    }

    public Duration(int id) : this(id, default)
    {

    }

    public Duration(int id, byte[] timeStamp) : base(id, timeStamp, Duration.Informer)
    {

    }

    protected Duration(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Duration.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
    public short? DayCount { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Plan> ListOfPlan { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				DayCount.Validate() &&
				IsActive.Validate();
    }
}
