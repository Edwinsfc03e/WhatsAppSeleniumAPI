using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class WhatsAppService : IDisposable
{
    private ChromeDriver _driver;
    private bool _chatbotRunning = false;

    // Guarda el último mensaje leído por contacto para no repetir respuesta
    private Dictionary<string, string> _lastMessageIds = new Dictionary<string, string>();

    public WhatsAppService()
    {
        var options = new ChromeOptions();
        options.AddArgument("--user-data-dir=C:\\Selenium\\ChromeProfile");
        options.AddArgument("--profile-directory=Default");
        options.AddArgument("--disable-blink-features=AutomationControlled");

        _driver = new ChromeDriver(options);
        _driver.Navigate().GoToUrl("https://web.whatsapp.com");
    }

    //public async Task<bool> WaitForLoginAsync(int timeoutSeconds = 60)
    //{
    //    var end = DateTime.Now.AddSeconds(timeoutSeconds);
    //    while (DateTime.Now < end)
    //    {
    //        try
    //        {
    //            var search = _driver.FindElement(By.XPath("//div[@contenteditable='true'][@data-tab='3']"));
    //            if (search.Displayed)
    //                return true;
    //        }
    //        catch { }

    //        await Task.Delay(1000);
    //    }
    //    return false;
    //}

    private void OpenChat(string contactName)
    {
        var searchBox = _driver.FindElement(By.XPath("//div[@contenteditable='true'][@data-tab='3']"));
        searchBox.Click();
        searchBox.Clear();
        searchBox.SendKeys(contactName);
        Task.Delay(2000).Wait();

        var contactElement = _driver.FindElement(By.XPath($"//span[@title='{contactName}']"));
        contactElement.Click();
        Task.Delay(1500).Wait();
    }

    private (string id, string text) GetLastIncomingMessage()
    {
        try
        {
            var messages = _driver.FindElements(By.CssSelector("div.message-in"));
            if (messages.Count > 0)
            {
                var last = messages.Last();
                var textElement = last.FindElement(By.CssSelector("span.selectable-text"));
                string text = textElement.Text;
                string id = last.GetAttribute("data-id");
                return (id, text);
            }
        }
        catch { }
        return (null, null);
    }

    private void ReplyToMessage(string reply)
    {
        var messageBox = _driver.FindElement(By.XPath("//div[@contenteditable='true'][@data-tab='10']"));
        messageBox.Click();
        messageBox.SendKeys(reply);
        messageBox.SendKeys(Keys.Enter);
    }

    private string ProcessMessage(string msg)
    {
        msg = msg.ToLower();

        if (msg.Contains("hola"))
            return "Hola! ¿Cómo puedo ayudarte hoy?";

        if (msg.Contains("precio"))
            return "Nuestros precios son:\n- Servicio A: $100\n- Servicio B: $200\n¿Quieres agendar?";

        if (msg.Contains("gracias"))
            return "¡De nada! Estoy aquí para ayudarte.";

        return "No entendí tu mensaje, ¿puedes repetirlo?";
    }

    public async Task ChatbotLoopMultipleContacts(List<string> contactNames)
    {
        if (_chatbotRunning)
            return;

        _chatbotRunning = true;

        while (_chatbotRunning)
        {
            foreach (var contact in contactNames)
            {
                try
                {
                    OpenChat(contact);

                    var (id, message) = GetLastIncomingMessage();

                    if (!string.IsNullOrEmpty(id) && (!_lastMessageIds.ContainsKey(contact) || _lastMessageIds[contact] != id))
                    {
                        _lastMessageIds[contact] = id;
                        string response = ProcessMessage(message);
                        ReplyToMessage(response);
                    }
                }
                catch
                {
                    // Ignorar errores temporales
                }

                await Task.Delay(2000); // Pequeña espera antes del siguiente contacto
            }

            await Task.Delay(3000); // Espera general antes de repetir el ciclo
        }
    }

    public void StopChatbot()
    {
        _chatbotRunning = false;
    }

    public void Dispose()
    {
        _driver?.Quit();
    }
}
