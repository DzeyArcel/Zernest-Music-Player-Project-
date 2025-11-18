
namespace music_player_15
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.siticoneButton4 = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.siticoneButton3 = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.label2 = new System.Windows.Forms.Label();
            this.siticonePictureBox1 = new Siticone.Desktop.UI.WinForms.SiticonePictureBox();
            this.Songs = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.songduration = new System.Windows.Forms.Label();
            this.shuffle = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.previous = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.Next = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.songtime = new Siticone.Desktop.UI.WinForms.SiticoneProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.volumebar = new Siticone.Desktop.UI.WinForms.SiticoneTrackBar();
            this.Stop = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.pause = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.play = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.siticoneShapesTool1 = new Siticone.Desktop.UI.WinForms.SiticoneShapesTool(this.components);
            this.timerPlayback = new System.Windows.Forms.Timer(this.components);
            this.siticonePanel1 = new Siticone.Desktop.UI.WinForms.SiticonePanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.musicplayer = new AxWMPLib.AxWindowsMediaPlayer();
            this.siticoneImageButton2 = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.label3 = new System.Windows.Forms.Label();
            this.titleplaying = new System.Windows.Forms.Label();
            this.siticoneImageButton1 = new Siticone.Desktop.UI.WinForms.SiticoneImageButton();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panelPlaylist = new System.Windows.Forms.Panel();
            this.siticonePictureBox3 = new Siticone.Desktop.UI.WinForms.SiticonePictureBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridViewSongs = new System.Windows.Forms.DataGridView();
            this.Title = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Artist = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Duration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.siticoneShadowPanel1 = new Siticone.Desktop.UI.WinForms.SiticoneShadowPanel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label8 = new System.Windows.Forms.Label();
            this.siticonePictureBox2 = new Siticone.Desktop.UI.WinForms.SiticonePictureBox();
            this.siticoneCustomGradientPanel1 = new Siticone.Desktop.UI.WinForms.SiticoneCustomGradientPanel();
            this.titleplaying2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.Artists = new System.Windows.Forms.Label();
            this.arstist1 = new System.Windows.Forms.Label();
            this.siticoneBorderlessForm1 = new Siticone.Desktop.UI.WinForms.SiticoneBorderlessForm(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.siticonePictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            this.siticonePanel1.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.musicplayer)).BeginInit();
            this.panel3.SuspendLayout();
            this.panelPlaylist.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.siticonePictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSongs)).BeginInit();
            this.siticoneShadowPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.siticonePictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.Controls.Add(this.siticoneButton4);
            this.panel1.Controls.Add(this.siticoneButton3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.siticonePictureBox1);
            this.panel1.Controls.Add(this.Songs);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(137, 492);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // siticoneButton4
            // 
            this.siticoneButton4.Animated = true;
            this.siticoneButton4.BackColor = System.Drawing.Color.Transparent;
            this.siticoneButton4.BorderRadius = 5;
            this.siticoneButton4.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.siticoneButton4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.siticoneButton4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.siticoneButton4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.siticoneButton4.FillColor = System.Drawing.Color.Transparent;
            this.siticoneButton4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siticoneButton4.ForeColor = System.Drawing.Color.White;
            this.siticoneButton4.HoverState.BorderColor = System.Drawing.Color.Transparent;
            this.siticoneButton4.HoverState.FillColor = System.Drawing.Color.Indigo;
            this.siticoneButton4.HoverState.ForeColor = System.Drawing.Color.White;
            this.siticoneButton4.Location = new System.Drawing.Point(26, 194);
            this.siticoneButton4.Name = "siticoneButton4";
            this.siticoneButton4.Size = new System.Drawing.Size(81, 27);
            this.siticoneButton4.TabIndex = 8;
            this.siticoneButton4.Text = "Home";
            this.siticoneButton4.Click += new System.EventHandler(this.siticoneButton4_Click);
            // 
            // siticoneButton3
            // 
            this.siticoneButton3.Animated = true;
            this.siticoneButton3.BackColor = System.Drawing.Color.Transparent;
            this.siticoneButton3.BorderRadius = 5;
            this.siticoneButton3.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.siticoneButton3.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.siticoneButton3.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.siticoneButton3.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.siticoneButton3.FillColor = System.Drawing.Color.Transparent;
            this.siticoneButton3.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.siticoneButton3.ForeColor = System.Drawing.Color.White;
            this.siticoneButton3.HoverState.FillColor = System.Drawing.Color.Indigo;
            this.siticoneButton3.HoverState.ForeColor = System.Drawing.Color.White;
            this.siticoneButton3.Location = new System.Drawing.Point(12, 229);
            this.siticoneButton3.Name = "siticoneButton3";
            this.siticoneButton3.Size = new System.Drawing.Size(110, 25);
            this.siticoneButton3.TabIndex = 7;
            this.siticoneButton3.Text = "Song List";
            this.siticoneButton3.Click += new System.EventHandler(this.siticoneButton3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Consolas", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(10, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 18);
            this.label2.TabIndex = 6;
            this.label2.Text = "Zernest Player";
            // 
            // siticonePictureBox1
            // 
            this.siticonePictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.siticonePictureBox1.BackgroundImage = global::music_player_15.Properties.Resources.musical_note;
            this.siticonePictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.siticonePictureBox1.BorderRadius = 5;
            this.siticonePictureBox1.FillColor = System.Drawing.Color.Transparent;
            this.siticonePictureBox1.Image = global::music_player_15.Properties.Resources.ssss;
            this.siticonePictureBox1.ImageRotate = 0F;
            this.siticonePictureBox1.InitialImage = global::music_player_15.Properties.Resources.musical_note;
            this.siticonePictureBox1.Location = new System.Drawing.Point(32, 27);
            this.siticonePictureBox1.Name = "siticonePictureBox1";
            this.siticonePictureBox1.Size = new System.Drawing.Size(70, 56);
            this.siticonePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.siticonePictureBox1.TabIndex = 3;
            this.siticonePictureBox1.TabStop = false;
            this.siticonePictureBox1.UseTransparentBackground = true;
            this.siticonePictureBox1.Click += new System.EventHandler(this.siticonePictureBox1_Click);
            // 
            // Songs
            // 
            this.Songs.Animated = true;
            this.Songs.BorderRadius = 5;
            this.Songs.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.Songs.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.Songs.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.Songs.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.Songs.FillColor = System.Drawing.Color.Transparent;
            this.Songs.Font = new System.Drawing.Font("Segoe UI Emoji", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Songs.ForeColor = System.Drawing.Color.White;
            this.Songs.HoverState.FillColor = System.Drawing.Color.Indigo;
            this.Songs.HoverState.ForeColor = System.Drawing.Color.White;
            this.Songs.Location = new System.Drawing.Point(9, 385);
            this.Songs.Name = "Songs";
            this.Songs.Size = new System.Drawing.Size(113, 32);
            this.Songs.TabIndex = 0;
            this.Songs.Text = "Import Songs";
            this.Songs.Click += new System.EventHandler(this.Songs_Click_1);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.songduration);
            this.panel2.Controls.Add(this.shuffle);
            this.panel2.Controls.Add(this.previous);
            this.panel2.Controls.Add(this.Next);
            this.panel2.Controls.Add(this.songtime);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.volumebar);
            this.panel2.Controls.Add(this.Stop);
            this.panel2.Controls.Add(this.pause);
            this.panel2.Controls.Add(this.play);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(137, 450);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(777, 42);
            this.panel2.TabIndex = 2;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // songduration
            // 
            this.songduration.AutoSize = true;
            this.songduration.Location = new System.Drawing.Point(372, 14);
            this.songduration.Name = "songduration";
            this.songduration.Size = new System.Drawing.Size(34, 13);
            this.songduration.TabIndex = 9;
            this.songduration.Text = "00:00";
            this.songduration.Click += new System.EventHandler(this.songduration_Click);
            // 
            // shuffle
            // 
            this.shuffle.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.shuffle.HoverState.ImageSize = new System.Drawing.Size(25, 25);
            this.shuffle.Image = global::music_player_15.Properties.Resources.arrow;
            this.shuffle.ImageOffset = new System.Drawing.Point(0, 0);
            this.shuffle.ImageRotate = 0F;
            this.shuffle.ImageSize = new System.Drawing.Size(23, 23);
            this.shuffle.Location = new System.Drawing.Point(529, 10);
            this.shuffle.Name = "shuffle";
            this.shuffle.PressedState.ImageSize = new System.Drawing.Size(24, 24);
            this.shuffle.Size = new System.Drawing.Size(29, 24);
            this.shuffle.TabIndex = 6;
            this.shuffle.Click += new System.EventHandler(this.shuffle_Click);
            // 
            // previous
            // 
            this.previous.AnimatedGIF = true;
            this.previous.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.previous.HoverState.ImageSize = new System.Drawing.Size(22, 22);
            this.previous.Image = global::music_player_15.Properties.Resources.NEXT1;
            this.previous.ImageOffset = new System.Drawing.Point(0, 0);
            this.previous.ImageRotate = 0F;
            this.previous.ImageSize = new System.Drawing.Size(20, 20);
            this.previous.Location = new System.Drawing.Point(446, 5);
            this.previous.Name = "previous";
            this.previous.PressedState.ImageSize = new System.Drawing.Size(21, 21);
            this.previous.Size = new System.Drawing.Size(22, 31);
            this.previous.TabIndex = 8;
            this.previous.Click += new System.EventHandler(this.previous_Click);
            // 
            // Next
            // 
            this.Next.BackColor = System.Drawing.Color.Transparent;
            this.Next.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.Next.HoverState.ImageSize = new System.Drawing.Size(22, 22);
            this.Next.Image = global::music_player_15.Properties.Resources.next__1_;
            this.Next.ImageOffset = new System.Drawing.Point(0, 0);
            this.Next.ImageRotate = 0F;
            this.Next.ImageSize = new System.Drawing.Size(20, 20);
            this.Next.Location = new System.Drawing.Point(462, 10);
            this.Next.Name = "Next";
            this.Next.PressedState.ImageSize = new System.Drawing.Size(21, 21);
            this.Next.Size = new System.Drawing.Size(30, 22);
            this.Next.TabIndex = 7;
            this.Next.UseTransparentBackground = true;
            this.Next.Click += new System.EventHandler(this.Next_Click);
            // 
            // songtime
            // 
            this.songtime.BackColor = System.Drawing.Color.Transparent;
            this.songtime.BorderColor = System.Drawing.Color.DimGray;
            this.songtime.BorderRadius = 5;
            this.songtime.BorderThickness = 1;
            this.songtime.FillColor = System.Drawing.Color.Indigo;
            this.songtime.Location = new System.Drawing.Point(87, 16);
            this.songtime.Name = "songtime";
            this.songtime.ProgressColor = System.Drawing.Color.GhostWhite;
            this.songtime.ProgressColor2 = System.Drawing.Color.White;
            this.songtime.Size = new System.Drawing.Size(282, 10);
            this.songtime.TabIndex = 5;
            this.songtime.Text = "siticoneProgressBar1";
            this.songtime.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault;
            this.songtime.ValueChanged += new System.EventHandler(this.siticoneProgressBar1);
            this.songtime.MouseDown += new System.Windows.Forms.MouseEventHandler(this.songtime_MouseUp);
            this.songtime.MouseMove += new System.Windows.Forms.MouseEventHandler(this.songtime_MouseMove);
            this.songtime.MouseUp += new System.Windows.Forms.MouseEventHandler(this.songtime_MouseUp);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(591, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 16);
            this.label1.TabIndex = 4;
            this.label1.Text = "Volume";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // volumebar
            // 
            this.volumebar.FillColor = System.Drawing.SystemColors.AppWorkspace;
            this.volumebar.Location = new System.Drawing.Point(651, 10);
            this.volumebar.Name = "volumebar";
            this.volumebar.Size = new System.Drawing.Size(108, 23);
            this.volumebar.TabIndex = 3;
            this.volumebar.ThumbColor = System.Drawing.Color.Indigo;
            this.volumebar.Value = 30;
            this.volumebar.Scroll += new System.Windows.Forms.ScrollEventHandler(this.volumebar_Scroll);
            // 
            // Stop
            // 
            this.Stop.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.Stop.HoverState.ImageSize = new System.Drawing.Size(30, 30);
            this.Stop.Image = global::music_player_15.Properties.Resources.stop_button;
            this.Stop.ImageOffset = new System.Drawing.Point(0, 0);
            this.Stop.ImageRotate = 0F;
            this.Stop.ImageSize = new System.Drawing.Size(28, 28);
            this.Stop.Location = new System.Drawing.Point(493, 3);
            this.Stop.Name = "Stop";
            this.Stop.PressedState.ImageSize = new System.Drawing.Size(29, 29);
            this.Stop.Size = new System.Drawing.Size(33, 35);
            this.Stop.TabIndex = 2;
            this.Stop.Click += new System.EventHandler(this.siticoneImageButton3_Click);
            // 
            // pause
            // 
            this.pause.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.pause.HoverState.ImageSize = new System.Drawing.Size(28, 28);
            this.pause.Image = global::music_player_15.Properties.Resources.play__1_;
            this.pause.ImageOffset = new System.Drawing.Point(0, 0);
            this.pause.ImageRotate = 0F;
            this.pause.ImageSize = new System.Drawing.Size(25, 25);
            this.pause.Location = new System.Drawing.Point(43, 6);
            this.pause.Name = "pause";
            this.pause.PressedState.ImageSize = new System.Drawing.Size(28, 28);
            this.pause.Size = new System.Drawing.Size(37, 30);
            this.pause.TabIndex = 1;
            this.pause.Click += new System.EventHandler(this.siticoneImageButton2_Click);
            // 
            // play
            // 
            this.play.BackColor = System.Drawing.Color.Transparent;
            this.play.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.play.HoverState.ImageSize = new System.Drawing.Size(26, 26);
            this.play.Image = global::music_player_15.Properties.Resources.play_button;
            this.play.ImageOffset = new System.Drawing.Point(0, 0);
            this.play.ImageRotate = 0F;
            this.play.ImageSize = new System.Drawing.Size(25, 25);
            this.play.Location = new System.Drawing.Point(7, 6);
            this.play.Name = "play";
            this.play.PressedState.ImageSize = new System.Drawing.Size(24, 24);
            this.play.Size = new System.Drawing.Size(33, 30);
            this.play.TabIndex = 0;
            this.play.UseTransparentBackground = true;
            this.play.Click += new System.EventHandler(this.play_Click);
            // 
            // siticoneShapesTool1
            // 
            this.siticoneShapesTool1.Location = new System.Drawing.Point(0, 0);
            this.siticoneShapesTool1.PolygonSkip = 1;
            this.siticoneShapesTool1.Rotate = 0F;
            this.siticoneShapesTool1.Size = new System.Drawing.Size(200, 200);
            this.siticoneShapesTool1.TargetControl = null;
            // 
            // timerPlayback
            // 
            this.timerPlayback.Interval = 850;
            this.timerPlayback.Tick += new System.EventHandler(this.timerPlayback_Tick);
            // 
            // siticonePanel1
            // 
            this.siticonePanel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.siticonePanel1.Controls.Add(this.panel4);
            this.siticonePanel1.Controls.Add(this.siticoneImageButton2);
            this.siticonePanel1.Controls.Add(this.label3);
            this.siticonePanel1.Controls.Add(this.titleplaying);
            this.siticonePanel1.Controls.Add(this.siticoneImageButton1);
            this.siticonePanel1.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.siticonePanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.siticonePanel1.Location = new System.Drawing.Point(137, 0);
            this.siticonePanel1.Name = "siticonePanel1";
            this.siticonePanel1.Size = new System.Drawing.Size(777, 48);
            this.siticonePanel1.TabIndex = 5;
            this.siticonePanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.siticonePanel1_Paint);
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.musicplayer);
            this.panel4.Location = new System.Drawing.Point(505, 8);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(187, 33);
            this.panel4.TabIndex = 13;
            // 
            // musicplayer
            // 
            this.musicplayer.Enabled = true;
            this.musicplayer.Location = new System.Drawing.Point(13, 4);
            this.musicplayer.Name = "musicplayer";
            this.musicplayer.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("musicplayer.OcxState")));
            this.musicplayer.Size = new System.Drawing.Size(161, 23);
            this.musicplayer.TabIndex = 0;
            this.musicplayer.Visible = false;
            this.musicplayer.PlayStateChange += new AxWMPLib._WMPOCXEvents_PlayStateChangeEventHandler(this.musicplayer_PlayStateChange);
            this.musicplayer.Enter += new System.EventHandler(this.musicplayer_Enter);
            // 
            // siticoneImageButton2
            // 
            this.siticoneImageButton2.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.siticoneImageButton2.HoverState.ImageSize = new System.Drawing.Size(21, 21);
            this.siticoneImageButton2.Image = global::music_player_15.Properties.Resources.minimize;
            this.siticoneImageButton2.ImageOffset = new System.Drawing.Point(0, 0);
            this.siticoneImageButton2.ImageRotate = 0F;
            this.siticoneImageButton2.ImageSize = new System.Drawing.Size(20, 20);
            this.siticoneImageButton2.Location = new System.Drawing.Point(698, 7);
            this.siticoneImageButton2.Name = "siticoneImageButton2";
            this.siticoneImageButton2.PressedState.ImageSize = new System.Drawing.Size(19, 19);
            this.siticoneImageButton2.Size = new System.Drawing.Size(34, 32);
            this.siticoneImageButton2.TabIndex = 3;
            this.siticoneImageButton2.Click += new System.EventHandler(this.siticoneImageButton2_Click_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Nirmala UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(17, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(149, 30);
            this.label3.TabIndex = 2;
            this.label3.Text = "Song Playing:";
            // 
            // titleplaying
            // 
            this.titleplaying.AutoSize = true;
            this.titleplaying.BackColor = System.Drawing.Color.Transparent;
            this.titleplaying.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.titleplaying.Location = new System.Drawing.Point(170, 18);
            this.titleplaying.Name = "titleplaying";
            this.titleplaying.Size = new System.Drawing.Size(0, 13);
            this.titleplaying.TabIndex = 1;
            this.titleplaying.Click += new System.EventHandler(this.titleplaying_Click);
            // 
            // siticoneImageButton1
            // 
            this.siticoneImageButton1.BackColor = System.Drawing.Color.Transparent;
            this.siticoneImageButton1.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.siticoneImageButton1.HoverState.ImageSize = new System.Drawing.Size(22, 22);
            this.siticoneImageButton1.Image = global::music_player_15.Properties.Resources.x_button;
            this.siticoneImageButton1.ImageOffset = new System.Drawing.Point(0, 0);
            this.siticoneImageButton1.ImageRotate = 0F;
            this.siticoneImageButton1.ImageSize = new System.Drawing.Size(20, 20);
            this.siticoneImageButton1.Location = new System.Drawing.Point(732, 7);
            this.siticoneImageButton1.Name = "siticoneImageButton1";
            this.siticoneImageButton1.PressedState.ImageSize = new System.Drawing.Size(21, 21);
            this.siticoneImageButton1.Size = new System.Drawing.Size(33, 33);
            this.siticoneImageButton1.TabIndex = 0;
            this.siticoneImageButton1.Click += new System.EventHandler(this.siticoneImageButton1_Click_1);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.panelPlaylist);
            this.panel3.Controls.Add(this.siticoneShadowPanel1);
            this.panel3.Controls.Add(this.label8);
            this.panel3.Controls.Add(this.siticonePictureBox2);
            this.panel3.Controls.Add(this.siticoneCustomGradientPanel1);
            this.panel3.Controls.Add(this.titleplaying2);
            this.panel3.Controls.Add(this.label4);
            this.panel3.Controls.Add(this.pictureBox2);
            this.panel3.Controls.Add(this.pictureBox3);
            this.panel3.Controls.Add(this.Artists);
            this.panel3.Controls.Add(this.arstist1);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(137, 48);
            this.panel3.Margin = new System.Windows.Forms.Padding(0);
            this.panel3.Name = "panel3";
            this.panel3.Padding = new System.Windows.Forms.Padding(0, 0, 100, 0);
            this.panel3.Size = new System.Drawing.Size(777, 402);
            this.panel3.TabIndex = 6;
            this.panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.panel3_Paint_1);
            // 
            // panelPlaylist
            // 
            this.panelPlaylist.BackColor = System.Drawing.Color.White;
            this.panelPlaylist.Controls.Add(this.siticonePictureBox3);
            this.panelPlaylist.Controls.Add(this.label5);
            this.panelPlaylist.Controls.Add(this.dataGridViewSongs);
            this.panelPlaylist.Location = new System.Drawing.Point(0, -1);
            this.panelPlaylist.Name = "panelPlaylist";
            this.panelPlaylist.Size = new System.Drawing.Size(777, 404);
            this.panelPlaylist.TabIndex = 4;
            this.panelPlaylist.Paint += new System.Windows.Forms.PaintEventHandler(this.panelPlaylist_Paint);
            // 
            // siticonePictureBox3
            // 
            this.siticonePictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.siticonePictureBox3.BackgroundImage = global::music_player_15.Properties.Resources.musical_note;
            this.siticonePictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.siticonePictureBox3.BorderRadius = 5;
            this.siticonePictureBox3.FillColor = System.Drawing.Color.Transparent;
            this.siticonePictureBox3.Image = global::music_player_15.Properties.Resources.add_list;
            this.siticonePictureBox3.ImageRotate = 0F;
            this.siticonePictureBox3.InitialImage = global::music_player_15.Properties.Resources.musical_note;
            this.siticonePictureBox3.Location = new System.Drawing.Point(224, 14);
            this.siticonePictureBox3.Name = "siticonePictureBox3";
            this.siticonePictureBox3.Size = new System.Drawing.Size(63, 51);
            this.siticonePictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.siticonePictureBox3.TabIndex = 9;
            this.siticonePictureBox3.TabStop = false;
            this.siticonePictureBox3.UseTransparentBackground = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label5.Location = new System.Drawing.Point(293, 19);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(223, 39);
            this.label5.TabIndex = 5;
            this.label5.Text = "Your\'e Songs";
            this.label5.Click += new System.EventHandler(this.label5_Click_1);
            // 
            // dataGridViewSongs
            // 
            this.dataGridViewSongs.AllowUserToDeleteRows = false;
            this.dataGridViewSongs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSongs.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Title,
            this.Artist,
            this.Duration});
            this.dataGridViewSongs.Location = new System.Drawing.Point(65, 86);
            this.dataGridViewSongs.Name = "dataGridViewSongs";
            this.dataGridViewSongs.ReadOnly = true;
            this.dataGridViewSongs.Size = new System.Drawing.Size(632, 284);
            this.dataGridViewSongs.TabIndex = 4;
            this.dataGridViewSongs.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewSongs_CellContentClick);
            // 
            // Title
            // 
            this.Title.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Title.HeaderText = "Song Title";
            this.Title.Name = "Title";
            this.Title.ReadOnly = true;
            // 
            // Artist
            // 
            this.Artist.HeaderText = "Artist";
            this.Artist.Name = "Artist";
            this.Artist.ReadOnly = true;
            this.Artist.Width = 120;
            // 
            // Duration
            // 
            this.Duration.HeaderText = "Duration";
            this.Duration.Name = "Duration";
            this.Duration.ReadOnly = true;
            this.Duration.Width = 120;
            // 
            // siticoneShadowPanel1
            // 
            this.siticoneShadowPanel1.BackColor = System.Drawing.Color.Transparent;
            this.siticoneShadowPanel1.Controls.Add(this.pictureBox1);
            this.siticoneShadowPanel1.FillColor = System.Drawing.Color.White;
            this.siticoneShadowPanel1.Location = new System.Drawing.Point(60, 49);
            this.siticoneShadowPanel1.Name = "siticoneShadowPanel1";
            this.siticoneShadowPanel1.ShadowColor = System.Drawing.Color.Black;
            this.siticoneShadowPanel1.ShadowDepth = 150;
            this.siticoneShadowPanel1.ShadowShift = 10;
            this.siticoneShadowPanel1.ShadowStyle = Siticone.Desktop.UI.WinForms.SiticoneShadowPanel.ShadowMode.Dropped;
            this.siticoneShadowPanel1.Size = new System.Drawing.Size(336, 289);
            this.siticoneShadowPanel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.ErrorImage = global::music_player_15.Properties.Resources.Nt6b;
            this.pictureBox1.Image = global::music_player_15.Properties.Resources.Nt6b;
            this.pictureBox1.InitialImage = global::music_player_15.Properties.Resources.Nt6v;
            this.pictureBox1.Location = new System.Drawing.Point(-57, -30);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(444, 330);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click_1);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Franklin Gothic Medium", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Indigo;
            this.label8.Location = new System.Drawing.Point(465, 257);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 15);
            this.label8.TabIndex = 8;
            this.label8.Text = "ZERNEST";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // siticonePictureBox2
            // 
            this.siticonePictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.siticonePictureBox2.BackgroundImage = global::music_player_15.Properties.Resources.musical_note;
            this.siticonePictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.siticonePictureBox2.FillColor = System.Drawing.Color.Transparent;
            this.siticonePictureBox2.Image = global::music_player_15.Properties.Resources.ssss;
            this.siticonePictureBox2.ImageRotate = 0F;
            this.siticonePictureBox2.InitialImage = global::music_player_15.Properties.Resources.musical_note;
            this.siticonePictureBox2.Location = new System.Drawing.Point(432, 252);
            this.siticonePictureBox2.Name = "siticonePictureBox2";
            this.siticonePictureBox2.Size = new System.Drawing.Size(34, 27);
            this.siticonePictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.siticonePictureBox2.TabIndex = 11;
            this.siticonePictureBox2.TabStop = false;
            this.siticonePictureBox2.UseTransparentBackground = true;
            // 
            // siticoneCustomGradientPanel1
            // 
            this.siticoneCustomGradientPanel1.Location = new System.Drawing.Point(721, 1);
            this.siticoneCustomGradientPanel1.Name = "siticoneCustomGradientPanel1";
            this.siticoneCustomGradientPanel1.Size = new System.Drawing.Size(119, 401);
            this.siticoneCustomGradientPanel1.TabIndex = 12;
            // 
            // titleplaying2
            // 
            this.titleplaying2.AutoSize = true;
            this.titleplaying2.BackColor = System.Drawing.Color.Transparent;
            this.titleplaying2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleplaying2.ForeColor = System.Drawing.Color.Black;
            this.titleplaying2.Location = new System.Drawing.Point(573, 109);
            this.titleplaying2.Name = "titleplaying2";
            this.titleplaying2.Size = new System.Drawing.Size(0, 16);
            this.titleplaying2.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Indigo;
            this.label4.Location = new System.Drawing.Point(470, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Song Title:";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::music_player_15.Properties.Resources.musical_note__1_;
            this.pictureBox2.Location = new System.Drawing.Point(432, 94);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(32, 34);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 9;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::music_player_15.Properties.Resources.artist;
            this.pictureBox3.Location = new System.Drawing.Point(432, 170);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(32, 34);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 10;
            this.pictureBox3.TabStop = false;
            // 
            // Artists
            // 
            this.Artists.AutoSize = true;
            this.Artists.BackColor = System.Drawing.Color.Transparent;
            this.Artists.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Artists.ForeColor = System.Drawing.Color.Indigo;
            this.Artists.Location = new System.Drawing.Point(473, 179);
            this.Artists.Name = "Artists";
            this.Artists.Size = new System.Drawing.Size(62, 25);
            this.Artists.TabIndex = 6;
            this.Artists.Text = "Artist:";
            this.Artists.Click += new System.EventHandler(this.label6_Click);
            // 
            // arstist1
            // 
            this.arstist1.AutoSize = true;
            this.arstist1.BackColor = System.Drawing.Color.Transparent;
            this.arstist1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.arstist1.ForeColor = System.Drawing.Color.Black;
            this.arstist1.Location = new System.Drawing.Point(535, 185);
            this.arstist1.Name = "arstist1";
            this.arstist1.Size = new System.Drawing.Size(0, 16);
            this.arstist1.TabIndex = 5;
            this.arstist1.Click += new System.EventHandler(this.arstist1_Click);
            // 
            // siticoneBorderlessForm1
            // 
            this.siticoneBorderlessForm1.ContainerControl = this;
            this.siticoneBorderlessForm1.DockIndicatorTransparencyValue = 0.6D;
            this.siticoneBorderlessForm1.TransparentWhileDrag = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImage = global::music_player_15.Properties.Resources.Margo;
            this.ClientSize = new System.Drawing.Size(914, 492);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.siticonePanel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Zernest Player";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.siticonePictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.siticonePanel1.ResumeLayout(false);
            this.siticonePanel1.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.musicplayer)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panelPlaylist.ResumeLayout(false);
            this.panelPlaylist.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.siticonePictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSongs)).EndInit();
            this.siticoneShadowPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.siticonePictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private Siticone.Desktop.UI.WinForms.SiticoneButton Songs;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton Stop;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton pause;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton play;
        private Siticone.Desktop.UI.WinForms.SiticoneShapesTool siticoneShapesTool1;
        private Siticone.Desktop.UI.WinForms.SiticoneProgressBar songtime;
        private System.Windows.Forms.Label label1;
        private Siticone.Desktop.UI.WinForms.SiticoneTrackBar volumebar;
        private System.Windows.Forms.Timer timerPlayback;
        public AxWMPLib.AxWindowsMediaPlayer musicplayer;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton Next;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton shuffle;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton previous;
        private Siticone.Desktop.UI.WinForms.SiticonePanel siticonePanel1;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton siticoneImageButton1;
        private System.Windows.Forms.Label label2;
        private Siticone.Desktop.UI.WinForms.SiticonePictureBox siticonePictureBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label titleplaying;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Siticone.Desktop.UI.WinForms.SiticoneShadowPanel siticoneShadowPanel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label titleplaying2;
        private Siticone.Desktop.UI.WinForms.SiticoneButton siticoneButton3;
        private System.Windows.Forms.Panel panelPlaylist;
        private Siticone.Desktop.UI.WinForms.SiticoneButton siticoneButton4;
        private System.Windows.Forms.DataGridView dataGridViewSongs;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label Artists;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private Siticone.Desktop.UI.WinForms.SiticonePictureBox siticonePictureBox2;
        private System.Windows.Forms.Label label5;
        private Siticone.Desktop.UI.WinForms.SiticonePictureBox siticonePictureBox3;
        private Siticone.Desktop.UI.WinForms.SiticoneImageButton siticoneImageButton2;
        private System.Windows.Forms.Label songduration;
        private System.Windows.Forms.Label arstist1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Title;
        private System.Windows.Forms.DataGridViewTextBoxColumn Artist;
        private System.Windows.Forms.DataGridViewTextBoxColumn Duration;
        private Siticone.Desktop.UI.WinForms.SiticoneCustomGradientPanel siticoneCustomGradientPanel1;
        private System.Windows.Forms.Panel panel4;
        public Siticone.Desktop.UI.WinForms.SiticoneBorderlessForm siticoneBorderlessForm1;
    }
}

