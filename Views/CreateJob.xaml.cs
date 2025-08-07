using System;
using System.Windows;
using Microsoft.Win32;
using Front_essetrack.Models;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.Generic;
using Front_essetrack.Views.Shared;

namespace Front_essetrack.Views
{
    public partial class CreateJob : Window
    {
        public AssignedJob CreatedJob { get; private set; }

        public CreateJob()
        {
            InitializeComponent();
            InitializeEvents();
            LoadOwners();
            
            // Centrer la fenêtre sur l'écran
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        private void LoadOwners()
        {
            // Liste des owners (identique à celle de AssignedJobsPage)
            var owners = new List<string>
            {
                "John Doe",
                "Jane Smith",
                "Mike Johnson",
                "Sarah Williams",
                "David Brown"
            };

            JobOwnerComboBox.ItemsSource = owners;
            JobOwnerComboBox.SelectedIndex = -1; // Aucune sélection par défaut
        }

        private void InitializeEvents()
        {
            // Effacer le texte par défaut lors du focus
            JobTitleTextBox.GotFocus += (s, e) => {
                if (JobTitleTextBox.Text == "Please enter the job Title")
                    JobTitleTextBox.Text = string.Empty;
            };

            JobDescriptionTextBox.GotFocus += (s, e) => {
                if (JobDescriptionTextBox.Text == "Description")
                    JobDescriptionTextBox.Text = string.Empty;
            };

            // Remettre le texte par défaut si vide lors de la perte du focus
            JobTitleTextBox.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(JobTitleTextBox.Text))
                    JobTitleTextBox.Text = "Please enter the job Title";
            };

            JobDescriptionTextBox.LostFocus += (s, e) => {
                if (string.IsNullOrWhiteSpace(JobDescriptionTextBox.Text))
                    JobDescriptionTextBox.Text = "Description";
            };
        }

        private void OnAddExcelClick(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Excel Files|*.xlsx;*.xls",
                Title = "Select an Excel file"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                ExcelFilePathTextBox.Text = openFileDialog.FileName;
            }
        }

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void OnCreateJobClick(object sender, RoutedEventArgs e)
        {
            // Vérifier si les valeurs par défaut n'ont pas été modifiées
            if (JobTitleTextBox.Text == "Please enter the job Title" ||
                JobOwnerComboBox.SelectedItem == null ||
                JobDescriptionTextBox.Text == "Description")
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var newJob = new AssignedJob
                {
                    Title = JobTitleTextBox.Text,
                    Job = JobTitleTextBox.Text,
                    Status = "In Progress",
                    Owner = JobOwnerComboBox.SelectedItem.ToString(),
                    Assets = 0,
                    IsSelected = false,
                    Company = "K2 Inspections Inc.",
                    ETStatus = "Out ET",
                    AssignedJobs = 1
                };

                CreatedJob = newJob;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating job: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void JobOwnerComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Gérer le changement de sélection ici si nécessaire
        }
    }
}