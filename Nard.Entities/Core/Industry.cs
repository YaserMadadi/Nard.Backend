
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Industry : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Industry", "صنعت", "core/industry");

    #region Constructor
    public Industry() : this(0)
    {

    }

    public Industry(int id) : this(id, default)
    {

    }

    public Industry(int id, byte[] timeStamp) : base(id, timeStamp, Industry.Informer)
    {

    }

    protected Industry(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Industry.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public SubCategory SubCategory { get; set; }
	
	public string Title { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Business> ListOfBusiness { get; set; } = new();

	public List<Testimonial> ListOfTestimonial { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return SubCategory.Validate() &&
				Title.Validate() &&
				IsActive.Validate();
    }
}
