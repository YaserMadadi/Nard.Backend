
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Business : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Business", "بیزینس", "core/business");

    #region Constructor
    public Business() : this(0)
    {

    }

    public Business(int id) : this(id, default)
    {

    }

    public Business(int id, byte[] timeStamp) : base(id, timeStamp, Business.Informer)
    {

    }

    protected Business(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Business.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }
	
    public BusinessOwnerProfile BusinessOwnerProfile { get; set; }
	
    public Industry Industry { get; set; }
	
    public City City { get; set; }
	
	public string Address { get; set; }
	
	public string GoogleMap { get; set; }
	
	public string PostalCode { get; set; }
	
	public string WebSite { get; set; }
	
	public string PhoneNumber { get; set; }
	
    public int? RateCount { get; set; }
	
    public decimal? RateValue { get; set; }
	
    public byte? KeyWordCount { get; set; }
	
    public byte? BranchCount { get; set; }

	#endregion

    #region    List Of ....

	public List<Advertisement> ListOfAdvertisement { get; set; } = new();

	public List<BusinessActiveTime> ListOfBusinessActiveTime { get; set; } = new();

	public List<BusinessBranch> ListOfBusinessBranch { get; set; } = new();

	public List<BusinessContact> ListOfBusinessContact { get; set; } = new();

	public List<BusinessImage> ListOfBusinessImage { get; set; } = new();

	public List<BusinessKeyword> ListOfBusinessKeyword { get; set; } = new();

	public List<BusinessReview> ListOfBusinessReview { get; set; } = new();

	public List<BusinessView> ListOfBusinessView { get; set; } = new();

	public List<DailyViewReport> ListOfDailyViewReport { get; set; } = new();

	public List<Testimonial> ListOfTestimonial { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate() &&
				BusinessOwnerProfile.Validate() &&
				Industry.Validate() &&
				City.Validate() &&
				Address.Validate() &&
				GoogleMap.Validate() &&
				PostalCode.Validate() &&
				WebSite.Validate() &&
				PhoneNumber.Validate() &&
				RateCount.Validate() &&
				RateValue.Validate() &&
				KeyWordCount.Validate() &&
				BranchCount.Validate();
    }
}
