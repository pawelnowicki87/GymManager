using Google.Apis.Gmail.v1;
using GymManager.Application.Common.Interfaces;
using GymManager.Application.Dictionaries;
using MimeKit;
using System.Buffers.Text;
using GmailMessage = Google.Apis.Gmail.v1.Data.Message;

namespace GymManager.Infrastructure.Services;

public class Email : IEmail
{
    private readonly Lazy<GmailService> _gmail;
    private string _senderEmail;
    private string _senderName;

    public Email(Lazy<GmailService> gmail)
    {
        _gmail = gmail;
    }

    public async Task Update(IAppSettingsService appSettingService)
    {
        _senderEmail = await appSettingService.Get(SettingsDict.SenderEmail);
        _senderName = await appSettingService.Get(SettingsDict.SenderName);
    }

    public async Task SendAsync(string subject, string body, string to, string attachmentPath = null)
    {
        var gmail = _gmail.Value;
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

        var format = FormatOptions.Default.Clone();
        format.NewLineFormat = NewLineFormat.Dos;

        using var buffer = new MemoryStream();
        await message.WriteToAsync(format, buffer);

        var request = new GmailMessage
        {
            Raw = Base64Url.EncodeToString(buffer.ToArray())
        };

        await gmail.Users.Messages.Send(request, "me").ExecuteAsync();
    }
}
