
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Infra;

public class QuickAddMenuItem : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Infra", "QuickAddMenuItem", "Quick Add Menu Item", "infra/quickaddmenuitem");

    #region Constructor
    public QuickAddMenuItem() : this(0)
    {

    }

    public QuickAddMenuItem(int id) : this(id, default)
    {

    }

    public QuickAddMenuItem(int id, byte[] timeStamp) : base(id, timeStamp, QuickAddMenuItem.Informer)
    {

    }

    protected QuickAddMenuItem(int id, byte[] timeStamp, Info info) : base(id, timeStamp, QuickAddMenuItem.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Entity Entity { get; set; }
	
	public string Title { get; set; }
	
	public string MethodName { get; set; }
	
	public bool? IsActive { get; set; }
	
	public string Descriptor { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Entity.Validate() &&
				Title.Validate() &&
				MethodName.Validate() &&
				IsActive.Validate() &&
				Descriptor.Validate();
    }
}
