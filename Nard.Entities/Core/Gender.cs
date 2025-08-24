
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Gender : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Gender", "جنسیت", "core/gender");

    #region Constructor
    public Gender() : this(0)
    {

    }

    public Gender(int id) : this(id, default)
    {

    }

    public Gender(int id, byte[] timeStamp) : base(id, timeStamp, Gender.Informer)
    {

    }

    protected Gender(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Gender.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public string Prefix { get; set; }

	#endregion

    #region    List Of ....

	public List<BusinessOwnerProfile> ListOfBusinessOwnerProfile { get; set; } = new();

	public List<Staff> ListOfStaff { get; set; } = new();

	public List<UserProfile> ListOfUserProfile { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				Prefix.Validate();
    }
}
