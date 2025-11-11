using System;
using System.Windows;
using System.Windows.Controls;

namespace Test
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }



        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            ItemsListView.Items.Add(InputTextBox.Text);
            InputTextBox.Clear();
        }

        private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
          
        }
    }
}