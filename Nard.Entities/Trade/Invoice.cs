
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Trade;

public class Invoice : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Trade", "Invoice", "فاکتور", "trade/invoice");

    #region Constructor
    public Invoice() : this(0)
    {

    }

    public Invoice(int id) : this(id, default)
    {

    }

    public Invoice(int id, byte[] timeStamp) : base(id, timeStamp, Invoice.Informer)
    {

    }

    protected Invoice(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Invoice.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public DateTime? DateTime { get; set; }
	
    public Core.AdvertisementPlan AdvertisementPlan { get; set; }
	
    public decimal? PlanPrice { get; set; }
	
    public decimal? DiscountPrice { get; set; }
	
    public decimal? PayableAmount { get; set; }
	
	public bool? IsPaid { get; set; }

	#endregion

    #region    List Of ....

	public List<ApplyDiscountCredit> ListOfApplyDiscountCredit { get; set; } = new();

	public List<Payment> ListOfPayment { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return DateTime.Validate() &&
				AdvertisementPlan.Validate() &&
				PlanPrice.Validate() &&
				DiscountPrice.Validate() &&
				PayableAmount.Validate() &&
				IsPaid.Validate();
    }
}
