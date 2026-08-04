using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ModelDTO
{
    public class UserRoleCreateDto
    {
        public int Id { get; set; }
        public int User_Id { get; set; }
        public int Role_Id { get; set; }
    }
    public class UserRoleDto
    {
        public int Id { get; set; }

        public int User_Id { get; set; }

        public int Role_Id { get; set; }

        public string? UserName { get; set; }

        public string? RoleName { get; set; }
    }
}
