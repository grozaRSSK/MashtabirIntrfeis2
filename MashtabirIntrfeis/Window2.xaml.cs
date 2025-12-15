using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MashtabirIntrfeis
{
    /// <summary>
    /// Логика взаимодействия для Window2.xaml
    /// </summary>
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();
            LoadConfig();
        }

            private const string CONFIG_FILE = "config.ini";  // Константы для файла конфигурации
            private const int MIN_SIZE = 1;
            private const int MAX_SIZE = 20;

            public int Rows { get; private set; } // Свойства для передачи данных в главное окно
            public int Columns { get; private set; }

            private void LoadConfig()             // Загрузка настроек из файла
            {
                try
                {
                    if (File.Exists(CONFIG_FILE))
                    {
                        string[] lines = File.ReadAllLines(CONFIG_FILE);

                        foreach (string line in lines)
                        {
                            string[] parts = line.Split('=');
                            if (parts.Length == 2)
                            {
                                string key = parts[0].Trim();
                                string value = parts[1].Trim();

                                if (key == "Rows" && int.TryParse(value, out int rows))
                                {
                                    txtRows.Text = rows.ToString();
                                }
                                else if (key == "Columns" && int.TryParse(value, out int cols))
                                {
                                    txtColumns.Text = cols.ToString();
                                }
                            }
                        }
                    }
                    else
                    {
                        txtRows.Text = "5";
                        txtColumns.Text = "5";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки настроек: {ex.Message}",
                                  "Ошибка");
                    txtRows.Text = "5";
                    txtColumns.Text = "5";
                }
            }

            private void SaveConfig(int rows, int columns)  // Сохранение настроек в файл
            {
                try
                {
                    using (StreamWriter writer = new StreamWriter(CONFIG_FILE))
                    {
                        writer.WriteLine($"Rows={rows}");
                        writer.WriteLine($"Columns={columns}");
                        writer.WriteLine($"LastModified={DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения настроек: {ex.Message}",
                                  "Ошибка");
                }
            }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e) // Валидация
        {
            for (int i = 0; i < e.Text.Length; i++)
            {
                if (!char.IsDigit(e.Text[i]))
                {
                    e.Handled = true;
                    return;
                }
            }
        }


        private void btnSave_Click(object sender, RoutedEventArgs e)
            {

                if (!int.TryParse(txtRows.Text, out int rows) ||
                    !int.TryParse(txtColumns.Text, out int columns))
                {
                    MessageBox.Show("Введите корректные числовые значения!",
                                  "Ошибка");
                    return;
                }

                if (rows < MIN_SIZE || rows > MAX_SIZE ||
                    columns < MIN_SIZE || columns > MAX_SIZE)
                {
                    MessageBox.Show($"Размеры должны быть в диапазоне от {MIN_SIZE} до {MAX_SIZE}!",
                                  "Ошибка");
                    return;
                }

                SaveConfig(rows, columns);

                Rows = rows;
                Columns = columns;

                DialogResult = true;
                Close();
            }

            private void btnCancel_Click(object sender, RoutedEventArgs e)
            {
                DialogResult = false;
                Close();
            }
        
    }
}

