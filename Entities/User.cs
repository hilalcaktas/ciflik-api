using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public decimal Balance { get; set; } = 1000m;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Farm? Farm { get; set; }
    }
}
