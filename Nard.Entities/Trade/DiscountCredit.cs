
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Trade;

public class DiscountCredit : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Trade", "DiscountCredit", "تخفیفات اختصاص یافته", "trade/discountcredit");

    #region Constructor
    public DiscountCredit() : this(0)
    {

    }

    public DiscountCredit(int id) : this(id, default)
    {

    }

    public DiscountCredit(int id, byte[] timeStamp) : base(id, timeStamp, DiscountCredit.Informer)
    {

    }

    protected DiscountCredit(int id, byte[] timeStamp, Info info) : base(id, timeStamp, DiscountCredit.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Core.BusinessOwnerProfile BusinessOwnerProfile { get; set; }
	
    public Discount Discount { get; set; }
	
    public decimal? Value { get; set; }
	
	public string Description { get; set; }
	
	public bool? IsCheckedOut { get; set; }

	#endregion

    #region    List Of ....

	public List<ApplyDiscountCredit> ListOfApplyDiscountCredit { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return BusinessOwnerProfile.Validate() &&
				Discount.Validate() &&
				Value.Validate() &&
				IsCheckedOut.Validate();
    }
}
