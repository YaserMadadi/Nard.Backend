
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.App;

public class Message : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("app", "message", "پیام");

    #region Constructor
    public Message() : this(0)
    {

    }

    public Message(int id) : this(id, default)
    {

    }

    public Message(int id, byte[] timeStamp) : base(id, timeStamp, Message.Informer)
    {

    }

    protected Message(int id, byte[] timeStamp, Info info) : base(id, timeStamp, Message.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public App.Message UserProfile { get; set; }
	
	public string Title { get; set; }
	
	public string Context { get; set; }
	
    public App.Message MessageType { get; set; }
	
	public DateTime? SendDate { get; set; }
	
	public DateTime? ViewDate { get; set; }

	#endregion

    #region    List Of Related Entities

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
