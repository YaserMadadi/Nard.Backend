
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessKeyword : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessKeyword", "کلمات کلیدی بیزینس", "core/businesskeyword");

    #region Constructor
    public BusinessKeyword() : this(0)
    {

    }

    public BusinessKeyword(int id) : this(id, default)
    {

    }

    public BusinessKeyword(int id, byte[] timeStamp) : base(id, timeStamp, BusinessKeyword.Informer)
    {

    }

    protected BusinessKeyword(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessKeyword.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Business Business { get; set; }
	
	public string Keyword { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Business.Validate() &&
				Keyword.Validate() &&
				IsActive.Validate();
    }
}
