
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Trade;

public class ApplyDiscountCredit : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Trade", "ApplyDiscountCredit", "اعمال کد تخفیف", "trade/applydiscountcredit");

    #region Constructor
    public ApplyDiscountCredit() : this(0)
    {

    }

    public ApplyDiscountCredit(int id) : this(id, default)
    {

    }

    public ApplyDiscountCredit(int id, byte[] timeStamp) : base(id, timeStamp, ApplyDiscountCredit.Informer)
    {

    }

    protected ApplyDiscountCredit(int id, byte[] timeStamp, Info info) : base(id, timeStamp, ApplyDiscountCredit.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public DiscountCredit DiscountCredit { get; set; }
	
    public Invoice Invoice { get; set; }
	
	public DateTime? ApplyTime { get; set; }
	
	public bool? IsApplied { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return DiscountCredit.Validate() &&
				Invoice.Validate() &&
				ApplyTime.Validate() &&
				IsApplied.Validate();
    }
}
