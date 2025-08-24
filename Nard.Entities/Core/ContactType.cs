
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class ContactType : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "ContactType", "نوع کانال ارتباطی", "core/contacttype");

    #region Constructor
    public ContactType() : this(0)
    {

    }

    public ContactType(int id) : this(id, default)
    {

    }

    public ContactType(int id, byte[] timeStamp) : base(id, timeStamp, ContactType.Informer)
    {

    }

    protected ContactType(int id, byte[] timeStamp, Info info) : base(id, timeStamp, ContactType.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }

	#endregion

    #region    List Of ....

	public List<BusinessContact> ListOfBusinessContact { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate();
    }
}
