
using System;
using System.Collections.Generic;
using EssentialCore.Entities;
using EssentialCore.Entities.Validator;

namespace Nard.Entities.Infra;

public class HubMenu : EntityBase, IEntityBase
{
    public static Info Informer { get; } = new Info("Infra", "HubMenu", "Hub Menu", "infra/hubmenu");

    #region Constructor
    public HubMenu() : this(0)
    {

    }

    public HubMenu(int id) : this(id, default)
    {

    }

    public HubMenu(int id, byte[] timeStamp) : base(id, timeStamp, HubMenu.Informer)
    {

    }

    protected HubMenu(int id, byte[] timeStamp, Info info) : base(id, timeStamp, HubMenu.Informer)
    {

    }   

    #endregion

    #region Properties

		
    public int? ParentEntity_Id { get; set; }
	
	public string ParentEntity { get; set; }
	
	public string ParentColumn { get; set; }
	
    public int? ReferencedEntity_Id { get; set; }
	
	public string ReferencedEntity { get; set; }
	
	public string ReferencedColumn { get; set; }
	
	public string AddMethod { get; set; }
	
	public string AddTitle { get; set; }
	
	public bool? AddMethodIsActive { get; set; }
	
	public string NavigationUrl { get; set; }
	
	public string NavigationTitle { get; set; }
	
	public bool? NavigationIsActive { get; set; }

	#endregion

    #region    List Of ....

	#endregion

    
    public override bool Validate()
    {
        return ParentEntity_Id.Validate() &&
				ParentEntity.Validate() &&
				ParentColumn.Validate() &&
				ReferencedEntity_Id.Validate() &&
				ReferencedEntity.Validate() &&
				ReferencedColumn.Validate() &&
				AddMethod.Validate() &&
				AddTitle.Validate() &&
				AddMethodIsActive.Validate() &&
				NavigationUrl.Validate() &&
				NavigationTitle.Validate() &&
				NavigationIsActive.Validate();
    }
}
