
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.App;

public class MenuItem : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("App", "MenuItem", "منو آیتم", "app/menuitem");

    #region Constructor
    public MenuItem() : this(0)
    {

    }

    public MenuItem(int id) : this(id, default)
    {

    }

    public MenuItem(int id, byte[] timeStamp) : base(id, timeStamp, MenuItem.Informer)
    {

    }

    protected MenuItem(int id, byte[] timeStamp, Info info) : base(id, timeStamp, MenuItem.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Name { get; set; }
	
    public Menu Menu { get; set; }
	
	public string Url { get; set; }
	
	public string Icon { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Name.Validate() &&
				Menu.Validate() &&
				Url.Validate() &&
				Icon.Validate() &&
				IsActive.Validate();
    }
}
