namespace BlogCms.Messages.Auth
{
	using Services.AuthService;

	public record SessionEndedMessage(SessionEndReason Reason);
}