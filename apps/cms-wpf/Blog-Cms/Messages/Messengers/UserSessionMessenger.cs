namespace BlogCms.Messages.Messengers
{
    using CommunityToolkit.Mvvm.Messaging;

    public class UserSessionMessenger :
        IUserSessionMessenger
    {
        private readonly WeakReferenceMessenger _messenger = new WeakReferenceMessenger();

        public bool IsRegistered<TMessage, TToken>(object recipient, TToken token)
            where TMessage : class where TToken : IEquatable<TToken>
        {
            return _messenger.IsRegistered<TMessage, TToken>(recipient, token);
        }

        public void Register<TRecipient, TMessage, TToken>(TRecipient recipient, TToken token,
            MessageHandler<TRecipient, TMessage> handler) where TRecipient : class
            where TMessage : class
            where TToken : IEquatable<TToken>
        {
            _messenger.Register(recipient, token, handler);
        }

        public void UnregisterAll(object recipient)
        {
            _messenger.UnregisterAll(recipient);
        }

        public void UnregisterAll<TToken>(object recipient, TToken token) where TToken : IEquatable<TToken>
        {
            _messenger.UnregisterAll(recipient, token);
        }

        public void Unregister<TMessage, TToken>(object recipient, TToken token)
            where TMessage : class where TToken : IEquatable<TToken>
        {
            _messenger.Unregister<TMessage, TToken>(recipient, token);
        }

        public TMessage Send<TMessage, TToken>(TMessage message, TToken token)
            where TMessage : class where TToken : IEquatable<TToken>
        {
            return _messenger.Send(message, token);
        }

        public void Cleanup()
        {
            _messenger.Cleanup();
        }

        public void Reset()
        {
            _messenger.Reset();
        }
    }
}