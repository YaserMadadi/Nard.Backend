
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.App;

public class MessageType : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("App", "MessageType", "نوع پیام", "app/messagetype");

    #region Constructor
    public MessageType() : this(0)
    {

    }

    public MessageType(int id) : this(id, default)
    {

    }

    public MessageType(int id, byte[] timeStamp) : base(id, timeStamp, MessageType.Informer)
    {

    }

    protected MessageType(int id, byte[] timeStamp, Info info) : base(id, timeStamp, MessageType.Informer)
    {

    }   

    #endregion

    #region Properties

		
	public string Title { get; set; }

	#endregion

    #region    List Of ....

	public List<Core.BusinessOwnerMessage> ListOfBusinessOwnerMessage { get; set; } = new();

	public List<Core.UserMessage> ListOfUserMessage { get; set; } = new();

	#endregion

    
    public override bool Validate()
    {
        return Title.Validate();
    }
}
