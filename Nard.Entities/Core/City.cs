
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class City : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "City", "شهر", "core/city");

    #region Constructor
    public City() : this(0)
    {

    }

    public City(int id) : this(id, default)
    {

    }

    public City(int id, byte[] timeStamp) : base(id, timeStamp, City.Informer)
    {

    }

    protected City(int id, byte[] timeStamp, Info info) : base(id, timeStamp, City.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Province Province { get; set; }
	
	public string Title { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Business> ListOfBusiness { get; set; } = new();

	public List<BusinessBranch> ListOfBusinessBranch { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Province.Validate() &&
				Title.Validate() &&
				IsActive.Validate();
    }
}
