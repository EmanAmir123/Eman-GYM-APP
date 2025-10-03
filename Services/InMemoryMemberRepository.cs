using System.Collections.Concurrent;
using EmanApp.Models;

namespace EmanApp.Services
{
    public class InMemoryMemberRepository : IMemberRepository
    {
        private readonly ConcurrentDictionary<int, Member> _store = new();
        private int _id = 0;

        public Member AddMember(Member m)
        {
            m.Id = Interlocked.Increment(ref _id);
            _store[m.Id] = m;
            return m;
        }

        public int Count() => _store.Count;

        public Member? FindByEmail(string email) =>
            _store.Values.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

        public Member? FindByPhone(string phone) =>
            _store.Values.FirstOrDefault(x => x.Phone == phone);

        public IEnumerable<Member> GetAllMembers() =>
            _store.Values.OrderBy(x => x.Name);
    }
}
