
namespace Shared.Events
{
    public class ValidateCategoryGuidResponseEvent
    {
        public Guid RequestId { get; set; }
        public bool IsValid { get; set; }
    }
}
