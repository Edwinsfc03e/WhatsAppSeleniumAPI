using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class WhatsAppController : ControllerBase
{
    private static WhatsAppService _waService;

    public WhatsAppController()
    {
        if (_waService == null)
            _waService = new WhatsAppService();
    }

    [HttpGet("loginstatus")]
    public async Task<IActionResult> LoginStatus()
    {
        var logged = await _waService.WaitForLoginAsync(60);
        if (logged)
            return Ok("Logged in to WhatsApp Web");
        else
            return BadRequest("Not logged in, scan QR");
    }

    [HttpPost("startchatbot")]
    public IActionResult StartChatbot([FromBody] ContactsRequest request)
    {
        Task.Run(async () => await _waService.ChatbotLoopMultipleContacts(request.ContactNames));
        return Ok("Chatbot started for multiple contacts");
    }

    [HttpPost("stopchatbot")]
    public IActionResult StopChatbot()
    {
        _waService.StopChatbot();
        return Ok("Chatbot stopped");
    }
}

public class ContactsRequest
{
    public List<string> ContactNames { get; set; }
}
