
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessBranch : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessBranch", "شعب بیزینس", "core/businessbranch");

    #region Constructor
    public BusinessBranch() : this(0)
    {

    }

    public BusinessBranch(int id) : this(id, default)
    {

    }

    public BusinessBranch(int id, byte[] timeStamp) : base(id, timeStamp, BusinessBranch.Informer)
    {

    }

    protected BusinessBranch(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessBranch.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Business Business { get; set; }
	
    public City City { get; set; }
	
	public string Address { get; set; }
	
	public string PostalCode { get; set; }
	
	public string GoogleMap { get; set; }
	
	public string PhoneNumber { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Business.Validate() &&
				City.Validate() &&
				Address.Validate() &&
				PostalCode.Validate() &&
				GoogleMap.Validate() &&
				PhoneNumber.Validate();
    }
}
