using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TicTacToe
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        char activePlayer;
        int scoreX, scoreO;
        Button clickedButton;
        int tag;
        bool playerXWon;
        bool playerOWon;
        int usedButtons;
        List<int> clickedButtonIDs = new List<int> { };
        public MainWindow()
        {
            InitializeComponent();

            newGame();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            clickedButton = sender as Button;
            

            if (clickedButton.Content.Equals("") && !playerXWon && !playerOWon)
            {
                clickedButton.Content = activePlayer;
                switchPlayer();
                PlayerLabel.Content = "Player: " + activePlayer;
                //clickedButton.IsEnabled = false;
                tag = int.Parse(clickedButton.Tag.ToString());
                clickedButtonIDs.Add(tag);
                usedButtons++;
                checkForWin();
            }

            

        }

        public void checkForWin()
        {
            /*
            if (clickedButton == Button1)
            {
                clickedButtonIDs.Add(1);
            }

            if (clickedButton == Button2)
            {
                clickedButtonIDs.Add(2);
            }

            if (clickedButton == Button3)
            {
                clickedButtonIDs.Add(3);
            }

            if (clickedButton == Button4)
            {
                clickedButtonIDs.Add(4);
            }

            if (clickedButton == Button5)
            {
                clickedButtonIDs.Add(5);
            }

            if (clickedButton == Button6)
            {
                clickedButtonIDs.Add(6);
            }

            if (clickedButton == Button7)
            {
                clickedButtonIDs.Add(7);
            }

            if (clickedButton == Button8)
            {
                clickedButtonIDs.Add(8);
            }

            if (clickedButton == Button9)
            {
                clickedButtonIDs.Add(9);
            }
            */

            if (!Button1.Content.Equals("") && !Button2.Content.Equals("") && !Button3.Content.Equals(""))
            {
                if (Button1.Content.Equals(Button2.Content) && Button1.Content.Equals(Button3.Content))
                {
                    if (Button1.Content.Equals('X'))
                    {
                        playerOWon = false;
                        playerXWon = true;
                        
                    }

                    if (Button1.Content.Equals('O'))
                    {
                        playerXWon = false;
                        playerOWon = true;
                    }
                    Button1.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button2.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button3.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    endGame();
                }


                //deactivateAll();

            } // Reihe Oben

            if (!Button4.Content.Equals("") && !Button5.Content.Equals("") && !Button6.Content.Equals(""))
            {
                if (Button4.Content.Equals(Button5.Content) && Button4.Content.Equals(Button6.Content))
                {
                    if (Button4.Content.Equals('X'))
                    {
                        playerOWon = false;
                        playerXWon = true;
                    }

                    if (Button4.Content.Equals('O'))
                    {
                        playerXWon = false;
                        playerOWon = true;
                    }
                    Button4.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button5.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button6.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    endGame();
                }


                //deactivateAll();

            } // Reihe Mitte

            if (!Button7.Content.Equals("") && !Button8.Content.Equals("") && !Button9.Content.Equals(""))
            {
                if (Button7.Content.Equals(Button8.Content) && Button7.Content.Equals(Button9.Content))
                {
                    if (Button7.Content.Equals('X'))
                    {
                        playerOWon = false;
                        playerXWon = true;
                    }

                    if (Button7.Content.Equals('O'))
                    {
                        playerXWon = false;
                        playerOWon = true;
                    }
                    Button7.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button8.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button9.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    endGame();
                }


                //deactivateAll();

            } // Reihe Unten


            if (!Button1.Content.Equals("") && !Button4.Content.Equals("") && !Button7.Content.Equals(""))
            {
                if (Button1.Content.Equals(Button4.Content) && Button1.Content.Equals(Button7.Content))
                {
                    if (Button1.Content.Equals('X'))
                    {
                        playerOWon = false;
                        playerXWon = true;
                    }

                    if (Button1.Content.Equals('O'))
                    {
                        playerXWon = false;
                        playerOWon = true;
                    }
                    Button1.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button4.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button7.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    endGame();
                }

            } // Spalte Links

            if (!Button2.Content.Equals("") && !Button5.Content.Equals("") && !Button8.Content.Equals(""))
            {
                if (Button2.Content.Equals(Button5.Content) && Button2.Content.Equals(Button8.Content))
                {
                    if (Button2.Content.Equals('X'))
                    {
                        playerOWon = false;
                        playerXWon = true;
                    }

                    if (Button2.Content.Equals('O'))
                    {
                        playerXWon = false;
                        playerOWon = true;
                    }
                    Button2.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button5.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button8.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    endGame();
                }


                //deactivateAll();

            } // Spalte Mitte

            if (!Button3.Content.Equals("") && !Button6.Content.Equals("") && !Button9.Content.Equals(""))
            {
                if (Button3.Content.Equals(Button6.Content) && Button3.Content.Equals(Button9.Content))
                {
                    if (Button3.Content.Equals('X'))
                    {
                        playerOWon = false;
                        playerXWon = true;
                    }

                    if (Button3.Content.Equals('O'))
                    {
                        playerXWon = false;
                        playerOWon = true;
                    }
                    Button3.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button6.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button9.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    endGame();
                }


                

            } // Spalte Rechts


            if (!Button1.Content.Equals("") && !Button5.Content.Equals("") && !Button9.Content.Equals(""))
            {
                if (Button1.Content.Equals(Button5.Content) && Button1.Content.Equals(Button9.Content))
                {
                    if (Button1.Content.Equals('X'))
                    {
                        playerOWon = false;
                        playerXWon = true;
                    }

                    if (Button1.Content.Equals('O'))
                    {
                        playerXWon = false;
                        playerOWon = true;
                    }
                    Button1.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button5.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button9.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    endGame();
                }


                //deactivateAll();

            } // Diagonale 1 -> 9

            if (!Button3.Content.Equals("") && !Button5.Content.Equals("") && !Button7.Content.Equals(""))
            {
                if (Button3.Content.Equals(Button5.Content) && Button3.Content.Equals(Button7.Content))
                {
                    if (Button3.Content.Equals('X'))
                    {
                        playerOWon = false;
                        playerXWon = true;
                    }

                    if (Button3.Content.Equals('O'))
                    {
                        playerXWon = false;
                        playerOWon = true;
                    }
                    Button3.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button5.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    Button7.Background = new SolidColorBrush(Color.FromRgb(22, 217, 22));
                    endGame();
                }

            } // Diagonale 3 -> 7

            if (usedButtons == 9)
            {
                endGame();
            }

        }

        

        public void newGame()
        {
            activePlayer = 'X';
            playerXWon = false;
            playerOWon = false;
            usedButtons = 0;
            PlayerLabel.Content = "Player: X";

            Button1.IsEnabled = true;
            Button1.Content = "";
            Button1.Background = new SolidColorBrush(Color.FromRgb(140, 140, 140));

            Button2.IsEnabled = true;
            Button2.Content = "";
            Button2.Background = new SolidColorBrush(Color.FromRgb(140, 140, 140));

            Button3.IsEnabled = true;
            Button3.Content = "";
            Button3.Background = new SolidColorBrush(Color.FromRgb(140, 140, 140));

            Button4.IsEnabled = true;
            Button4.Content = "";
            Button4.Background = new SolidColorBrush(Color.FromRgb(140, 140, 140));

            Button5.IsEnabled = true;
            Button5.Content = "";
            Button5.Background = new SolidColorBrush(Color.FromRgb(140, 140, 140));

            Button6.IsEnabled = true;
            Button6.Content = "";
            Button6.Background = new SolidColorBrush(Color.FromRgb(140, 140, 140));

            Button7.IsEnabled = true;
            Button7.Content = "";
            Button7.Background = new SolidColorBrush(Color.FromRgb(140, 140, 140));

            Button8.IsEnabled = true;
            Button8.Content = "";
            Button8.Background = new SolidColorBrush(Color.FromRgb(140, 140, 140));

            Button9.IsEnabled = true;
            Button9.Content = "";
            Button9.Background = new SolidColorBrush(Color.FromRgb(140, 140, 140));

        }

        public void endGame()
        {
            if (playerXWon)
            {
                
                MessageBox.Show("X Won!");
                scoreX++;
                ScoreXLabel.Content = "ScoreX: " + scoreX;
            }

            else if (playerOWon)
            {
                
                MessageBox.Show("O Won!");
                scoreO++;
                ScoreOLabel.Content = "ScoreO: " + scoreO;
            }

            else if (usedButtons == 9)
            {
                
                MessageBox.Show("Tie!");
            }
        }

        private void Button10_Click(object sender, RoutedEventArgs e)
        {
            newGame();
        }

        private void Button11_Click(object sender, RoutedEventArgs e)
        {
            scoreX = 0;
            scoreO = 0;

            ScoreXLabel.Content = "ScoreX: " + scoreX;
            ScoreOLabel.Content = "ScoreO: " + scoreO;
        }


        public void switchPlayer()
        {
            if (activePlayer == 'X')
            {
                activePlayer = 'O';
            }
            else
            {
                activePlayer = 'X';
            }
        }
    }
}