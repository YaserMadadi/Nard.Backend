
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Status : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Status", "وضعیت های پرداخت", "core/status");

    #region Constructor
    public Status() : this(0)
    {

    }

    public Status(int id) : this(id, default)
    {

    }

    public Status(int id, byte[] timeStamp) : base(id, timeStamp, Status.Informer)
    {

    }

    protected Status(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Status.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public string Description { get; set; }

	#endregion

    #region    List Of ....

	public List<AdvertisementPlan> ListOfAdvertisementPlan { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate();
    }
}
