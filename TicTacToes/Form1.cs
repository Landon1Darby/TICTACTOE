using System.ComponentModel;
using System.Net.Security;

namespace TicTacToes
{


    public partial class Form1 : Form
    {
        Label[,] labelBoard;
        int[,] gameboard = new int[3, 3];
        bool isXTurn = true;
        int turnCount = 0;
        string lastWinner = "";

        public Form1()
        {
            InitializeComponent();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            labelBoard = new Label[3, 3]
            {
                { Row1column1, Row1column2, Row1column3 },
                { Row2column1, Row2column2, Row2column3 },
                { Row3column1, Row3column2, Row3column3 }
            };

            ClearGameBoard();


        }
        private string GetXorO(int value)
        {
            if (value == 0)
            {
                return "O";
            }
            else if (value == 1)
            { return "X"; }
            else
            { return ""; }

        }


        private bool DetermineWinner(int[,] gboard)
        {

            // Set a flag for a winner

            bool Winner = false;

            // Check horizontal rows.
            if ((gboard[0, 0] != -1) && (gboard[0, 0] == gboard[0, 1]) && (gboard[0, 0] == gboard[0, 2]))
            {
                WinnerLabel.Text = GetXorO(gboard[0, 0]) + " is the winner!";
                lastWinner = GetXorO(gboard[0, 0]);
            }
            if ((gboard[0, 1] != -1) && (gboard[0, 1] == gboard[1, 1]) && (gboard[1, 1] == gboard[2, 1]))
            {
                WinnerLabel.Text = GetXorO(gboard[0, 1]) + " is the winner!";
                lastWinner = GetXorO(gboard[0, 1]);
            }
            if ((gboard[0, 2] != -1) && (gboard[0, 2] == gboard[1, 2]) && (gboard[1, 2] == gboard[2, 2]))
            {
                WinnerLabel.Text = GetXorO(gboard[0, 2]) + " is the winner!";
                lastWinner = GetXorO(gboard[0, 2]);
            }
            // vertical

            if ((gboard[0, 0] != -1) && (gboard[0, 0] == gboard[1, 0]) && (gboard[0, 0] == gboard[2, 0]))
            {
                WinnerLabel.Text = GetXorO(gboard[0, 0]) + "is the winner";
                lastWinner = GetXorO(gboard[0, 0]);
            }
            if ((gboard[1, 0] != -1) && (gboard[1, 0] == gboard[1, 1]) && (gboard[1, 0] == gboard[1, 2]))
            {
                WinnerLabel.Text = GetXorO(gboard[1, 0]) + "is the winner";
                lastWinner = GetXorO(gboard[1, 0]);
            }

            if ((gboard[2, 0] != -1) && (gboard[2, 0] == gboard[2, 1]) && (gboard[2, 0] == gboard[2, 2]))
            {
                WinnerLabel.Text = GetXorO(gboard[2, 0]) + "is the winner";
                lastWinner = GetXorO(gboard[2, 0]);
            }

            // diagonal

            if ((gboard[2, 0] != -1) && (gboard[0, 2] == gboard[1, 1]) && (gboard[1, 1] == gboard[2, 0]))
            {
                WinnerLabel.Text = GetXorO(gboard[0, 2]) + " is the winner";
                lastWinner = GetXorO(gboard[0, 2]);
            }
            if ((gboard[2, 2] != -1) && (gboard[0, 0] == gboard[1, 1]) && (gboard[1, 1] == gboard[2, 2]))
            {
                WinnerLabel.Text = GetXorO(gboard[0, 0]) + " is the winner";
                lastWinner = GetXorO(gboard[0, 0]);
            }



            // Do we have a winner?
            if (WinnerLabel.Text != "")
                Winner = true;
            return Winner;


        }

        private void ClearGameBoard()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    labelBoard[row, col].Text = "";
                }
            }
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    gameboard[row, col] = -1;
                }
            }

            WinnerLabel.Text = "";

        }
        private void UpdateScreenGameBoard()
        {
            // Update rows and columns

            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    if (gameboard[row, col] == 0)
                    {
                        labelBoard[row, col].Text = "O";
                    }
                    else if (gameboard[row, col] == 1)
                    {
                        labelBoard[row, col].Text = "X";

                    }
                    else { labelBoard[row, col].Text = ""; }
                }
            }


        }

        private void ValidateValues()
        {
            for (int row = 0; row < 3; row++)
            {
                for (int col = 0; col < 3; col++)
                {
                    string value = labelBoard[row, col].Text;

                    if (value != "X" && value != "O" && value != "")
                    {
                        MessageBox.Show("Please enter X or O only.");
                        return;
                    }
                }
            }
        }



        public void Clicky(int row, int col)
        {
            int player = isXTurn ? 1 : 0;

            if (gameboard[row, col] != -1) return;

            gameboard[row, col] = player;
            UpdateScreenGameBoard();
            DetermineWinner(gameboard);
            isXTurn = !isXTurn;
            turnCount++;

            X_Pic.Visible = !X_Pic.Visible;
            O_Pic.Visible = !O_Pic.Visible;
        }
        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void NewgameButton_Click(object sender, EventArgs e)
        {
            ClearGameBoard();
            UpdateScreenGameBoard();
            isXTurn = true;
            turnCount = 0;
            X_Pic.Visible = true;
            O_Pic.Visible = false;
        }

        private void Row1column1_Click(object sender, EventArgs e)
        {
            Clicky(0, 0);
        }

        private void Row2column1_Click(object sender, EventArgs e)
        {
            Clicky(1, 0);
        }

        private void Row3column1_Click(object sender, EventArgs e)
        {
            Clicky(2, 0);
        }

        private void Row1column2_Click(object sender, EventArgs e)
        {
            Clicky(0, 1);
        }

        private void Row2column2_Click(object sender, EventArgs e)
        {
            Clicky(1, 1);
        }

        private void Row3column2_Click(object sender, EventArgs e)
        {
            Clicky(2, 1);
        }

        private void Row1column3_Click(object sender, EventArgs e)
        {
            Clicky(0, 2);
        }

        private void Row2column3_Click(object sender, EventArgs e)
        {
            Clicky(1, 2);
        }

        private void Row3column3_Click(object sender, EventArgs e)
        {
            Clicky(2, 2);
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            //creates path through folders
            string docpath = Directory.GetCurrentDirectory() + @"\winnerfiles";
            //writes to winner.txt through docpath
            using StreamWriter outputFile = new StreamWriter(docpath + @"\WINNER.txt");
            outputFile.WriteLine("winner is " + lastWinner);
            outputFile.WriteLine("turns taken " + turnCount);
            outputFile.Close();
        }
    }

}
