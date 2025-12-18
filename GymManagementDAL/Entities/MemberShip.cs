using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Entities
{
    internal class MemberShip : BaseEntities
    {
        //start date from base entity
        public DateTime EndDate { get; set; }
        //read only func
        public string Status
        {
            get
            {
                if (EndDate >= DateTime.Now)
                    return "expired";
                else
                    return "Active";
            }
        }
        public int MemberId { get; set; } 
        public Member Member { get; set; } = null!;
        public Plan Plan { get; set; } = null!;
        public int PlanId { get; set; }

    }
}
