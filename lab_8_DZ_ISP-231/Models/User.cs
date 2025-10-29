using System.Reflection;

namespace MyApp.Models
{
    internal class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }

        public User(string name, string email, bool isActive)
        {
            Name = name;
            Email = email;
            IsActive = false;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Name - {Name}, Email - {Email}, IsActive - {IsActive}");
        }
    }
}
