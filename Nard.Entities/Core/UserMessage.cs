
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Core;

public class UserMessage : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Core", "UserMessage", "پیام", "core/usermessage");

    #region Constructor
    public UserMessage() : this(0)
    {

    }

    public UserMessage(int id) : this(id, default)
    {

    }

    public UserMessage(int id, byte[] timeStamp) : base(id, timeStamp, UserMessage.Informer)
    {

    }

    protected UserMessage(int id, byte[] timeStamp, Info info) : base(id, timeStamp, UserMessage.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public UserProfile UserProfile { get; set; }
	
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
        return UserProfile.Validate() &&
				Title.Validate() &&
				Context.Validate() &&
				MessageType.Validate() &&
				SendDate.Validate() &&
				ViewDate.Validate();
    }
}
