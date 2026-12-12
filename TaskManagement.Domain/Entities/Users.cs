using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities
{
    public class Users
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string Email { get; set; } = "";
        public string passwordHash { get; set; } = "";

        public bool IsDeleted { get; set; } = false;

        public UserRoleEnum Role { get; set; } = UserRoleEnum.User;
    }
}
