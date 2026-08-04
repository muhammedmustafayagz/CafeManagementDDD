using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class UserRole : BaseEntity
    {
        public int Id { get; set; }
        public int User_Id { get; set; }
        public User User { get; set; }
        public int Role_Id { get; set; }
        public Role Role { get; set; }
    }
}
