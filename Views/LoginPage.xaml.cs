using System.Net.Http;
using System.Text.Json;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Front_essetrack.Views.Shared;
using Front_essetrack.Services;
using Front_essetrack.dto;

namespace Front_essetrack.Views
{
    public partial class LoginPage : Page
    {
        private bool isPasswordVisible = false;
        private readonly UserService _userService;

        public LoginPage()
        {
            InitializeComponent();
            UpdatePasswordPlaceholder();
            _userService = UserService.Instance;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdatePasswordPlaceholder();
        }

        private void UpdatePasswordPlaceholder()
        {
            PasswordPlaceholder.Visibility = string.IsNullOrEmpty(PasswordBox.Password) ? Visibility.Visible : Visibility.Collapsed;
        }

        private bool IsOnline()
        {
            try
            {
                using (var client = new HttpClient())
                using (var response = client.GetAsync("https://www.google.com").Result)
                {
                    return response.IsSuccessStatusCode;
                }
            }
            catch
            {
                return false;
            }
        }

        private string HashPassword(string input)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = sha256.ComputeHash(inputBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }


        private void ShowPasswordButton_Click(object sender, RoutedEventArgs e)
        {
            isPasswordVisible = !isPasswordVisible;
            if (isPasswordVisible)
            {
                PasswordVisible.Text = PasswordBox.Password;
                PasswordBox.Visibility = Visibility.Collapsed;
                PasswordVisible.Visibility = Visibility.Visible;
                PasswordPlaceholder.Visibility = string.IsNullOrEmpty(PasswordVisible.Text) ? Visibility.Visible : Visibility.Collapsed;
            }
            else
            {
                PasswordBox.Password = PasswordVisible.Text;
                PasswordBox.Visibility = Visibility.Visible;
                PasswordVisible.Visibility = Visibility.Collapsed;
                UpdatePasswordPlaceholder();
            }
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string password_input = isPasswordVisible ? PasswordVisible.Text : PasswordBox.Password;
            string email_input = EmailTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(email_input) || string.IsNullOrWhiteSpace(password_input))
            {
                System.Diagnostics.Debug.WriteLine("Email and password are required.");
                return;
            }

            string hashedInputPassword = HashPassword(password_input);

            if (IsOnline())
            {
                try
                {
                    using (var httpClient = new HttpClient())
                    {
                        var requestBody = new
                        {
                            email = email_input,
                            password = password_input
                        };

                        var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
                        var response = await httpClient.PostAsync("https://app.essetrack.com/report/apis/login.php", content);

                        if (response.IsSuccessStatusCode)
                        {
                            string responseBody = await response.Content.ReadAsStringAsync();
                            var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseBody);

                            if (loginResponse != null && loginResponse.status == 1 && loginResponse.data != null)
                            {
                                // Save login info
                                Properties.Settings.Default.Token = loginResponse.token;
                                try
                                {
                                    string sample = loginResponse.token != null && loginResponse.token.Length > 8
                                        ? loginResponse.token.Substring(0, 8) + "..."
                                        : loginResponse.token ?? "null";
                                    System.Diagnostics.Trace.WriteLine($"[Login] Saved token present: {(!string.IsNullOrEmpty(loginResponse.token))}, length={loginResponse.token?.Length ?? 0}, sample={sample}");
                                    string logPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "app_debug.log");
                                    System.IO.File.AppendAllText(logPath, $"[Login] Saved token present: {(!string.IsNullOrEmpty(loginResponse.token))}, length={loginResponse.token?.Length ?? 0}, sample={sample}" + System.Environment.NewLine);
                                }
                                catch { }
                                Properties.Settings.Default.FirstName = loginResponse.data.name;
                                Properties.Settings.Default.LastName = loginResponse.data.last_name;
                                Properties.Settings.Default.Email = loginResponse.data.email;
                                Properties.Settings.Default.Title = loginResponse.data.company_name;
                                Properties.Settings.Default.Role = loginResponse.data.type_role;
                                Properties.Settings.Default.UserToken = loginResponse.data.token_key;

                                // Save credentials for offline login
                                Properties.Settings.Default.SavedEmail = email_input;
                                Properties.Settings.Default.SavedPasswordHash = hashedInputPassword;

                                Properties.Settings.Default.Save();

                                var mainWindow = Application.Current.MainWindow as MainWindow;
                                if (mainWindow?.MainFrame != null)
                                {
                                    var mainLayout = new MainLayout();
                                    mainWindow.MainFrame.Content = mainLayout;
                                    mainLayout.NavigateTo(new DashboardPage());
                                }
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine(loginResponse?.message ?? "Login failed. Please try again.");
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"Login failed: {response.ReasonPhrase}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"An error occurred: {ex.Message}");
                }
            }
            else
            {
                // Offline Login
                string savedEmail = Properties.Settings.Default.SavedEmail;
                string savedHash = Properties.Settings.Default.SavedPasswordHash;

                if (email_input == savedEmail && hashedInputPassword == savedHash)
                {
                    System.Diagnostics.Debug.WriteLine("Logged in offline successfully.");
                    var mainWindow = Application.Current.MainWindow as MainWindow;
                    if (mainWindow?.MainFrame != null)
                    {
                        var mainLayout = new MainLayout();
                        mainWindow.MainFrame.Content = mainLayout;
                        mainLayout.NavigateTo(new DashboardPage());
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Offline login failed. Credentials don't match saved ones.");
                }
            }
        }


    }
}