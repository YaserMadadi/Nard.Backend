
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class AdvertisementPlan : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "AdvertisementPlan", "پلن آگهی", "core/advertisementplan");

    #region Constructor
    public AdvertisementPlan() : this(0)
    {

    }

    public AdvertisementPlan(int id) : this(id, default)
    {

    }

    public AdvertisementPlan(int id, byte[] timeStamp) : base(id, timeStamp, AdvertisementPlan.Informer)
    {

    }

    protected AdvertisementPlan(int id, byte[] timeStamp, Info info) : base(id, timeStamp, AdvertisementPlan.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Advertisement Advertisement { get; set; }
	
    public Plan Plan { get; set; }
	
	public DateTime? StartTime { get; set; }
	
	public DateTime? ExpireTime { get; set; }
	
    public Promotion Promotion { get; set; }
	
	public DateTime? PromotedExpireTime { get; set; }
	
    public Status Status { get; set; }

	#endregion

    #region    List Of ....

	public List<Trade.Invoice> ListOfInvoice { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Advertisement.Validate() &&
				Plan.Validate() &&
				StartTime.Validate() &&
				ExpireTime.Validate() &&
				Promotion.Validate() &&
				PromotedExpireTime.Validate() &&
				Status.Validate();
    }
}
