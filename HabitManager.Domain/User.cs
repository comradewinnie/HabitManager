using System.Text.Json.Serialization;

namespace HabitManager.Domain
{
    public class User
    {
        private string _id;
        private string _username;
        private string _passwordHash;
        private DateTime _registeredAt;
        private List<Habit> _habits = new();  // MI pievienoja īpašību 1:M saitei EF Core

        public string Id
        {
            get
            {
                return _id;
            }
            init
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ID cannot be empty.");

                _id = value;
            }
        }
        public string Username
        {
            get
            {
                return _username;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 3 || value.Length > 30)
                    throw new ArgumentException("Username must be between 3 and 30 characters long.");

                _username = value;
            }
        }
        public string PasswordHash
        {
            get => _passwordHash;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Password hash cannot be empty.");
                
                _passwordHash = value;
            }
        }
        public DateTime RegisteredAt
        {
            get
            {
                return _registeredAt;
            }
            init
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Registration date cannot be in the future.");

                _registeredAt = value;
            }
        }
        [JsonIgnore]
        public IReadOnlyList<Habit> Habits => _habits;

        public User() { }

        public User(string username, DateTime registeredAt)
        {
            Id = Guid.NewGuid().ToString("N");  // bez -, lai atšķirtu no reālā GUID
            Username = username;
            RegisteredAt = registeredAt;
        }

        public User(string id, string username, DateTime registeredAt)
        {
            Id = id;
            Username = username;
            RegisteredAt = registeredAt;
        }

        public void AddHabit(Habit hb)
        {
            if (hb == null)
                throw new ArgumentException("Habit cannot be null.");

            if (hb.UserId != Id)
                throw new InvalidOperationException("Cannot add a habit that belongs to another user.");

            if (_habits.Any(h => h.Id == hb.Id))
                throw new InvalidOperationException("Habit with the same ID already linked to this user.");

            _habits.Add(hb);
        }

    }
}
