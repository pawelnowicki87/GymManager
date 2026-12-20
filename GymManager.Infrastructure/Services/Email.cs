using GymManager.Application.Common.Interfaces;
using GymManager.Application.Dictionaries;
using MailKit;
using MailKit.Net.Smtp;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManager.Infrastructure.Services;

public class Email : IEmail
{
    private string _hostSmtp;
    private int _port;
    private string _senderEmail;

    private string _senderEmailPassword;

    private string _senderName;

    private string _senderLogin;

    public async Task Update(IAppSettingsService appSettingService)
    {
        _hostSmtp = await appSettingService.Get(SettingsDict.HostSmtp);
        _port = Convert.ToInt32(await appSettingService.Get(SettingsDict.Port));

        _senderEmail = await appSettingService.Get(SettingsDict.SenderEmail);

        _senderEmailPassword = await appSettingService.Get(SettingsDict.SenderEmailPassword);

        _senderName = await appSettingService.Get(SettingsDict.SenderName);

        _senderLogin = await appSettingService.Get(SettingsDict.SenderLogin);

    }


    public async Task SendAsync(string subject, string body, string to, string attachmentPath = null)
    {
        var message = new MimeMessage();

        message.From.Add(new MailboxAddress(_senderName, _senderEmail));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;

        var builder = new BodyBuilder();

        builder.HtmlBody = @$"
            <html>
                <head></head>
                <body>
                    <div style=""font-size: 16px; padding: 10px; font-family:
                     Arial; line-height: 1.4;"">
                        {body}
                    </div>
                </body>
            </html>
        ";

        if (!string.IsNullOrEmpty(attachmentPath))
            builder.Attachments.Add(attachmentPath);

        message.Body = builder.ToMessageBody();

        using (var client = new SmtpClient())
        {
            await client.ConnectAsync(_hostSmtp, _port,
                MailKit.Security.SecureSocketOptions.Auto);

            await client.AuthenticateAsync(!string.IsNullOrWhiteSpace
                (_senderLogin) ? _senderLogin : _senderEmail, _senderEmailPassword);

            await client.SendAsync(message);

            await client.DisconnectAsync(true);

        }
    }
}
