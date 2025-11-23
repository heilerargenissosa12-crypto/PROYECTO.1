using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace proyecto1
{
    public partial class Form1 : Form
    {
        private List<string> icons = new List<string>()
        {
            "!", "!", "N", "N", ",", ",", "k", "k",
            "b", "b", "v", "v", "w", "w", "z", "z"
        };

        private Label firstClicked = null;
        private Label secondClicked = null;
        private int pairsFound = 0;
        private int attempts = 0;
        private int timerSeconds = 0;
        private System.Windows.Forms.Timer gameTimer = new System.Windows.Forms.Timer(); // Especificado
        private Random random = new Random();

        private Label lblTime;
        private Label lblAttempts;
        private Label lblPairs;
        private Button btnRestart;
        private TableLayoutPanel gamePanel;

        public Form1()
        {
            InitializeMyComponents(); // Cambiado el nombre
            SetupGame();
        }

        private void InitializeMyComponents() // Cambiado el nombre
        {
            this.SuspendLayout();

            // Configuración básica del formulario
            this.Text = "Juego de Memoria";
            this.Size = new Size(650, 650);
            this.BackColor = Color.LightBlue;
            this.StartPosition = FormStartPosition.CenterScreen;

            // Panel de información
            Panel infoPanel = new Panel();
            infoPanel.Size = new Size(600, 50);
            infoPanel.Location = new Point(25, 20);
            infoPanel.BackColor = Color.White;

            // Etiquetas de información
            lblTime = new Label();
            lblTime.Text = "Tiempo: 0s";
            lblTime.Size = new Size(100, 30);
            lblTime.Location = new Point(20, 10);
            lblTime.Font = new Font("Arial", 10, FontStyle.Bold);

            lblAttempts = new Label();
            lblAttempts.Text = "Intentos: 0";
            lblAttempts.Size = new Size(100, 30);
            lblAttempts.Location = new Point(150, 10);
            lblAttempts.Font = new Font("Arial", 10, FontStyle.Bold);

            lblPairs = new Label();
            lblPairs.Text = "Pares: 0/8";
            lblPairs.Size = new Size(100, 30);
            lblPairs.Location = new Point(280, 10);
            lblPairs.Font = new Font("Arial", 10, FontStyle.Bold);

            infoPanel.Controls.AddRange(new Control[] { lblTime, lblAttempts, lblPairs });

            // Botón reiniciar
            btnRestart = new Button();
            btnRestart.Text = "Reiniciar";
            btnRestart.Size = new Size(80, 30);
            btnRestart.Location = new Point(450, 10);
            btnRestart.BackColor = Color.Orange;
            btnRestart.ForeColor = Color.White;
            btnRestart.Click += BtnRestart_Click;
            infoPanel.Controls.Add(btnRestart);

            // Panel del juego
            gamePanel = new TableLayoutPanel();
            gamePanel.Size = new Size(500, 400);
            gamePanel.Location = new Point(75, 100);
            gamePanel.BackColor = Color.DarkBlue;

            this.Controls.AddRange(new Control[] { infoPanel, gamePanel });
            this.ResumeLayout(false);
        }

        private void SetupGame()
        {
            // Configurar timer
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            SetupGameBoard();
        }

        private void SetupGameBoard()
        {
            gamePanel.Controls.Clear();
            gamePanel.RowCount = 4;
            gamePanel.ColumnCount = 4;

            // Configurar filas y columnas
            for (int i = 0; i < 4; i++)
            {
                gamePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
                gamePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            }

            // Mezclar iconos
            List<string> shuffledIcons = icons.OrderBy(x => random.Next()).ToList();

            // Crear etiquetas para cada celda
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    Label label = new Label();
                    label.Dock = DockStyle.Fill;
                    label.Font = new Font("Arial", 20, FontStyle.Bold);
                    label.Text = "?";
                    label.ForeColor = Color.Blue;
                    label.BackColor = Color.White;
                    label.TextAlign = ContentAlignment.MiddleCenter;
                    label.Cursor = Cursors.Hand;
                    label.BorderStyle = BorderStyle.FixedSingle;

                    // Guardar el icono real en Tag
                    label.Tag = shuffledIcons[i * 4 + j];

                    label.Click += Label_Click;

                    gamePanel.Controls.Add(label, j, i);
                }
            }

            // Resetear variables del juego
            pairsFound = 0;
            attempts = 0;
            timerSeconds = 0;
            firstClicked = null;
            secondClicked = null;
            UpdateStats();
        }

        private void Label_Click(object sender, EventArgs e)
        {
            if (firstClicked != null && secondClicked != null)
                return;

            Label clickedLabel = sender as Label;

            if (clickedLabel == null || clickedLabel.Text != "?")
                return;

            // Mostrar el icono real
            clickedLabel.Text = clickedLabel.Tag.ToString();
            clickedLabel.BackColor = Color.LightYellow;

            if (firstClicked == null)
            {
                firstClicked = clickedLabel;
                return;
            }

            secondClicked = clickedLabel;
            attempts++;

            // Verificar si son iguales
            if (firstClicked.Tag.ToString() == secondClicked.Tag.ToString())
            {
                // Par encontrado
                firstClicked.BackColor = Color.LightGreen;
                secondClicked.BackColor = Color.LightGreen;
                pairsFound++;

                if (pairsFound == 8)
                {
                    GameWon();
                }

                ResetSelections();
            }
            else
            {
                // No son iguales, voltear después de un tiempo
                System.Windows.Forms.Timer turnTimer = new System.Windows.Forms.Timer(); // Especificado
                turnTimer.Interval = 1000;
                turnTimer.Tick += (s, args) =>
                {
                    firstClicked.Text = "?";
                    secondClicked.Text = "?";
                    firstClicked.BackColor = Color.White;
                    secondClicked.BackColor = Color.White;
                    ResetSelections();
                    turnTimer.Stop();
                };
                turnTimer.Start();
            }

            UpdateStats();
        }

        private void ResetSelections()
        {
            firstClicked = null;
            secondClicked = null;
        }

        private void UpdateStats()
        {
            lblAttempts.Text = $"Intentos: {attempts}";
            lblPairs.Text = $"Pares: {pairsFound}/8";
            lblTime.Text = $"Tiempo: {timerSeconds}s";
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            timerSeconds++;
            UpdateStats();
        }

        private void GameWon()
        {
            gameTimer.Stop();

            MessageBox.Show(
                $"¡Felicidades! Has ganado.\n\n" +
                $"Tiempo: {timerSeconds} segundos\n" +
                $"Intentos: {attempts}",
                "¡Juego Terminado!",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            timerSeconds = 0;
            gameTimer.Start();
            SetupGameBoard();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}