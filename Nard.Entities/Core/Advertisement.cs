
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Advertisement : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Advertisement", "آگهی", "core/advertisement");

    #region Constructor
    public Advertisement() : this(0)
    {

    }

    public Advertisement(int id) : this(id, default)
    {

    }

    public Advertisement(int id, byte[] timeStamp) : base(id, timeStamp, Advertisement.Informer)
    {

    }

    protected Advertisement(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Advertisement.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Business Business { get; set; }
	
	public string Title { get; set; }
	
	public string TagLine { get; set; }
	
	public string Description { get; set; }
	
	public bool? IsFinal { get; set; }
	
	public bool? IsPaid { get; set; }

	#endregion

    #region    List Of ....

	public List<AdvertisementPlan> ListOfAdvertisementPlan { get; set; } = new();

	public List<AdvertismentImage> ListOfAdvertismentImage { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Business.Validate() &&
				Title.Validate() &&
				TagLine.Validate() &&
				IsFinal.Validate() &&
				IsPaid.Validate();
    }
}
