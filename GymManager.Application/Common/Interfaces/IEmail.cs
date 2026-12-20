using System;
using System.Collections.Generic;
using System.Text;

namespace GymManager.Application.Common.Interfaces;

public interface IEmail
{
    Task Update(IAppSettingsService appSettingService);
    Task SendAsync(string subject, string body, string to, string attachmentPath = null);

}
