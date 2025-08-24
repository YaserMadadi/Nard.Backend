
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Trade;

public class DiscountType : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Trade", "DiscountType", "نوع تخفیف", "trade/discounttype");

    #region Constructor
    public DiscountType() : this(0)
    {

    }

    public DiscountType(int id) : this(id, default)
    {

    }

    public DiscountType(int id, byte[] timeStamp) : base(id, timeStamp, DiscountType.Informer)
    {

    }

    protected DiscountType(int id, byte[] timeStamp, Info info) : base(id, timeStamp, DiscountType.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
	public bool? IsActive { get; set; }

	#endregion

    #region    List Of ....

	public List<Discount> ListOfDiscount { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				IsActive.Validate();
    }
}
