using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Entities
{
    internal class Category 
    {
        public int Id { get; set; }
        public string CategoryName { get; set; }= null!;

        public ICollection<Session> Sessions { get; set; } = null!;

    }
}
