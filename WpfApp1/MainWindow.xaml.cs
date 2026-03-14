using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Xml.Serialization;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<Subject> Subjects { get; set; }
        private ICollectionView _view;

        public MainWindow()
        {
            InitializeComponent();

            Subjects = new ObservableCollection<Subject>();

            // Проверка на null для безопасности
            if (SubjectsGrid != null)
            {
                SubjectsGrid.ItemsSource = Subjects;
                _view = CollectionViewSource.GetDefaultView(SubjectsGrid.ItemsSource);
                _view.Filter = FilterSubjects;
            }
        }

        private void AddSubject_Click(object sender, RoutedEventArgs e)
        {
            if (Subjects != null)
            {
                Subjects.Add(new Subject
                {
                    Name = "Новая дисциплина",
                    Type = "Экзамен",
                    Status = "Не начато"
                });
                StatusText.Text = "Добавлена новая строка";
            }
        }

        private void DeleteSubject_Click(object sender, RoutedEventArgs e)
        {
            if (SubjectsGrid?.SelectedItem is Subject selectedSubject)
            {
                Subjects.Remove(selectedSubject);
                StatusText.Text = "Дисциплина удалена";
            }
            else
            {
                MessageBox.Show("Выберите дисциплину для удаления!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private bool FilterSubjects(object item)
        {
            if (item is Subject subject)
            {
                string filterValue = (FilterCombo?.SelectedItem as ComboBoxItem)?.Content?.ToString();
                if (string.IsNullOrEmpty(filterValue)) return true;

                if (filterValue == "Все") return true;
                if (filterValue == "Экзамен") return subject.Type == "Экзамен";
                if (filterValue == "Зачет") return subject.Type == "Зачет";
                if (filterValue == "Сдано") return subject.Status == "Сдано";
                if (filterValue == "Не сдано") return subject.Status == "Не сдано";
            }
            return true;
        }

        private void FilterCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _view?.Refresh();
        }

        private void SaveToFile_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "XML Files|*.xml",
                FileName = "subjects.xml"
            };

            if (saveDialog.ShowDialog() == true)
            {
                try
                {
                    var serializer = new XmlSerializer(typeof(ObservableCollection<Subject>));
                    using (var writer = new StreamWriter(saveDialog.FileName))
                    {
                        serializer.Serialize(writer, Subjects);
                    }
                    StatusText.Text = $"Данные сохранены в {saveDialog.FileName}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}");
                }
            }
        }

        private void LoadFromFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "XML Files|*.xml"
            };

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    var serializer = new XmlSerializer(typeof(ObservableCollection<Subject>));
                    using (var reader = new StreamReader(openDialog.FileName))
                    {
                        var loadedSubjects = (ObservableCollection<Subject>)serializer.Deserialize(reader);
                        Subjects.Clear();
                        if (loadedSubjects != null)
                        {
                            foreach (var sub in loadedSubjects)
                            {
                                Subjects.Add(sub);
                            }
                        }
                    }
                    StatusText.Text = $"Данные загружены из {openDialog.FileName}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки: {ex.Message}");
                }
            }
        }
    }
}