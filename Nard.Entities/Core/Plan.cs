
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Plan : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Plan", "تعرفه درج آگهی", "core/plan");

    #region Constructor
    public Plan() : this(0)
    {

    }

    public Plan(int id) : this(id, default)
    {

    }

    public Plan(int id, byte[] timeStamp) : base(id, timeStamp, Plan.Informer)
    {

    }

    protected Plan(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Plan.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
    public AdvertisementType AdvertisementType { get; set; }
	
    public Placement Placement { get; set; }
	
    public Duration Duration { get; set; }
	
    public decimal? Price { get; set; }
	
    public decimal? PricePerDay { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<AdvertisementPlan> ListOfAdvertisementPlan { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				AdvertisementType.Validate() &&
				Placement.Validate() &&
				Duration.Validate() &&
				Price.Validate() &&
				PricePerDay.Validate() &&
				IsActive.Validate();
    }
}
