
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class BusinessOwnerMessage : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "BusinessOwnerMessage", "Business Owner Message", "core/businessownermessage");

    #region Constructor
    public BusinessOwnerMessage() : this(0)
    {

    }

    public BusinessOwnerMessage(int id) : this(id, default)
    {

    }

    public BusinessOwnerMessage(int id, byte[] timeStamp) : base(id, timeStamp, BusinessOwnerMessage.Informer)
    {

    }

    protected BusinessOwnerMessage(int id, byte[] timeStamp, Info info) : base(id, timeStamp, BusinessOwnerMessage.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public BusinessOwnerProfile BusinessOwnerProfile { get; set; }
	
	public string Title { get; set; }
	
	public string Context { get; set; }
	
    public App.MessageType MessageType { get; set; }
	
	public DateTime? SendDate { get; set; }
	
	public DateTime? ViewDate { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return BusinessOwnerProfile.Validate() &&
				Title.Validate() &&
				Context.Validate() &&
				MessageType.Validate() &&
				SendDate.Validate() &&
				ViewDate.Validate();
    }
}
