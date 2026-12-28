using System.ComponentModel.DataAnnotations;

namespace VenueDomain.Venues.ValueObjects
{
    public enum VenueStatus {
        [Display(Name ="فعال")]
        Active,
        [Display(Name = "غیر قابل دسترس")]
        Suspended
    }
}
