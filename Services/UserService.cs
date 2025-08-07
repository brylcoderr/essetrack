using Front_essetrack.Models;
using System;
using System.Windows;

namespace Front_essetrack.Services
{
    public class UserService
    {
        private static UserService _instance;
        private User _currentUser;

        public static UserService Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new UserService();
                }
                return _instance;
            }
        }

        private UserService()
        {

            string storedFirstName = Properties.Settings.Default.FirstName;
            string storedLastName = Properties.Settings.Default.LastName;
            string storedEmail = Properties.Settings.Default.Email;
            string role = Properties.Settings.Default.Role;
            // Initialisation avec un utilisateur par défaut

            _currentUser = new User
            {
                FirstName = storedFirstName,
                LastName = storedLastName,
                Email = storedEmail,
                Role = role,
                Password = "************",
                LastModified = DateTime.Now
            };
        }

        public void SetCurrentUser(string firstName, string lastName, string email, string role)
        {
            _currentUser = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Role = role,
                LastModified = DateTime.Now
            };
        }

        public User GetCurrentUser()
        {
            return _currentUser;
        }

        public void UpdateUser(User user)
        {
            if (user != null)
            {
                _currentUser = user;
                _currentUser.LastModified = DateTime.Now;
                // Ici vous pourriez ajouter la logique pour sauvegarder dans une base de données
            }
        }

        public void ClearCurrentUser()
        {
            _currentUser = null;
        }
    }
}