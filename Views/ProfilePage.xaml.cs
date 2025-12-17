using System.Windows.Controls;
using Front_essetrack.Services;
using Front_essetrack.Models;
using System;
using System.Windows;
using Front_essetrack.Views.Shared;
using Microsoft.Win32;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using System.IO;
using System.Net.Http;
using Newtonsoft.Json;
using Front_essetrack.payload.api;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Reflection.Metadata;

namespace Front_essetrack.Views
{
    /// <summary>
    /// Logique d'interaction pour ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        private User _user;
        private bool _hasChanges = false;
        private User _originalUser;
        private MainLayout _mainLayout;
        private bool isPinVisible = false;

        public ProfilePage()
        {
            InitializeComponent();
            _user = UserService.Instance.GetCurrentUser();

            if (_user != null)
            {
                _originalUser = new User
                {
                    FirstName = _user.FirstName,
                    LastName = _user.LastName,
                    Email = _user.Email,
                    Role = _user.Role
                };
                DataContext = _user;
                UpdateFields(_user);
            }
            UpdateButtonStates();

            // Chargement automatique de la signature si code PIN connu
            /*string autoPin = Properties.Settings.Default.UserToken;
            if (!string.IsNullOrWhiteSpace(autoPin))
            {
                LoadSignature(autoPin);
            }*/
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            _hasChanges = true;
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            SaveButton.IsEnabled = _hasChanges;
            DiscardButton.IsEnabled = _hasChanges;
        }

        private void DiscardButton_Click(object sender, RoutedEventArgs e)
        {
            _user = new User
            {
                FirstName = _originalUser.FirstName,
                LastName = _originalUser.LastName,
                Email = _originalUser.Email,
                Role = _originalUser.Role
            };
            UpdateFields(_user);
            _hasChanges = false;
            UpdateButtonStates();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _user.FirstName = FirstNameTextBox.Text;
            _user.LastName = LastNameTextBox.Text;
            _user.Email = EmailTextBox.Text;

            UserService.Instance.UpdateUser(_user);

            _originalUser = new User
            {
                FirstName = _user.FirstName,
                LastName = _user.LastName,
                Email = _user.Email,
                Role = _user.Role
            };

            _hasChanges = false;
            UpdateButtonStates();
        }

        private void UpdateFields(User user)
        {
            if (user != null)
            {
                UserNameDisplay.Text = $"{user.FirstName} {user.LastName}";
                RoleDisplay.Text = user.Role;
                EmailDisplay.Text = user.Email;

                FirstNameTextBox.Text = user.FirstName;
                LastNameTextBox.Text = user.LastName;
                EmailTextBox.Text = user.Email;

                FirstNameTextBoxOnline.Text = user.FirstName;
                LastNameTextBoxOnline.Text = user.LastName;
                EmailTextBoxOnline.Text = user.Email;
                RoleTextBox.Text = user.Role;
                TypeTextBox.Text = "Provider";
                PasswordTextBox.Text = "**********";
                CreatedOnTextBox.Text = user.LastModified.ToString("ddd dd/MM/yyyy, H:mm tt");
            }
        }

        public async void LoadSignature(string pinCode)
        {
            if (string.IsNullOrWhiteSpace(pinCode))
            {
                SignatureStatusLabel.Text = "Please enter your PIN code.";
                return;
            }

            using (var httpClient = new HttpClient())
            {
                string apiUrl = "https://app.essetrack.com/api/get-signature";
                string token = Properties.Settings.Default.Token;
                string userToken = Properties.Settings.Default.UserToken;

                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                try
                {
                    using (var form = new MultipartFormDataContent())
                    {
                        form.Add(new StringContent(userToken), "user_token");
                        form.Add(new StringContent(pinCode), "code");

                        HttpResponseMessage response = await httpClient.PostAsync(apiUrl, form);
                        response.EnsureSuccessStatusCode(); 

                        string json = await response.Content.ReadAsStringAsync();
                        var signatureResponse = JsonConvert.DeserializeObject<SignatureApi>(json);

                        if (signatureResponse != null && signatureResponse.status == 1)
                        {
                            SignatureImage.Source = new BitmapImage(new Uri(signatureResponse.signature));
                            SignatureStatusLabel.Text = string.Empty;
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine("Image Signature Not Found for this user.");
                            SignatureStatusLabel.Text = "Signature not found for this user.";
                            SignatureImage.Source = null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    SignatureStatusLabel.Text = "An error occurred: " + ex.Message;
                    SignatureImage.Source = null;
                }
            }
        }

        private void TogglePinVisibilityButton_Click(object sender, RoutedEventArgs e)
        {
            isPinVisible = !isPinVisible;
            if (isPinVisible)
            {
                PinCodeTextBoxVisible.Text = PinCodePasswordBox.Password;
                PinCodePasswordBox.Visibility = Visibility.Collapsed;
                PinCodeTextBoxVisible.Visibility = Visibility.Visible;
            }
            else
            {
                PinCodePasswordBox.Password = PinCodeTextBoxVisible.Text;
                PinCodePasswordBox.Visibility = Visibility.Visible;
                PinCodeTextBoxVisible.Visibility = Visibility.Collapsed;
            }
        }

        private void PinCodePasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (!isPinVisible)
            {
                // Synchroniser le TextBox visible si besoin
                PinCodeTextBoxVisible.Text = PinCodePasswordBox.Password;
            }
        }

        private async void GetSignatureButton_Click(object sender, RoutedEventArgs e)
        {
            string pinCode = isPinVisible ? PinCodeTextBoxVisible.Text : PinCodePasswordBox.Password;
            LoadSignature(pinCode);
        }

        private void OnAvatarClick(object sender, MouseButtonEventArgs e)
        {
            AvatarPopup.IsOpen = true;
        }

        private void OnSelectMaleAvatar(object sender, RoutedEventArgs e)
        {
            ProfileAvatar.Source = new BitmapImage(new Uri("pack://application:,,,/Front_essetrack;component/Assets/Avatar_homme.png"));
            AvatarPopup.IsOpen = false;
        }

        private void OnSelectFemaleAvatar(object sender, RoutedEventArgs e)
        {
            ProfileAvatar.Source = new BitmapImage(new Uri("pack://application:,,,/Front_essetrack;component/Assets/Avatar_femme.png"));
            AvatarPopup.IsOpen = false;
        }

        private void OnSelectCustomPhoto(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                ProfileAvatar.Source = new BitmapImage(new Uri(openFileDialog.FileName));
            }
            AvatarPopup.IsOpen = false;
        }
    }
}
