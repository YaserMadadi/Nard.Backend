
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Trade;

public class PaymentType : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Trade", "PaymentType", "نوع پرداخت", "trade/paymenttype");

    #region Constructor
    public PaymentType() : this(0)
    {

    }

    public PaymentType(int id) : this(id, default)
    {

    }

    public PaymentType(int id, byte[] timeStamp) : base(id, timeStamp, PaymentType.Informer)
    {

    }

    protected PaymentType(int id, byte[] timeStamp, Info info) : base(id, timeStamp, PaymentType.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Payment> ListOfPayment { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				IsActive.Validate();
    }
}
