
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessReview : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessReview", "بازخورد بیزینس", "core/businessreview");

    #region Constructor
    public BusinessReview() : this(0)
    {

    }

    public BusinessReview(int id) : this(id, default)
    {

    }

    public BusinessReview(int id, byte[] timeStamp) : base(id, timeStamp, BusinessReview.Informer)
    {

    }

    protected BusinessReview(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessReview.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public UserProfile UserProfile { get; set; }
	
    public Business Business { get; set; }
	
	public DateTime? DateTime { get; set; }
	
    public decimal? Rate { get; set; }
	
	public string Comment { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return UserProfile.Validate() &&
				Business.Validate() &&
				DateTime.Validate() &&
				Rate.Validate();
    }
}
