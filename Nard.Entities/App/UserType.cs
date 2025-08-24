
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.App;

public class UserType : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("App", "UserType", "نوع دسترسی", "app/usertype");

    #region Constructor
    public UserType() : this(0)
    {

    }

    public UserType(int id) : this(id, default)
    {

    }

    public UserType(int id, byte[] timeStamp) : base(id, timeStamp, UserType.Informer)
    {

    }

    protected UserType(int id, byte[] timeStamp, Info info) : base(id, timeStamp, UserType.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public string Description { get; set; }

	#endregion

    #region    List Of ....

	public List<MenuSection> ListOfMenuSection { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate();
    }
}
