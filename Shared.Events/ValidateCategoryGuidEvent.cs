
namespace Shared.Events
{
    public class ValidateCategoryGuidEvent
    {
        public Guid CategoryGuid { get; set; }
        public Guid RequestId { get; set; }
    }
}
