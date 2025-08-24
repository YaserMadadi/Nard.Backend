
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.Core.Abstract;
using Nard.Entities.Core;

namespace Nard.ApiServices.Controllers.Core;

[Route("api/Core")]
public class SubCategoryController : BaseController
{
    public SubCategoryController(ISubCategoryService subCategoryService)
    {
        this.subCategoryService = subCategoryService;
    }

    private ISubCategoryService subCategoryService { get; set; }

    [HttpGet]
    [Route("SubCategory/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.subCategoryService.RetrieveById(id, SubCategory.Informer, this.UserCredit);

        return result.ToActionResult<SubCategory>();
    }

    [HttpGet]
    [Route("SubCategory/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.subCategoryService.RetrieveAll(SubCategory.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<SubCategory>();
    }
            

    
    [HttpPost]
    [Route("SubCategory/Save")]
    public async Task<IActionResult> Save([FromBody] SubCategory subCategory)
    {
        var result = await this.subCategoryService.Save(subCategory, this.UserCredit);

        return result.ToActionResult<SubCategory>();
    }

    
    [HttpPost]
    [Route("SubCategory/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] SubCategory subCategory)
    {
        var result = await this.subCategoryService.SaveAttached(subCategory, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("SubCategory/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<SubCategory> subCategoryList)
    {
        var result = await this.subCategoryService.SaveBulk(subCategoryList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("SubCategory/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] SubCategory subCategory, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.subCategoryService.Seek(subCategory, this.UserCredit, pageNumber);

        return result.ToActionResult<SubCategory>();
    }

    [HttpGet]
    [Route("SubCategory/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.subCategoryService.SeekByValue(seekValue, SubCategory.Informer);

        return result.ToActionResult<SubCategory>();
    }

    [HttpDelete]
    [Route("SubCategory/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] SubCategory subCategory)
    {
        var result = await this.subCategoryService.Delete(subCategory, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// SubCategory.CollectionOfIndustry
    [HttpPost]
    [Route("SubCategory/{subCategory_id:int}/Industry")]
    public IActionResult CollectionOfIndustry([FromRoute(Name = "subCategory_id")] int id, [FromBody] Industry industry)
    {
        return this.subCategoryService.CollectionOfIndustry(id, industry, this.UserCredit).ToActionResult();
    }
}
