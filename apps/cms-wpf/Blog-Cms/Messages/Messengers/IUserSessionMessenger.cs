namespace BlogCms.Messages.Messengers
{
    using CommunityToolkit.Mvvm.Messaging;

    /// <summary>
    /// Messenger scoped to a user session
    /// </summary>
    public interface IUserSessionMessenger : IMessenger;
}