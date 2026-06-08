using System;
using System.Windows;
using Microsoft.Data.SqlClient;

namespace PhoneBook.Views
{
    public partial class ServerSelectionWindow : Window
    {
        public string ConnectionString { get; private set; } = string.Empty;

        public ServerSelectionWindow()
        {
            InitializeComponent();
        }

        private void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            string server = ServerNameTextBox.Text.Trim();
            string db = DbNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(db))
            {
                MessageBox.Show("Заполните имя сервера и базы данных.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Строка подключения с Windows-аутентификацией и обходом проверки сертификата
            string connString = $"Data Source={server};Initial Catalog={db};Integrated Security=True;TrustServerCertificate=True";

            try
            {
                // Быстрая проверка связи с СУБД
                using (var connection = new SqlConnection(connString))
                {
                    connection.Open();
                }

                ConnectionString = connString;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к {server}:\n{ex.Message}", "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}