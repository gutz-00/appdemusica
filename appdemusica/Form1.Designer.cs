
namespace appdemusica
{
    partial class Form1 : Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            TopPanel = new Panel();
            pictureBox1 = new PictureBox();
            lblLogo = new Label();
            listBoxMusicas = new ListBox();
            btnSelectSongs = new Button();
            lblFooter = new Label();
            panel1 = new Panel();
            TopPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // TopPanel
            // 
            TopPanel.BackColor = Color.PaleTurquoise;
            TopPanel.Controls.Add(pictureBox1);
            TopPanel.Controls.Add(lblLogo);
            TopPanel.Dock = DockStyle.Top;
            TopPanel.Location = new Point(0, 0);
            TopPanel.Margin = new Padding(4, 3, 4, 3);
            TopPanel.Name = "TopPanel";
            TopPanel.Size = new Size(783, 40);
            TopPanel.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(743, 3);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(36, 33);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Microsoft Sans Serif", 9.749999F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLogo.Location = new Point(24, 12);
            lblLogo.Margin = new Padding(4, 0, 4, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(192, 16);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Aplicativo de Player de Música";
            // 
            // listBoxMusicas
            // 
            listBoxMusicas.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBoxMusicas.FormattingEnabled = true;
            listBoxMusicas.Location = new Point(566, 60);
            listBoxMusicas.Margin = new Padding(4, 3, 4, 3);
            listBoxMusicas.Name = "listBoxMusicas";
            listBoxMusicas.Size = new Size(213, 276);
            listBoxMusicas.TabIndex = 1;
            listBoxMusicas.SelectedIndexChanged += listBoxSongs_SelectedIndexChanged;
            // 
            // btnSelectSongs
            // 
            btnSelectSongs.BackColor = Color.OrangeRed;
            btnSelectSongs.FlatStyle = FlatStyle.Flat;
            btnSelectSongs.ForeColor = Color.White;
            btnSelectSongs.Location = new Point(566, 350);
            btnSelectSongs.Margin = new Padding(4, 3, 4, 3);
            btnSelectSongs.Name = "btnSelectSongs";
            btnSelectSongs.Size = new Size(214, 57);
            btnSelectSongs.TabIndex = 2;
            btnSelectSongs.Text = "Selecionar Músicas";
            btnSelectSongs.UseVisualStyleBackColor = false;
            btnSelectSongs.Click += btnSelectSongs_Click;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.ForeColor = SystemColors.ControlDarkDark;
            lblFooter.Location = new Point(332, 420);
            lblFooter.Margin = new Padding(4, 0, 4, 0);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(7, 15);
            lblFooter.TabIndex = 4;
            lblFooter.Text = "\r\n";
            // 
            // panel1
            // 
            panel1.BackgroundImage = (Image)resources.GetObject("panel1.BackgroundImage");
            panel1.BackgroundImageLayout = ImageLayout.Stretch;
            panel1.ImeMode = ImeMode.NoControl;
            panel1.Location = new Point(12, 60);
            panel1.Name = "panel1";
            panel1.Size = new Size(507, 347);
            panel1.TabIndex = 3;
            panel1.TabStop = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(783, 406);
            Controls.Add(panel1);
            Controls.Add(lblFooter);
            Controls.Add(btnSelectSongs);
            Controls.Add(listBoxMusicas);
            Controls.Add(TopPanel);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Music Player App";
            Load += Form1_Load;
            TopPanel.ResumeLayout(false);
            TopPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnSelectSongs_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            //Code to select multiple files
            ofd.Multiselect = true;
            if (ofd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                files = ofd.SafeFileNames; //Salvar os nomes das faixas no array de arquivos
                paths = ofd.FileNames; //Salvar os caminhos das faixas no array path
                                       //Exibir os títulos das músicas na lista
                for (int i = 0; i < files.Length; i++)
                {
                    listBoxMusicas.Items.Add(files[i]); //Exibir músicas na Listbox
                }
            }
        }

        private void listBoxSongs_SelectedIndexChanged(object sender, EventArgs e)
        {
            //Escreva um código para tocar música
            axWindowsMediaPlayerMusic.URL = paths[listBoxMusicas.SelectedIndex];
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion

        private System.Windows.Forms.Panel TopPanel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.ListBox listBoxMusicas;
        private System.Windows.Forms.Button btnSelectSongs;
        private AxWMPLib.AxWindowsMediaPlayer axWindowsMediaPlayerMusic;
        private System.Windows.Forms.Label lblFooter;
        private Panel panel1;
        private string[] files;
        private string[] paths;
    }
}

