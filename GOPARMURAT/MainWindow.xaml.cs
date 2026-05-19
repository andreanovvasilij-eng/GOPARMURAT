using System;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace GOPARMURAT
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int userNumber;
        private int attempts;
        public MainWindow()
        {
            InitializeComponent();
        }


        private void startGame()
        {
            Random random = new Random();
            userNumber = random.Next(1, 101);
            attempts = 0;
            TextBoxUserNumber.Text = "Введите число от 1 до 100";
        }

        private void Button_Click(object sender, RoutedEventArgs e) // проверить число пользователя
        {
            if (!int.TryParse(TextBoxUserNumber.Text, out int userGuess))
            {
                TextBlockHint.Text = "Введите корректное число";
                return;
            }

            if (userGuess < 1 || userGuess > 100)
            {
                TextBlockHint.Text = "Число должно быть от 1 до 100";
                return;
            }

            attempts++;
            TextBlockAttempt.Text = $"Число попыток {attempts}";

            if (userGuess < userNumber)
            {
                TextBlockHint.Text = "Загаданное число больше";
            }
            else if (userGuess > userNumber)
            {
                TextBlockHint.Text = "Загаданное число меньше";
            }
            else 
            {
                TextBlockHint.Text = "Вы угадали число";
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e) // Начать новую игру
        {
            startGame();
        }
    }
}
