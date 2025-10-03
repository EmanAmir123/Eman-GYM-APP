namespace EmanApp.Models
{
    public interface IMemberRepository
    {
        Member AddMember(Member m);
        IEnumerable<Member> GetAllMembers();
        Member? FindByEmail(string email);
        Member? FindByPhone(string phone);
        int Count();
    }
}
