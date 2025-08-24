
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Trade;

public class Payment : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Trade", "Payment", "پرداخت", "trade/payment");

    #region Constructor
    public Payment() : this(0)
    {

    }

    public Payment(int id) : this(id, default)
    {

    }

    public Payment(int id, byte[] timeStamp) : base(id, timeStamp, Payment.Informer)
    {

    }

    protected Payment(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Payment.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Invoice Invoice { get; set; }
	
    public PaymentType PaymentType { get; set; }
	
	public DateTime? TransactionTime { get; set; }
	
    public decimal? Amount { get; set; }
	
    public PaymentStatus PaymentStatus { get; set; }
	
	public bool? IsPaid { get; set; }
	
	public string ReferenceNumber { get; set; }
	
	public string Description { get; set; }

	#endregion

    #region    List Of ....

	public List<Refund> ListOfRefund { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Invoice.Validate() &&
				PaymentType.Validate() &&
				TransactionTime.Validate() &&
				Amount.Validate() &&
				PaymentStatus.Validate() &&
				IsPaid.Validate() &&
				ReferenceNumber.Validate();
    }
}
