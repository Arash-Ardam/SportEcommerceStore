using SharedKernel;

namespace VenueDomain.Venues.Entities
{
    public class VenueAdmin : Entity<Guid>
    {
        public string UserId { get; private set; } = string.Empty;
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
		public bool IsEnable { get; private set; }
		public DateTimeOffset AddedAt { get; private set; }

        private VenueAdmin() { }

        // internal: فقط Venue (داخل همین پروژه) می‌تواند ادمین بسازد
        internal static VenueAdmin Create(string userId,string firstName, string lastName, DateTimeOffset addedAt)
        {
            if (string.IsNullOrWhiteSpace(userId)) throw VenueErrors.AdminNullUserId();
			if (string.IsNullOrWhiteSpace(firstName)) throw VenueErrors.AdminNullFirstName();
			if (string.IsNullOrWhiteSpace(lastName)) throw VenueErrors.AdminNullLastName();

			return new VenueAdmin
            {
                Id = Guid.NewGuid(),
                UserId = userId.Trim(),
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                IsEnable = true,
                AddedAt = addedAt
            };
        }

        internal void Enable() => IsEnable = true;
        internal void Disable() => IsEnable = false;
    }
}
