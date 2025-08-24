
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessImage : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessImage", "Business Image", "core/businessimage");

    #region Constructor
    public BusinessImage() : this(0)
    {

    }

    public BusinessImage(int id) : this(id, default)
    {

    }

    public BusinessImage(int id, byte[] timeStamp) : base(id, timeStamp, BusinessImage.Informer)
    {

    }

    protected BusinessImage(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessImage.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Business Business { get; set; }
	
	public string ImageUrl { get; set; }
	
    public int? Size { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Business.Validate() &&
				ImageUrl.Validate() &&
				Size.Validate() &&
				IsActive.Validate();
    }
}
