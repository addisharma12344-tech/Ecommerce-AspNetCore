using Azure.Core;
using Ecomm_Project_112.Models;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Net.Mail;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.TwiML.Messaging;
using Twilio.Types;

public interface ISmsService
{
    Task SendOrderConfirmationAsync(string toPhoneNumber, string orderId);
/*    Task SendEmailAsync(string email, string subject, string htmlMessage);*/
    Task MakeOrderConfirmationCallAsync(string toPhoneNumber, string orderId);
    Task SendSmsAsync(string number, string message);
}

public class TwilionSmsService : ISmsService
{
    private readonly IConfiguration _config;

    public TwilionSmsService(IConfiguration config)
    {
        _config = config;

    }
    public async Task SendSmsAsync(string number, string message)
    {
        TwilioClient.Init(
            _config["Twilio:AccountSid"],
            _config["Twilio:AuthToken"]
        );

        await MessageResource.CreateAsync(
            body: message,
            from: new PhoneNumber(_config["Twilio:FromNumber"]),
            to: new PhoneNumber(number)
        );
    }
public async Task SendOrderConfirmationAsync(string toPhoneNumber, string orderId)
    {
        var sid = _config["Twilio:AccountSid"];
        var token = _config["Twilio:AuthToken"];
        var from = _config["Twilio:FromNumber"];

        TwilioClient.Init(sid, token);

        /* await MessageResource.CreateAsync(
           body: $"Thank you for your order! Your Order ID is #{orderId}.",
           from: new PhoneNumber(from),
           to: new PhoneNumber(toPhoneNumber)*/
        var message = await MessageResource.CreateAsync(
          body: $"Order Confirmed! Your Order ID is: {orderId}. Thank you for shopping with us!",
          from: new PhoneNumber(from),
          to: new PhoneNumber(toPhoneNumber)
    );
    }
    // TWILIO SENDGRID EMAIL
   /* public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        Execute(email, subject, htmlMessage).Wait();
        return Task.FromResult(0);
    }*/
    public async Task MakeOrderConfirmationCallAsync(string toPhoneNumber, string orderId )
    {
        var sid = _config["Twilio:AccountSid"];
        var token = _config["Twilio:AuthToken"];
        var from = _config["Twilio:FromNumber"];
        //var totalAmount=_unit
        TwilioClient.Init(sid, token);

        // Ye "Twiml" voice message generate karta hai
        var message = $"Hello! Aditya Sharma Thank you for your order. Your Order ID is {orderId} Your Total Amount is {50}. Have a great day!  ";
        


        await CallResource.CreateAsync(
            to: new PhoneNumber(toPhoneNumber),
            from: new PhoneNumber(from),
            twiml: new Twiml($"<Response><Say voice='man'>{message}</Say></Response>")
        );
    }
}