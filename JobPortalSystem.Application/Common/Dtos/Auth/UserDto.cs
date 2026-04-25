using JobPortalSystem.Application.Common.Dtos.Base;
using JobPortalSystem.Domain.Enums;

namespace JobPortalSystem.Application.Common.Dtos.Auth
{
    public class UserDto : BaseDto
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; }
        public string FirstName { get; private set; }
        public string LastName { get; private set; }
        public string PhoneNumber { get; private set; }
        public UserRole Role { get; private set; }

        public UserDto(Guid id, string email, string firstName, string lastName, string phoneNumber, UserRole role)
        {
            Id = id;
            Email = email;
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            Role = role;
        }
    }
}
