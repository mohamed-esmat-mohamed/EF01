using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c_05
{
    internal class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age;
        public Gender Gender { get; set; }
        public MembershipType MembershipType { get; set; }
        public int MembershipPrice { get; set; }
    }
}
