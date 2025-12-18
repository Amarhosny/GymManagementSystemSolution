using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Entities
{
    internal abstract class GymUser : BaseEntities
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!; 
        public DateOnly DateOfBirth { get; set; }
        public Enums.Gender Gender { get; set; }
        public Address Address { get; set; } = null!;

    }
    [Owned]
    class Address
    {
        public int BuildingNumber { get; set; }
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;

    }

    internal class OwnedAttribute : Attribute
    {
    }
}
