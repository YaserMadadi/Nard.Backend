
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class SubCategory : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "SubCategory", "زیرگروه بیزینس", "core/subcategory");

    #region Constructor
    public SubCategory() : this(0)
    {

    }

    public SubCategory(int id) : this(id, default)
    {

    }

    public SubCategory(int id, byte[] timeStamp) : base(id, timeStamp, SubCategory.Informer)
    {

    }

    protected SubCategory(int id, byte[] timeStamp, Info info) : base(id, timeStamp, SubCategory.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Category Category { get; set; }
	
	public string Title { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Industry> ListOfIndustry { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Category.Validate() &&
				Title.Validate() &&
				IsActive.Validate();
    }
}
