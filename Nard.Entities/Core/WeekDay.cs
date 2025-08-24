
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class WeekDay : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "WeekDay", "Week Day", "core/weekday");

    #region Constructor
    public WeekDay() : this(0)
    {

    }

    public WeekDay(int id) : this(id, default)
    {

    }

    public WeekDay(int id, byte[] timeStamp) : base(id, timeStamp, WeekDay.Informer)
    {

    }

    protected WeekDay(int id, byte[] timeStamp, Info info) : base(id, timeStamp, WeekDay.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public string EnglishTitle { get; set; }

	#endregion

    #region    List Of ....

	public List<BusinessActiveTime> ListOfBusinessActiveTime { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				EnglishTitle.Validate();
    }
}
