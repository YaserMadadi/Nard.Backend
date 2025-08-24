
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class AdvertismentImage : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "AdvertismentImage", "Advertisment Image", "core/advertismentimage");

    #region Constructor
    public AdvertismentImage() : this(0)
    {

    }

    public AdvertismentImage(int id) : this(id, default)
    {

    }

    public AdvertismentImage(int id, byte[] timeStamp) : base(id, timeStamp, AdvertismentImage.Informer)
    {

    }

    protected AdvertismentImage(int id, byte[] timeStamp, Info info) : base(id, timeStamp, AdvertismentImage.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Advertisement Advertisement { get; set; }
	
	public string ImageUrl { get; set; }
	
    public int? Size { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Advertisement.Validate() &&
				ImageUrl.Validate() &&
				Size.Validate() &&
				IsActive.Validate();
    }
}
