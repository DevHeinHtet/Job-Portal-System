using JobPortalSystem.Domain.Enums;
using JobPortalSystem.Domain.Primitives;

namespace JobPortalSystem.Domain.Entities
{
    public class User : DomainEntity
    {
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string PhoneNumber { get; private set; }
        public UserRole Role { get; private set; }
        public bool IsActive { get; private set; } = true;
        public bool TwoFactorEnabled { get; private set; }
        public string TwoFactorSecretKey { get; private set; }
        public DateTime? LastLoginAt { get; private set; }

        public virtual ICollection<Job> Jobs { get; private set; } = new List<Job>();
        public virtual ICollection<JobApplication> Applications { get; private set; } = new List<JobApplication>();
        public virtual ICollection<Interview> Interviews { get; private set; } = new List<Interview>();

        public User(Guid id, string email, string passwordHash, string firstName, string lastName, string phoneNumber, UserRole role, bool isActive, bool twoFactorEnabled, string twoFactorSecretKey, DateTime? lastLoginAt)
            : base(id)
        {
            Email = email;
            PasswordHash = passwordHash;
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Role = role;
            IsActive = isActive;
            TwoFactorEnabled = twoFactorEnabled;
            TwoFactorSecretKey = twoFactorSecretKey;
            LastLoginAt = lastLoginAt;
        }

        public void SetHashPassword(string hashPassword) => PasswordHash = hashPassword;
        public void SetLastLoginDate() => LastLoginAt = DateTime.Now;

        public static User Create(string email, string hashPassword, string firstName, string lastName, string phoneNumber, UserRole userRole)
        {
            return new User(
                Guid.NewGuid(), 
                email, 
                hashPassword, 
                firstName, 
                lastName, 
                phoneNumber, 
                userRole, 
                true,
                false,
                string.Empty, 
                null);
        }
    }
}