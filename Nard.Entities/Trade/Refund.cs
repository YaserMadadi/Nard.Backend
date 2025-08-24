
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Trade;

public class Refund : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Trade", "Refund", "بازپرداخت", "trade/refund");

    #region Constructor
    public Refund() : this(0)
    {

    }

    public Refund(int id) : this(id, default)
    {

    }

    public Refund(int id, byte[] timeStamp) : base(id, timeStamp, Refund.Informer)
    {

    }

    protected Refund(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Refund.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Payment Payment { get; set; }
	
	public DateTime? TransactionTime { get; set; }
	
    public decimal? Amount { get; set; }
	
    public PaymentStatus PaymentStatus { get; set; }
	
	public string ReferenceNumber { get; set; }
	
	public string Description { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Payment.Validate() &&
				TransactionTime.Validate() &&
				Amount.Validate() &&
				PaymentStatus.Validate() &&
				ReferenceNumber.Validate();
    }
}
