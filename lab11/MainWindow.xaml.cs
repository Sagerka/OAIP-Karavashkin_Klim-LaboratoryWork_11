using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace lab11
{
    public partial class MainWindow : Window
    {
        private string _currentRole;
        private Client? _selectedClient;

        public MainWindow(string role)
        {
            InitializeComponent();
            _currentRole = role;
            RoleDisplay.Text = $"Роль: {_currentRole}";
            ApplyRoleSettings();
            LoadData();
        }

        private void ApplyRoleSettings()
        {
            bool isAdmin = _currentRole == "Администратор";
            BtnAdd.IsEnabled = isAdmin;
            BtnUpdate.IsEnabled = isAdmin;
            BtnDelete.IsEnabled = isAdmin;
            TxtName.IsEnabled = isAdmin;
            TxtSurname.IsEnabled = isAdmin;
            TxtEmail.IsEnabled = isAdmin;
            TxtPassword.IsEnabled = isAdmin;
            DpBirthDate.IsEnabled = isAdmin;
            TxtGoal.IsEnabled = isAdmin;

            if (isAdmin)
            {
                PasswordColumn.Visibility = Visibility.Visible;
            }
            else
            {
                PasswordColumn.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadData()
        {
            try
            {
                using var db = new AppDbContext();
                ClientsDataGrid.ItemsSource = db.Clients.ToList();
                HideError();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void ClientsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is Client selected)
            {
                _selectedClient = selected;
                TxtName.Text = selected.Name;
                TxtSurname.Text = selected.Surname;
                TxtEmail.Text = selected.Email;

                if (_currentRole == "Администратор")
                {
                    TxtPassword.Text = selected.Password;
                }
                else
                {
                    TxtPassword.Text = "";
                }

                DpBirthDate.SelectedDate = selected.BirthDate;
                TxtGoal.Text = selected.Goal;
            }
            else
            {
                _selectedClient = null;
                ClearInputs();
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            ClearInputs();
            ClientsDataGrid.SelectedItem = null;
            _selectedClient = null;
            LoadData();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (_currentRole != "Администратор") { ShowError("Только администратор может добавлять данные!"); return; }
            if (!ValidateInput()) return;
            try
            {
                using var db = new AppDbContext();
                if (db.Clients.Any(c => c.Email == TxtEmail.Text.Trim())) { ShowError("Клиент с таким Email уже существует!"); return; }
                var client = new Client
                {
                    Name = TxtName.Text.Trim(),
                    Surname = TxtSurname.Text.Trim(),
                    Email = TxtEmail.Text.Trim(),
                    Password = TxtPassword.Text,
                    BirthDate = DpBirthDate.SelectedDate ?? DateTime.Now,
                    Goal = TxtGoal.Text.Trim()
                };
                db.Clients.Add(client);
                db.SaveChanges();
                LoadData();
                ClearInputs();
                ShowError("Клиент успешно добавлен!", true);
            }
            catch (Exception ex) { ShowError($"Ошибка при добавлении: {ex.Message}"); }
        }

        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (_currentRole != "Администратор") { ShowError("Только администратор может изменять данные!"); return; }
            if (_selectedClient == null) { ShowError("Выберите клиента в таблице для обновления!"); return; }
            if (!ValidateInput()) return;
            try
            {
                using var db = new AppDbContext();
                var client = db.Clients.Find(_selectedClient.Id);
                if (client != null)
                {
                    if (db.Clients.Any(c => c.Email == TxtEmail.Text.Trim() && c.Id != client.Id)) { ShowError("Клиент с таким Email уже существует!"); return; }
                    client.Name = TxtName.Text.Trim();
                    client.Surname = TxtSurname.Text.Trim();
                    client.Email = TxtEmail.Text.Trim();
                    client.Password = TxtPassword.Text;
                    client.BirthDate = DpBirthDate.SelectedDate ?? DateTime.Now;
                    client.Goal = TxtGoal.Text.Trim();
                    db.SaveChanges();
                    LoadData();
                    ShowError("Данные успешно обновлены!", true);
                }
            }
            catch (Exception ex) { ShowError($"Ошибка при обновлении: {ex.Message}"); }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_currentRole != "Администратор") { ShowError("Только администратор может удалять данные!"); return; }
            if (_selectedClient == null) { ShowError("Выберите клиента в таблице для удаления!"); return; }
            var result = MessageBox.Show($"Удалить клиента {_selectedClient.Name} {_selectedClient.Surname}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using var db = new AppDbContext();
                    var client = db.Clients.Find(_selectedClient.Id);
                    if (client != null)
                    {
                        db.Clients.Remove(client);
                        db.SaveChanges();
                        LoadData();
                        ClearInputs();
                        _selectedClient = null;
                        ShowError("Клиент успешно удален!", true);
                    }
                }
                catch (Exception ex) { ShowError($"Ошибка при удалении: {ex.Message}"); }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text)) { ShowError("Имя обязательно для заполнения!"); return false; }
            if (TxtName.Text != TxtName.Text.Trim()) { ShowError("Имя не должно содержать пробелы в начале и конце!"); return false; }
            if (!Regex.IsMatch(TxtName.Text, @"^[а-яА-ЯёЁ]+(\s[а-яА-ЯёЁ]+)*$")) { ShowError("Имя должно содержать только русские буквы!"); return false; }
            if (TxtName.Text.Trim().Length < 2 || TxtName.Text.Trim().Length > 50) { ShowError("Имя должно содержать от 2 до 50 символов!"); return false; }

            if (string.IsNullOrWhiteSpace(TxtSurname.Text)) { ShowError("Фамилия обязательна для заполнения!"); return false; }
            if (TxtSurname.Text != TxtSurname.Text.Trim()) { ShowError("Фамилия не должна содержать пробелы в начале и конце!"); return false; }
            if (!Regex.IsMatch(TxtSurname.Text, @"^[а-яА-ЯёЁ]+(\s[а-яА-ЯёЁ]+)*$")) { ShowError("Фамилия должна содержать только русские буквы!"); return false; }
            if (TxtSurname.Text.Trim().Length < 2 || TxtSurname.Text.Trim().Length > 50) { ShowError("Фамилия должна содержать от 2 до 50 символов!"); return false; }

            if (string.IsNullOrWhiteSpace(TxtEmail.Text)) { ShowError("Email обязателен для заполнения!"); return false; }
            if (TxtEmail.Text.Contains(" ")) { ShowError("Email не должен содержать пробелы!"); return false; }
            if (Regex.IsMatch(TxtEmail.Text, @"[а-яА-ЯёЁ]")) { ShowError("Email не должен содержать русские буквы!"); return false; }
            if (!Regex.IsMatch(TxtEmail.Text, @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$")) { ShowError("Введите корректный Email!"); return false; }

            if (string.IsNullOrWhiteSpace(TxtPassword.Text)) { ShowError("Пароль обязателен для заполнения!"); return false; }
            if (TxtPassword.Text.Contains(" ")) { ShowError("Пароль не должен содержать пробелы!"); return false; }
            if (Regex.IsMatch(TxtPassword.Text, @"[а-яА-ЯёЁ]")) { ShowError("Пароль не должен содержать русские буквы!"); return false; }
            if (!Regex.IsMatch(TxtPassword.Text, @"^[a-zA-Z0-9!@#$%^&*()_+\-=\[\]{};':"",.<>/?\\|]+$")) { ShowError("Пароль содержит недопустимые символы!"); return false; }
            if (TxtPassword.Text.Length < 6) { ShowError("Пароль должен содержать не менее 6 символов!"); return false; }
            if (TxtPassword.Text.Length > 100) { ShowError("Пароль не должен превышать 100 символов!"); return false; }

            if (DpBirthDate.SelectedDate == null) { ShowError("Выберите дату рождения!"); return false; }
            if (DpBirthDate.SelectedDate.Value > DateTime.Today) { ShowError("Дата рождения не может быть в будущем!"); return false; }

            if (!string.IsNullOrWhiteSpace(TxtGoal.Text) && TxtGoal.Text.Length > 200) { ShowError("Цель тренировок не должна превышать 200 символов!"); return false; }

            return true;
        }

        private void ClearInputs()
        {
            TxtName.Text = string.Empty;
            TxtSurname.Text = string.Empty;
            TxtEmail.Text = string.Empty;
            TxtPassword.Text = string.Empty;
            DpBirthDate.SelectedDate = null;
            TxtGoal.Text = string.Empty;
            HideError();
        }

        private void ShowError(string message, bool isSuccess = false)
        {
            LblError.Text = message;
            LblError.Foreground = isSuccess ? Brushes.Green : Brushes.Red;
            LblError.Visibility = Visibility.Visible;
        }

        private void HideError() => LblError.Visibility = Visibility.Collapsed;
    }
}