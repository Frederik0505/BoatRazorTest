namespace BoatRazorTest.Models
{
    public class MemberRepo
    {

        public static List<Member> _members = new List<Member>()
        {
            new Member("Frederik", "17", 24),
            new Member("Jonas", "18", 33),
            new Member("Kasper", "19", 32),
            new Member("Patrick", "20", 21),
        };

        public static void AddMember(Member member)
        {
            _members.Add(member);
        }

    }
}
