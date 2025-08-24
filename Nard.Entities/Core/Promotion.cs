
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Promotion : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Promotion", "طرح تشویقی", "core/promotion");

    #region Constructor
    public Promotion() : this(0)
    {

    }

    public Promotion(int id) : this(id, default)
    {

    }

    public Promotion(int id, byte[] timeStamp) : base(id, timeStamp, Promotion.Informer)
    {

    }

    protected Promotion(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Promotion.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public AdvertisementType AdvertisementType { get; set; }
	
	public string Title { get; set; }
	
    public DateOnly? From { get; set; }
	
    public DateOnly? To { get; set; }
	
    public byte? ExtraDurationFactor { get; set; }
	
	public bool? IsActive { get; set; }
	
	public string Description { get; set; }

	#endregion

    #region    List Of ....

	public List<AdvertisementPlan> ListOfAdvertisementPlan { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return AdvertisementType.Validate() &&
				Title.Validate() &&
				From.Validate() &&
				To.Validate() &&
				ExtraDurationFactor.Validate() &&
				IsActive.Validate();
    }
}
