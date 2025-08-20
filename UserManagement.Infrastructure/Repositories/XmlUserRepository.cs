using System.Xml.Linq;
// using UserManagement.Domain.Entities;
using UserManagement.Domain.Entities; // Update this if 'User' is in 'UserManagement.Domain'
using UserManagement.Domain.Interfaces; // Add this if IUserRepository is in this namespace

namespace UserManagement.Infrastructure.Repositories
{
    public class XmlUserRepository : IUserRepository
    {
        private readonly string _filePath = "users.xml";
        private readonly XElement _root;

        public XmlUserRepository()
        {
            if (!File.Exists(_filePath))
            {
                new XDocument(new XElement("Users")).Save(_filePath);
            }
            _root = XElement.Load(_filePath);
        }

        public async Task<User> AddAsync(User user)
        {
            var lastId = _root.Elements("User")
                .Select(x => (int)x.Element("Id"))
                .DefaultIfEmpty(0)
                .Max();

            user.Id = lastId + 1;

            var userElement = new XElement("User",
                new XElement("Id", user.Id),
                new XElement("Name", user.Name),
                new XElement("Age", user.Age)
            );

            _root.Add(userElement);
            await SaveChangesAsync();
            return user;
        }

        public async Task DeleteAsync(int id)
        {
            var user = _root.Elements("User")
                .FirstOrDefault(x => (int)x.Element("Id") == id);
            user?.Remove();
            await SaveChangesAsync();
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await Task.FromResult(_root.Elements("User").Select(x => new User
            {
                Id = (int)x.Element("Id"),
                Name = (string)x.Element("Name"),
                Age = (int)x.Element("Age")
            }));
       }  

        public async Task<User?> GetByIdAsync(int id)
        {
            var userElement = _root.Elements("User")
                .FirstOrDefault(x => (int)x.Element("Id") == id);

            if (userElement == null) return null;

            return await Task.FromResult(new User
            {
                Id = (int)userElement.Element("Id"),
                Name = (string)userElement.Element("Name"),
                Age = (int)userElement.Element("Age")
            });
        }

        public async Task UpdateAsync(User user)
        {
            var userElement = _root.Elements("User")
                .FirstOrDefault(x => (int)x.Element("Id") == user.Id);

            if (userElement != null)
            {
                userElement.Element("Name").Value = user.Name;
                userElement.Element("Age").Value = user.Age.ToString();
                await SaveChangesAsync();
            }
        }

        private async Task SaveChangesAsync()
        {
            await Task.Run(() => _root.Document.Save(_filePath));
        }
    }
}