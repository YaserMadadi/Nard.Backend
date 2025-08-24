
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Placement : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Placement", "جایگاه تبلیغ", "core/placement");

    #region Constructor
    public Placement() : this(0)
    {

    }

    public Placement(int id) : this(id, default)
    {

    }

    public Placement(int id, byte[] timeStamp) : base(id, timeStamp, Placement.Informer)
    {

    }

    protected Placement(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Placement.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
    public byte? MinValue { get; set; }
	
    public byte? MaxValue { get; set; }
	
	public string Description { get; set; }

	#endregion

    #region    List Of ....

	public List<Plan> ListOfPlan { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				MinValue.Validate() &&
				MaxValue.Validate();
    }
}
