
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.App;

public class MenuType : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("app", "menuType", "نوع دسترسی");

    #region Constructor
    public MenuType() : this(0)
    {

    }

    public MenuType(int id) : this(id, default)
    {

    }

    public MenuType(int id, byte[] timeStamp) : base(id, timeStamp, MenuType.Informer)
    {

    }

    protected MenuType(int id, byte[] timeStamp, Info info) : base(id, timeStamp, MenuType.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public string Description { get; set; }

	#endregion

    #region    List Of Related Entities

	

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate();
    }
}
