
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class DailyViewReport : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "DailyViewReport", "بازدید روزانه", "core/dailyviewreport");

    #region Constructor
    public DailyViewReport() : this(0)
    {

    }

    public DailyViewReport(int id) : this(id, default)
    {

    }

    public DailyViewReport(int id, byte[] timeStamp) : base(id, timeStamp, DailyViewReport.Informer)
    {

    }

    protected DailyViewReport(int id, byte[] timeStamp, Info info) : base(id, timeStamp, DailyViewReport.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Business Business { get; set; }
	
    public DateOnly? Date { get; set; }
	
    public short? ViewCount { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Business.Validate() &&
				Date.Validate() &&
				ViewCount.Validate();
    }
}
