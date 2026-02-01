namespace BoatRazorTest.Models
{
    public class member
    {
        public string Name { get; set; }
        public string MemberId { get; set; }
        public int Age { get; set; }


        public member()
        {

        }

        public member(string name, string memberId, int age)
        {
            Name = name;
            MemberId = memberId;
            Age = age;
        }


    }
}
