using System;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace SimpleTextEditor
{
    public partial class MainWindow : Window
    {
        private string currentFilePath;
        private string originalText = "";

        public MainWindow()
        {
            InitializeComponent();
            Title = "Текстовый редактор - Новый файл";
        }

        private void NewButton_Click(object sender, RoutedEventArgs e)
        {
            if (CheckSaveChanges())
            {
                TextEditor.Text = "";
                currentFilePath = null;
                originalText = "";
                Title = "Текстовый редактор - Новый файл";
            }
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckSaveChanges()) return;

            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Открыть файл"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    string content = File.ReadAllText(openDialog.FileName);
                    TextEditor.Text = content;
                    currentFilePath = openDialog.FileName;
                    originalText = content;
                    Title = $"Текстовый редактор - {Path.GetFileName(currentFilePath)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии файла: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveAsFile();
            }
            else
            {
                SaveToFile(currentFilePath);
            }
        }

        private void SaveAsButton_Click(object sender, RoutedEventArgs e)
        {
            SaveAsFile();
        }

        private void SaveAsFile()
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*",
                Title = "Сохранить файл как"
            };

            if (saveDialog.ShowDialog() == true)
            {
                SaveToFile(saveDialog.FileName);
            }
        }

        private void SaveToFile(string filePath)
        {
            try
            {
                File.WriteAllText(filePath, TextEditor.Text);
                currentFilePath = filePath;
                originalText = TextEditor.Text;
                Title = $"Текстовый редактор - {Path.GetFileName(currentFilePath)}";

                MessageBox.Show("Файл успешно сохранен!", "Успех",
                              MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CheckSaveChanges()
        {
            if (TextEditor.Text != originalText)
            {
                MessageBoxResult result = MessageBox.Show(
                    "Сохранить изменения в текущем файле?",
                    "Текстовый редактор",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    SaveFile();
                    return true;
                }
                else if (result == MessageBoxResult.No)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        private void TextEditor_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            // Можно добавить индикатор изменений в заголовок
            string baseTitle = "Текстовый редактор";
            string fileName = string.IsNullOrEmpty(currentFilePath) ? "Новый файл" : Path.GetFileName(currentFilePath);

            if (TextEditor.Text != originalText)
            {
                Title = $"{baseTitle} - {fileName} *";
            }
            else
            {
                Title = $"{baseTitle} - {fileName}";
            }
        }

        private void SaveFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveAsFile();
            }
            else
            {
                SaveToFile(currentFilePath);
            }
        }
    }
}