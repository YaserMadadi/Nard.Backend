
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Trade;

public class Discount : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Trade", "Discount", "تخفیفات", "trade/discount");

    #region Constructor
    public Discount() : this(0)
    {

    }

    public Discount(int id) : this(id, new byte[0])
    {

    }

    public Discount(int id, byte[] timeStamp) : base(id, timeStamp, Discount.Informer)
    {

    }

    protected Discount(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Discount.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public string Description { get; set; }
	
    public DiscountType DiscountType { get; set; }
	
    public decimal? Value { get; set; }

	#endregion

    #region    List Of ....

	public List<DiscountCredit> ListOfDiscountCredit { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				DiscountType.Validate() &&
				Value.Validate();
    }
}
