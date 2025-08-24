
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Category : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Category", "گروه بیزینس", "core/category");

    #region Constructor
    public Category() : this(0)
    {

    }

    public Category(int id) : this(id, default)
    {

    }

    public Category(int id, byte[] timeStamp) : base(id, timeStamp, Category.Informer)
    {

    }

    protected Category(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Category.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public string Description { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<SubCategory> ListOfSubCategory { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				IsActive.Validate();
    }
}
