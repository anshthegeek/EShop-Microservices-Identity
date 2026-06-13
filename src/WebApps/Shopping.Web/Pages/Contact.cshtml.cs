using MassTransit;
using BuildingBlocks.Messaging.Events;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Shopping.Web.Pages;

public class ContactModel : PageModel
{
    private readonly IPublishEndpoint _publishEndpoint;

    public ContactModel(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    [BindProperty]
    public ContactFormInput ContactForm { get; set; } = new();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // 🚀 Fire-and-Forget: Execute MassTransit background thread processing
        Task.Run(async () =>
        {
            try
            {
                await _publishEndpoint.Publish(new ContactFormSubmittedEvent
                {
                    Name = ContactForm.Name,
                    EmailAddress = ContactForm.Email,
                    Message = ContactForm.Message
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($">>>> [FRONTEND ERROR] MassTransit failed to reach RabbitMQ broker: {ex.Message} <<<<");
            }
        });

        // 🌟 SAVE STATE: Store the success string line inside TempData
        TempData["SuccessMessage"] = $"Thank you, {ContactForm.Name}! Your message has been submitted successfully.";

        // 🔄 REDIRECT BACK: Reloads the contact page cleanly, displaying the success alert box
        return RedirectToPage("/Contact");
    }
}

public class ContactFormInput
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}