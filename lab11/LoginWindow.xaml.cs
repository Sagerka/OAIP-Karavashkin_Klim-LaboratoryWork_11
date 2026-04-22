using System.Windows;
using System.Windows.Controls;
namespace lab11
{
    public partial class LoginWindow : Window
    {
        public string SelectedRole { get; private set; } = "Администратор";
        public LoginWindow()
        {
            InitializeComponent();
            UpdateInfo();
            RoleComboBox.SelectionChanged += (s, e) => UpdateInfo();
        }
        private void UpdateInfo()
        {
            if (RoleComboBox.SelectedItem is ComboBoxItem item)
            {
                string role = item.Content.ToString() ?? "";
                LblInfo.Text = role == "Администратор" ? "Режим администратора:\n- Добавление, изменение и удаление клиентов\n- Просмотр всех данных" : "Режим клиента:\n- Только просмотр данных\n- Редактирование заблокировано";
            }
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (RoleComboBox.SelectedItem is ComboBoxItem item)
            {
                SelectedRole = item.Content.ToString() ?? "";
                DialogResult = true;
            }
        }
        private void BtnCancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
    }
}