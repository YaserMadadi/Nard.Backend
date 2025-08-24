
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class AdvertisementType : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "AdvertisementType", "نوع آگهی", "core/advertisementtype");

    #region Constructor
    public AdvertisementType() : this(0)
    {

    }

    public AdvertisementType(int id) : this(id, default)
    {

    }

    public AdvertisementType(int id, byte[] timeStamp) : base(id, timeStamp, AdvertisementType.Informer)
    {

    }

    protected AdvertisementType(int id, byte[] timeStamp, Info info) : base(id, timeStamp, AdvertisementType.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Plan> ListOfPlan { get; set; } = new();

	public List<Promotion> ListOfPromotion { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				IsActive.Validate();
    }
}
