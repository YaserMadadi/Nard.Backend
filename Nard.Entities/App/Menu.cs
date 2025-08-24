
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.App;

public class Menu : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("App", "Menu", "منو", "app/menu");

    #region Constructor
    public Menu() : this(0)
    {

    }

    public Menu(int id) : this(id, default)
    {

    }

    public Menu(int id, byte[] timeStamp) : base(id, timeStamp, Menu.Informer)
    {

    }

    protected Menu(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Menu.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Name { get; set; }
	
    public MenuSection MenuSection { get; set; }
	
	public string Icon { get; set; }
	
	public string Url { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<MenuItem> ListOfMenuItem { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Name.Validate() &&
				MenuSection.Validate() &&
				Icon.Validate() &&
				Url.Validate() &&
				IsActive.Validate();
    }
}
