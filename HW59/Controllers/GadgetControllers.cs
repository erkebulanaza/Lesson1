using HW59.Models;
using HW59.Services;
using Microsoft.AspNetCore.Mvc;

namespace HW59.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GadgetController(GadgetServices services) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        string template = System.IO.File.ReadAllText("wwwroot/gadgets.html");
        string? gadgetsHtml  = "";
        var gadgets = services.GetAll();
        foreach (var gadget in gadgets)
        {
            gadgetsHtml += $"<li>{gadget.Id} {gadget.Name} {gadget.Description}</li>";
        }
        if (gadgets.Count == 0)
        {
            gadgetsHtml = "Пусто";
        }
       
        var text = template.Replace("@Gadgets@", gadgetsHtml);
        return Content(text, "text/html");
    }

    [HttpGet("id")]
    public IActionResult GetById([FromQuery]int id)
    {
        var gadget = services.GetById(id);
        string gadgetHtml;
        if (gadget != null)
        {
            gadgetHtml = $"<li>{gadget.Id}, {gadget.Name}, {gadget.Description}</li>";
        }
        else
        {
            gadgetHtml = "<li>Гаджет не найден</li>";
        }
        string template = System.IO.File.ReadAllText("wwwroot/gadgets.html");
        string html = template.Replace("@Gadgets@", gadgetHtml);
        return Content(html, "text/html");
    }
    
    [HttpGet("name")]
    public IActionResult GetByName([FromQuery]string name)
    {
        var gadgets = services.GetByName(name.Trim());
        string gadgetsHtml = "";
        foreach (var gadget in gadgets)
        {
            gadgetsHtml += $"<li>{gadget.Id} {gadget.Name} {gadget.Description}</li>";
        }
        if (gadgets.Count == 0)
        {
            gadgetsHtml = "<li>Гаджет не найден</li>";
        }
        string template = System.IO.File.ReadAllText("wwwroot/gadgets.html");
        string html = template.Replace("@Gadgets@", gadgetsHtml);
        return Content(html, "text/html");
    }

    [HttpPost]
    public IActionResult Add([FromForm] string? name, [FromForm] string? description)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
        {
            string template = System.IO.File.ReadAllText("wwwroot/index.html");
            string html = template.Replace("@ex@", "Ошибка имя и описание обязательны");
            Redirect("~/index.html");
            return Content(html, "text/html");
        }
        var gadget = new Gadget {Name = name.Trim(), Description = description.Trim() };
        services.Add(gadget);
        var gadgetsHtml = $"{gadget.Name} - {gadget.Description} добавлен";
        string templateSuccess  = System.IO.File.ReadAllText("wwwroot/gadgets.html");
        string htmlSuccess  = templateSuccess .Replace("@Gadgets@", gadgetsHtml);
        return Content(htmlSuccess , "text/html");

    }

    [HttpPost("delete")]
    public IActionResult Delete([FromForm]int id)
    {
        var gadget = services.GetById(id);
        if (gadget == null)
        {
            string template = System.IO.File.ReadAllText("wwwroot/index.html");
            string html = template.Replace("@ex@", "Ошибка гаджет не найден");
            Redirect("~/index.html");
            return Content(html, "text/html");
        }
        services.Delete(id);
        var gadgetsHtml = $"{gadget.Name} - {gadget.Description} удален";
        string templateSuccess = System.IO.File.ReadAllText("wwwroot/gadgets.html");
        string htmlSuccess = templateSuccess.Replace("@Gadgets@", gadgetsHtml);
        return Content(htmlSuccess, "text/html");
    }
    
    [HttpPost("update")]
    public IActionResult Update([FromForm] int id, [FromForm] string name, [FromForm] string description)
    {
        var updated = services.Update(id, name.Trim(), description.Trim());

        if (updated)
        {
            string gadgetsHtml = $"Гаджет с id {id} успешно обновлён: {name} - {description}";
            string template = System.IO.File.ReadAllText("wwwroot/gadgets.html");
            string html = template.Replace("@Gadgets@", gadgetsHtml);
            return Content(html, "text/html");
        }
        else
        {
            string errorHtml = $"<li>Гаджет с id {id} не найден</li>";
            string template = System.IO.File.ReadAllText("wwwroot/gadgets.html");
            string html = template.Replace("@Gadgets@", errorHtml);
            return Content(html, "text/html");
        }
    }
}