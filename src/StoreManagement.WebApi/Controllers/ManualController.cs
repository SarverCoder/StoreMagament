using Microsoft.AspNetCore.Mvc;
using StoreManagement.Application.Models.Enums;
using StoreManagement.Domain.Enums;

namespace StoreManagement.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ManualController : ControllerBase
{
    
    [HttpGet("enum/select-list")]
    public ActionResult<List<SelectListItemDto>> GetEnumSelectList([FromQuery] string enumName)
    {
        Type? enumType = enumName switch
        {
            "AdminRole" => typeof(AdminRole),
            "ChatStatus" => typeof(ChatStatus),
            "CustomerType" => typeof(CustomerType),
            "DemoStatus" => typeof(DemoStatus),
            "EmployeeRole" => typeof(EmployeeRole),
            "OrderStatus" => typeof(OrderStatus),
            "PaymentMethod" => typeof(PaymentMethod),
            "SmsStatus" => typeof(SmsStatus),
            "TicketStatus" => typeof(TicketStatus),
            "TransactionStatus" => typeof(TransactionStatus),
            "UserRole" => typeof(UserRole),
            _ => null
        };

        if (enumType == null || !enumType.IsEnum)
            return BadRequest("Unknown or unsupported enum name");

        var list = Enum.GetValues(enumType)
            .Cast<object>()
            .Select(e => new SelectListItemDto()
            {
                Value = (int)e,
                Text = e.ToString() ?? ""
            }).ToList();

        return Ok(list);

    }
}
