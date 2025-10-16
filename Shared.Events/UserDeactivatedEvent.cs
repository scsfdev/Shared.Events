
namespace Shared.Events
{
    public class UserDeactivatedEvent
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
