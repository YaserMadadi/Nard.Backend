
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Trade;

public class PaymentStatus : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Trade", "PaymentStatus", "وضعیت پرداخت", "trade/paymentstatus");

    #region Constructor
    public PaymentStatus() : this(0)
    {

    }

    public PaymentStatus(int id) : this(id, default)
    {

    }

    public PaymentStatus(int id, byte[] timeStamp) : base(id, timeStamp, PaymentStatus.Informer)
    {

    }

    protected PaymentStatus(int id, byte[] timeStamp, Info info) : base(id, timeStamp, PaymentStatus.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Payment> ListOfPayment { get; set; } = new();

	public List<Refund> ListOfRefund { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				IsActive.Validate();
    }
}
