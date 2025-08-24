
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Infra;

public class LinkedEntityMenuItem : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Infra", "LinkedEntityMenuItem", "Linked Entity Menu Item", "infra/linkedentitymenuitem");

    #region Constructor
    public LinkedEntityMenuItem() : this(0)
    {

    }

    public LinkedEntityMenuItem(int id) : this(id, default)
    {

    }

    public LinkedEntityMenuItem(int id, byte[] timeStamp) : base(id, timeStamp, LinkedEntityMenuItem.Informer)
    {

    }

    protected LinkedEntityMenuItem(int id, byte[] timeStamp, Info info) : base(id, timeStamp, LinkedEntityMenuItem.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Entity Entity { get; set; }
	
	public string Title { get; set; }
	
	public string Url { get; set; }
	
	public bool? IsActive { get; set; }
	
	public string Descriptor { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Entity.Validate() &&
				Title.Validate() &&
				Url.Validate() &&
				IsActive.Validate() &&
				Descriptor.Validate();
    }
}
