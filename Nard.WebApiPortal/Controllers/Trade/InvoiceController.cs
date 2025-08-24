
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using EssentialCore.Controllers;
using EssentialCore.Tools.Pagination;
using EssentialCore.Tools.Result;
using Nard.Services.Trade.Abstract;
using Nard.Entities.Trade;

namespace Nard.ApiServices.Controllers.Trade;

[Route("api/Trade")]
public class InvoiceController : BaseController
{
    public InvoiceController(IInvoiceService invoiceService)
    {
        this.invoiceService = invoiceService;
    }

    private IInvoiceService invoiceService { get; set; }

    [HttpGet]
    [Route("Invoice/RetrieveById/{id:int}")]
    public async Task<IActionResult> RetrieveById(int id)
    {
        var result = await this.invoiceService.RetrieveById(id, Invoice.Informer, this.UserCredit);

        return result.ToActionResult<Invoice>();
    }

    [HttpGet]
    [Route("Invoice/RetrieveAll/{pid:int}")]
    public async Task<IActionResult> RetrieveAll([FromRoute(Name = "pid")] short currentPage = 1)
    {
        var result = await this.invoiceService.RetrieveAll(Invoice.Informer, currentPage, this.UserCredit);

        return result.ToActionResult<Invoice>();
    }
            

    
    [HttpPost]
    [Route("Invoice/Save")]
    public async Task<IActionResult> Save([FromBody] Invoice invoice)
    {
        var result = await this.invoiceService.Save(invoice, this.UserCredit);

        return result.ToActionResult<Invoice>();
    }

    
    [HttpPost]
    [Route("Invoice/SaveAttached")]
    public async Task<IActionResult> SaveAttached([FromBody] Invoice invoice)
    {
        var result = await this.invoiceService.SaveAttached(invoice, this.UserCredit);

        return result.ToActionResult();
    }

    
    [HttpPost]
    [Route("Invoice/SaveBulk")]
    public async Task<IActionResult> SaveBulk([FromBody] List<Invoice> invoiceList)
    {
        var result = await this.invoiceService.SaveBulk(invoiceList, this.UserCredit);

        return result.ToActionResult();
    }

    [HttpPost]
    [Route("Invoice/Seek/{pid:int}")]
    public async Task<IActionResult> Seek([FromBody] Invoice invoice, [FromRoute(Name = "pid")] short pageNumber)
    {
        var result = await this.invoiceService.Seek(invoice, this.UserCredit, pageNumber);

        return result.ToActionResult<Invoice>();
    }

    [HttpGet]
    [Route("Invoice/SeekByValue/{seekValue}")]
    public async Task<IActionResult> SeekByValue([FromRoute(Name = "seekValue")] string seekValue)
    {
        var result = await this.invoiceService.SeekByValue(seekValue, Invoice.Informer);

        return result.ToActionResult<Invoice>();
    }

    [HttpDelete]
    [Route("Invoice/Delete/{id:int}")]
    public async Task<IActionResult> Delete([FromRoute(Name = "id")] int id, [FromBody] Invoice invoice)
    {
        var result = await this.invoiceService.Delete(invoice, id, this.UserCredit);

        return result.ToActionResult();
    }

    //// Invoice.CollectionOfApplyDiscountCredit
    [HttpPost]
    [Route("Invoice/{invoice_id:int}/ApplyDiscountCredit")]
    public IActionResult CollectionOfApplyDiscountCredit([FromRoute(Name = "invoice_id")] int id, [FromBody] ApplyDiscountCredit applyDiscountCredit)
    {
        return this.invoiceService.CollectionOfApplyDiscountCredit(id, applyDiscountCredit, this.UserCredit).ToActionResult();
    }

		//// Invoice.CollectionOfPayment
    [HttpPost]
    [Route("Invoice/{invoice_id:int}/Payment")]
    public IActionResult CollectionOfPayment([FromRoute(Name = "invoice_id")] int id, [FromBody] Payment payment)
    {
        return this.invoiceService.CollectionOfPayment(id, payment, this.UserCredit).ToActionResult();
    }
}
