
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessView : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessView", "آمار بازدید", "core/businessview");

    #region Constructor
    public BusinessView() : this(0)
    {

    }

    public BusinessView(int id) : this(id, default)
    {

    }

    public BusinessView(int id, byte[] timeStamp) : base(id, timeStamp, BusinessView.Informer)
    {

    }

    protected BusinessView(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessView.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Business Business { get; set; }
	
    public DateOnly? Date { get; set; }
	
    public TimeOnly? Time { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Business.Validate() &&
				Date.Validate() &&
				Time.Validate();
    }
}
