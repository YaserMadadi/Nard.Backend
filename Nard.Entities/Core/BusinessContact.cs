
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessContact : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessContact", "کانال ارتباطی بیزینس", "core/businesscontact");

    #region Constructor
    public BusinessContact() : this(0)
    {

    }

    public BusinessContact(int id) : this(id, default)
    {

    }

    public BusinessContact(int id, byte[] timeStamp) : base(id, timeStamp, BusinessContact.Informer)
    {

    }

    protected BusinessContact(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessContact.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Business Business { get; set; }
	
    public ContactType ContactType { get; set; }
	
	public string Value { get; set; }
	
	public bool? IsVisible { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Business.Validate() &&
				ContactType.Validate() &&
				Value.Validate() &&
				IsVisible.Validate();
    }
}
