
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.App;

public class MenuSection : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("App", "MenuSection", "گروه منو", "app/menusection");

    #region Constructor
    public MenuSection() : this(0)
    {

    }

    public MenuSection(int id) : this(id, default)
    {

    }

    public MenuSection(int id, byte[] timeStamp) : base(id, timeStamp, MenuSection.Informer)
    {

    }

    protected MenuSection(int id, byte[] timeStamp, Info info) : base(id, timeStamp, MenuSection.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Name { get; set; }
	
    public UserType UserType { get; set; }

	#endregion

    #region    List Of ....

	public List<Menu> ListOfMenu { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Name.Validate() &&
				UserType.Validate();
    }
}
