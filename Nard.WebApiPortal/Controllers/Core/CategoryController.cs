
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
public class CategoryController : BaseController
{
    public CategoryController(ICategoryService categoryService)
    {
        this.categoryService = categoryService;
    }

    private ICategoryService categoryService { get; set; }

    [HttpGet]
    [Route("Category/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.categoryService.RetrieveById(id, Category.Informer, this.UserCredit);

        return result.ToActionResult<Category>();
    }

    [HttpGet]
    [Route("Category/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.categoryService.RetrieveAll(Category.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Category>();
    }
            

    
    [HttpPost]
    [Route("Category/Save")]
    public async Task<IActionResult> Save([FromBody] Category category)
    {
        var result = await this.categoryService.Save(category, this.UserCredit);

        return result.ToActionResult<Category>();
    }

    
    [HttpPost]
    [Route("Category/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Category category)
    {
        var result = await this.categoryService.SaveAttached(category, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Category/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Category> categoryList)
    {
        var result = await this.categoryService.SaveBulk(categoryList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Category/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Category category, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.categoryService.Seek(category, this.UserCredit, pageNumber);

        return result.ToActionResult<Category>();
    }

    [HttpGet]
    [Route("Category/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.categoryService.SeekByValue(seekValue, Category.Informer);

        return result.ToActionResult<Category>();
    }

    [HttpDelete]
    [Route("Category/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Category category)
    {
        var result = await this.categoryService.Delete(category, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Category.CollectionOfSubCategory
    [HttpPost]
    [Route("Category/{category_id:int}/SubCategory")]
    public IActionResult CollectionOfSubCategory([FromRoute(Name = "category_id")] int id, [FromBody] SubCategory subCategory)
    {
        return this.categoryService.CollectionOfSubCategory(id, subCategory, this.UserCredit).ToActionResult();
    }
}
