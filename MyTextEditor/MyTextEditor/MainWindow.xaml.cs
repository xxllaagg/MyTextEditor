using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace MyTextEditor
{
    public partial class MainWindow : Window
    {
        private string currentFilePath = null;
        private bool isTextChanged = false;

        public MainWindow()
        {
            InitializeComponent();
            OutputTextBox.Text = "Результаты работы будут отображаться здесь.\n";
        }

        // ================= ФАЙЛ =================
        private void New_Click(object sender, RoutedEventArgs e)
        {
            if (CheckSaveChanges())
            {
                EditorTextBox.Clear();
                currentFilePath = null;
                isTextChanged = false;
                UpdateTitle();
                StatusText.Text = "Создан новый файл";
                OutputTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] Новый файл создан\n");
            }
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckSaveChanges()) return;

            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    EditorTextBox.Text = File.ReadAllText(dlg.FileName);
                    currentFilePath = dlg.FileName;
                    isTextChanged = false;
                    UpdateTitle();
                    StatusText.Text = $"Открыт: {dlg.FileName}";
                    OutputTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] Открыт файл: {dlg.FileName}\n");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при открытии файла: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveAs_Click(sender, e);
            }
            else
            {
                try
                {
                    File.WriteAllText(currentFilePath, EditorTextBox.Text);
                    isTextChanged = false;
                    UpdateTitle();
                    StatusText.Text = $"Сохранено: {currentFilePath}";
                    OutputTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] Файл сохранен\n");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveAs_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog();
            dlg.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    File.WriteAllText(dlg.FileName, EditorTextBox.Text);
                    currentFilePath = dlg.FileName;
                    isTextChanged = false;
                    UpdateTitle();
                    StatusText.Text = $"Сохранено как: {dlg.FileName}";
                    OutputTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] Файл сохранен как: {dlg.FileName}\n");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            if (CheckSaveChanges())
                Application.Current.Shutdown();
        }

        // ================= ПРАВКА =================
        private void Undo_Click(object sender, RoutedEventArgs e)
        {
            if (EditorTextBox.CanUndo)
            {
                EditorTextBox.Undo();
                StatusText.Text = "Отмена действия";
            }
        }

        private void Redo_Click(object sender, RoutedEventArgs e)
        {
            if (EditorTextBox.CanRedo)
            {
                EditorTextBox.Redo();
                StatusText.Text = "Повтор действия";
            }
        }

        private void Cut_Click(object sender, RoutedEventArgs e)
        {
            EditorTextBox.Cut();
            StatusText.Text = "Вырезано";
        }

        private void Copy_Click(object sender, RoutedEventArgs e)
        {
            EditorTextBox.Copy();
            StatusText.Text = "Скопировано";
        }

        private void Paste_Click(object sender, RoutedEventArgs e)
        {
            EditorTextBox.Paste();
            StatusText.Text = "Вставлено";
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            EditorTextBox.SelectedText = "";
            StatusText.Text = "Удалено";
        }

        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            EditorTextBox.SelectAll();
            StatusText.Text = "Выделено всё";
        }

        // ================= СПРАВКА =================
        private void Help_Click(object sender, RoutedEventArgs e)
        {
            string helpText = "СПРАВКА - реализованные функции:\n\n" +
                "ФАЙЛ: Создать, Открыть, Сохранить, Сохранить как, Выход\n" +
                "ПРАВКА: Отменить, Повторить, Вырезать, Копировать, Вставить, Удалить, Выделить всё\n" +
                "ТЕКСТ: Информационные окна (будет реализовано позже)\n" +
                "ПУСК: Запуск анализатора (будет реализовано позже)";

            MessageBox.Show(helpText, "Справка", MessageBoxButton.OK, MessageBoxImage.Information);
            OutputTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] Открыто окно справки\n");
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            string aboutText = "Лабораторная работа 1. Разработка пользовательского интерфейса (GUI) для языкового процессора\n" +
                "Автор: Фоос Антон\n" +
                "Программа является основой для языкового процессора.";

            MessageBox.Show(aboutText, "О программе", MessageBoxButton.OK, MessageBoxImage.Information);
            OutputTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] Открыто окно 'О программе'\n");
        }

        // ================= МЕНЮ ТЕКСТ =================
        private void Task_Click(object sender, RoutedEventArgs e)
            => ShowTextWindow("Постановка задачи", "Текст постановки задачи...");
        private void Grammar_Click(object sender, RoutedEventArgs e)
            => ShowTextWindow("Грамматика", "Описание грамматики...");
        private void GrammarType_Click(object sender, RoutedEventArgs e)
            => ShowTextWindow("Классификация грамматики", "Типы грамматик...");
        private void AnalysisMethod_Click(object sender, RoutedEventArgs e)
            => ShowTextWindow("Метод анализа", "Метод синтаксического анализа...");
        private void Example_Click(object sender, RoutedEventArgs e)
            => ShowTextWindow("Тестовый пример", "Пример текста для анализа...");
        private void References_Click(object sender, RoutedEventArgs e)
            => ShowTextWindow("Список литературы", "Список литературы...");
        private void SourceCode_Click(object sender, RoutedEventArgs e)
            => ShowTextWindow("Исходный код программы", "Здесь будет исходный код...");

        private void RunAnalyzer_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Запуск анализатора (заглушка)", "Пуск");
            OutputTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] Анализатор запущен\n");
        }

        private void ShowTextWindow(string title, string content)
        {
            MessageBox.Show(content, title, MessageBoxButton.OK, MessageBoxImage.Information);
            OutputTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] Открыто окно '{title}'\n");
        }

        // ================= ВСПОМОГАТЕЛЬНОЕ =================
        private void EditorTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            isTextChanged = true;
            UpdateTitle();
        }

        private bool CheckSaveChanges()
        {
            if (!isTextChanged) return true;

            var result = MessageBox.Show("Сохранить изменения в файле?", "Сохранение",
                MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Save_Click(null, null);
                return true;
            }
            else if (result == MessageBoxResult.No) return true;
            else return false;
        }

        private void UpdateTitle()
        {
            string title = "MyTextEditor";
            if (!string.IsNullOrEmpty(currentFilePath))
                title += $" - {System.IO.Path.GetFileName(currentFilePath)}";
            if (isTextChanged) title += "*";
            this.Title = title;
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (!CheckSaveChanges()) e.Cancel = true;
            base.OnClosing(e);
        }
    }
}