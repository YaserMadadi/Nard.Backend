
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class Testimonial : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "Testimonial", "Testimonial", "core/testimonial");

    #region Constructor
    public Testimonial() : this(0)
    {

    }

    public Testimonial(int id) : this(id, default)
    {

    }

    public Testimonial(int id, byte[] timeStamp) : base(id, timeStamp, Testimonial.Informer)
    {

    }

    protected Testimonial(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Testimonial.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public Business Business { get; set; }
	
	public string Name { get; set; }
	
	public string Position { get; set; }
	
    public Industry Industry { get; set; }
	
	public string Context { get; set; }
	
	public bool? IsConfirmed { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return Business.Validate() &&
				Name.Validate() &&
				Position.Validate() &&
				Industry.Validate() &&
				Context.Validate() &&
				IsConfirmed.Validate();
    }
}
