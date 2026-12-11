using Beat_Legend.Core.Modeles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Beat_Legend.Core.Services;

public interface IServiceNotificationsApi
{
    Task DemarrerNotificationsAsync();
    Task VerifierNotificationsAsync();
    Task MarquerCommeLueAsync(NotificationDto notification);
    Task ArreterNotificationsAsync();
    Task AfficherNotificationAsync(int id, string titre, string description);
}
