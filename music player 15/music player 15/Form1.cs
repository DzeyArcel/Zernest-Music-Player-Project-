using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagLib;
using System.Windows.Forms;



namespace music_player_15
{
    public partial class Form1 : Form
    {

        private List<string> musicfiles;
        private string currentSong;
        private bool isPaused;
        private bool isChangingPosition;
  



        public Form1()
        {
            InitializeComponent();
            musicfiles = new List<string>();
            isPaused = false;
          
            isChangingPosition = false;
            panelPlaylist.Visible = false;
            panel3.Visible = true;
            InitializeDataGridView();
        }
        private void PlaySelectedSong()
        {
            if (dataGridViewSongs.SelectedRows.Count > 0)
            {
                int selectedIndex = dataGridViewSongs.SelectedRows[0].Index;
                currentSong = musicfiles[selectedIndex];

                // Play the selected song
                musicplayer.URL = currentSong;
                musicplayer.Ctlcontrols.play();
                isPaused = false;

                // Extract metadata using TagLib
                var fileTag = TagLib.File.Create(currentSong);
                string artist = fileTag.Tag.FirstPerformer ?? "Unknown Artist";
                string duration = FormatTime(fileTag.Properties.Duration.TotalSeconds);

                // Set title and artist on UI
                titleplaying.Text = Path.GetFileNameWithoutExtension(currentSong);
                titleplaying2.Text = Path.GetFileNameWithoutExtension(currentSong);
                arstist1.Text =artist;
                songduration.Text = duration;

             
               
            }

        }
        private void play_Click(object sender, EventArgs e)
        {
            if (dataGridViewSongs.SelectedRows.Count > 0)
            {
                int selectedIndex = dataGridViewSongs.SelectedRows[0].Index;

                if (isPaused)
                {
                    musicplayer.Ctlcontrols.play();
                    isPaused = false;
                    pictureBox1.Image = Properties.Resources.Nt6v;
                }
                else
                {
                    currentSong = musicfiles[selectedIndex];
                    musicplayer.URL = currentSong;
                    musicplayer.Ctlcontrols.play();
                    pictureBox1.Image = Properties.Resources.Nt6v;
                }

                // Update title
                titleplaying.Text = Path.GetFileNameWithoutExtension(currentSong);
                titleplaying2.Text = Path.GetFileNameWithoutExtension(currentSong);

                // Extract and display artist and duration using TagLib
                var fileTag = TagLib.File.Create(currentSong);
                string artist = fileTag.Tag.FirstPerformer ?? "Unknown Artist";
                string duration = FormatTime(fileTag.Properties.Duration.TotalSeconds);

                // Set the artist and duration in the labels
                arstist1.Text = artist;     // Ensure artistLabel is the correct label name
                songduration.Text = duration; // Ensure songduration is the correct label name

                timerPlayback.Enabled = true;
            }
        }

        private void siticoneImageButton3_Click(object sender, EventArgs e)
        {
            musicplayer.Ctlcontrols.stop();

            // Reset the playback state
            isPaused = false;
            timerPlayback.Enabled = false;

            // Update the play/pause button image to reflect the stopped state
            pictureBox1.Image = Properties.Resources.Nt6b; // Update this to your stopped image

            // Ensure that the current song is not automatically playing again
            currentSong = null;

            // Update the UI to clear the song title, artist, and duration
            titleplaying.Text = "";
            titleplaying2.Text = "";
            arstist1.Text = "";
            songduration.Text = "00:00";
        }

        private void siticoneImageButton2_Click(object sender, EventArgs e)
        {
            if (isPaused == false)
            {
                musicplayer.Ctlcontrols.pause();
                isPaused = true;
                pictureBox1.Image = Properties.Resources.Nt6b;

            }
            else {

                musicplayer.Ctlcontrols.pause();
                isPaused = false;
                pictureBox1.Image = Properties.Resources.Nt6b;


            }
        }


        private void siticoneProgressBar1_ValueChanged(object sender, EventArgs e)
        {
            
        }

        private void Songs_Click(object sender, EventArgs e)
        {
            

        }

        private void timerPlayback_Tick(object sender, EventArgs e)
        {

            if (!isChangingPosition && musicplayer.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                // Sync the progress bar with the current playback position
                songtime.Value = (int)(musicplayer.Ctlcontrols.currentPosition / musicplayer.currentMedia.duration * 100);

                // Display the current playback time along with the total duration
                string currentPosition = FormatTime(musicplayer.Ctlcontrols.currentPosition);
                string totalDuration = FormatTime(musicplayer.currentMedia.duration);
                songduration.Text = $"{currentPosition} / {totalDuration}";
            }
        }

        private string FormatTime(double seconds)
        {
           TimeSpan time = TimeSpan.FromSeconds(seconds);
    return time.ToString(@"mm\:ss");
        }


        private void musicplayer_Enter(object sender, EventArgs e)
        {

        }

        private void musicplayer_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            if (e.newState == (int)WMPLib.WMPPlayState.wmppsStopped ||
       e.newState == (int)WMPLib.WMPPlayState.wmppsMediaEnded) // When the song ends
            {
                // Check if the stop button was clicked and if it's in stopped state
                if (!string.IsNullOrEmpty(currentSong)) // Only proceed if a song was actually playing
                {
                    int nextIndex = dataGridViewSongs.CurrentRow?.Index + 1 ?? 0; // Move to the next row if available

                    if (nextIndex < musicfiles.Count) // Check if there's a next song
                    {
                        dataGridViewSongs.ClearSelection(); // Clear any existing selection
                        dataGridViewSongs.Rows[nextIndex].Selected = true; // Select the next row
                        dataGridViewSongs.CurrentCell = dataGridViewSongs.Rows[nextIndex].Cells[0]; // Set focus to the next row's cell

                        // Update the current song and play it
                        currentSong = musicfiles[nextIndex];
                        musicplayer.URL = currentSong;
                        musicplayer.Ctlcontrols.play();
                        isPaused = false;

                        // Update the UI to show the song title and artist
                        titleplaying.Text = Path.GetFileNameWithoutExtension(currentSong);
                        titleplaying2.Text = Path.GetFileNameWithoutExtension(currentSong);

                        // Extract metadata for artist and duration
                        var fileTag = TagLib.File.Create(currentSong);
                        arstist1.Text = fileTag.Tag.FirstPerformer ?? "Unknown Artist";
                        songduration.Text = FormatTime(fileTag.Properties.Duration.TotalSeconds);
                    }
                    else
                    {
                        // If the last song is reached, stop playback
                        musicplayer.Ctlcontrols.stop();
                        isPaused = false;
                        timerPlayback.Enabled = false;
                        pictureBox1.Image = Properties.Resources.Nt6b; // Update the play/pause icon
                    }
                }


            }
        }


        private void volumebar_Scroll(object sender, ScrollEventArgs e)
        {
            musicplayer.settings.volume = volumebar.Value;
        }

        private void Songs_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Multiselect = true,
                Filter = "MP3 Files | *.mp3"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in openFileDialog.FileNames)
                {
                    musicfiles.Add(file);

                    // Extract title, artist, and duration using TagLib
                    var fileTag = TagLib.File.Create(file);
                    string title = Path.GetFileNameWithoutExtension(file);
                    string artist = fileTag.Tag.FirstPerformer ?? "Unknown Artist";
                    string duration = FormatTime(fileTag.Properties.Duration.TotalSeconds);

                    // Add the song information to the DataGridView
                    dataGridViewSongs.Rows.Add(title, artist, duration);
                }

                // Enable play button if there are songs in the playlist
                play.Enabled = musicfiles.Count > 0;
            }
        }
        private void Panel2_Paint(object sender, PaintEventArgs e)
        {
           
        }

        private void Panel1_Paint(object sender, PaintEventArgs e)
        {
        
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Panel3_Paint(object sender, PaintEventArgs e)
        {
      
        }



        private void panel1_Paint(object sender, PaintEventArgs e)
        {
          
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
          
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
            
        }

       

        private void siticoneImageButton1_Click(object sender, EventArgs e)
        {

        }

        private void Next_Click(object sender, EventArgs e)
        {
            if (dataGridViewSongs.SelectedRows.Count > 0)
            {
                int nextIndex = (dataGridViewSongs.SelectedRows[0].Index + 1) % musicfiles.Count;
                dataGridViewSongs.ClearSelection();
                dataGridViewSongs.Rows[nextIndex].Selected = true;
                PlaySelectedSong();
            }
        }

        private void previous_Click(object sender, EventArgs e)
        {
            if (dataGridViewSongs.SelectedRows.Count > 0)
            {
                int prevIndex = (dataGridViewSongs.SelectedRows[0].Index - 1 + musicfiles.Count) % musicfiles.Count;
                dataGridViewSongs.ClearSelection();
                dataGridViewSongs.Rows[prevIndex].Selected = true;
                PlaySelectedSong();
            }
        }

        private void shuffle_Click(object sender, EventArgs e)
        {
            if (musicfiles.Count > 0)
            {
                Random random = new Random();
                int randomIndex = random.Next(musicfiles.Count);
                dataGridViewSongs.ClearSelection();
                dataGridViewSongs.Rows[randomIndex].Selected = true;
                PlaySelectedSong();
            }
        }

        // Helper method to play the selected song from the list
       

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void siticoneImageButton1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            
        }

        private void titleplaying_Click(object sender, EventArgs e)
        {
            
        }

        private void siticonePanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void siticoneButton3_Click(object sender, EventArgs e)
        {
            // Show the playlist panel
            ShowPanel(panelPlaylist);
        }

  
       
        private void panel3_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panelPlaylist_Paint(object sender, PaintEventArgs e)
        {

        }

        private void siticoneButton4_Click(object sender, EventArgs e)
        {
            ShowPanel(panel3);
        }

        // Method to show a specified panel and hide others if necessary
        private void ShowPanel(Panel panel)
        {
            // Hide other panels as needed
     
    
            panelPlaylist.Visible = false;
            panel3.Visible = true;

            // Show the selected panel
            panel.Visible = true;
        }

        private void dataGridViewSongs_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void InitializeDataGridView()
        {

         
            dataGridViewSongs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    dataGridViewSongs.MultiSelect = false;

    // Set styling for the DataGridView
    dataGridViewSongs.BackgroundColor = Color.FromArgb(30, 30, 30); // Dark background
    dataGridViewSongs.BorderStyle = BorderStyle.None;
    dataGridViewSongs.DefaultCellStyle.Font = new Font("Segoe UI", 10);
    dataGridViewSongs.DefaultCellStyle.ForeColor = Color.White;
    dataGridViewSongs.DefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48); // Row background color
    dataGridViewSongs.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 70, 72); // Row selected color
    dataGridViewSongs.DefaultCellStyle.SelectionForeColor = Color.White;

    // Alternating row color
    dataGridViewSongs.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 52);

    // Header style
    dataGridViewSongs.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 62); // Darker header background
    dataGridViewSongs.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
    dataGridViewSongs.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
    dataGridViewSongs.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
    dataGridViewSongs.EnableHeadersVisualStyles = false; // Allows custom header styling

    // Row height and other properties
    dataGridViewSongs.RowTemplate.Height = 35;
    dataGridViewSongs.RowHeadersVisible = false;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void siticonePictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click_1(object sender, EventArgs e)
        {

        }

        private void songduration_Click(object sender, EventArgs e)
        {

        }

        private void arstist1_Click(object sender, EventArgs e)
        {

        }

        private void siticoneImageButton2_Click_1(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void timer2_Tick(object sender, EventArgs e)
        {

        }

        private void btnTestMetadata_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "MP3 Files | *.mp3"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string file = openFileDialog.FileName;

                // Extract metadata using TagLib
                var fileTag = TagLib.File.Create(file);
                string artist = fileTag.Tag.FirstPerformer ?? "Unknown Artist";
                string duration = FormatTime(fileTag.Properties.Duration.TotalSeconds);

                // Show metadata in a MessageBox for testing
                MessageBox.Show($"Artist: {artist}\nDuration: {duration}", "Metadata Test");

                // Set labels directly to verify
                arstist1.Text = artist;
                songduration.Text =  duration;
            }
        }

        private void songtime_MouseDown(object sender, MouseEventArgs e)
        {
            isChangingPosition = true;
        }

        private void songtime_MouseUp(object sender, MouseEventArgs e)
        {
            if (musicplayer.currentMedia != null)
            {
                // Set the new playback position based on the progress bar's value
                double newPosition = musicplayer.currentMedia.duration * (songtime.Value / 100.0);
                musicplayer.Ctlcontrols.currentPosition = newPosition;
            }

            // Reset the flag after adjustment
            isChangingPosition = false;
        }

        private void songtime_MouseMove(object sender, MouseEventArgs e)
        {
            if (isChangingPosition && musicplayer.currentMedia != null)
            {
                // Calculate the new position based on the mouse position over the progress bar
                double percent = (double)e.X / songtime.Width;
                songtime.Value = Math.Max(0, Math.Min(100, (int)(percent * 100)));

                // Display a preview of the new time while dragging
                double newPosition = musicplayer.currentMedia.duration * (songtime.Value / 100.0);
                songduration.Text = $"{FormatTime(newPosition)} / {FormatTime(musicplayer.currentMedia.duration)}";
            }
        }

        private void siticoneProgressBar1(object sender, EventArgs e)
        {
            songtime.MouseDown += songtime_MouseDown;
            songtime.MouseMove += songtime_MouseMove;
            songtime.MouseUp += songtime_MouseUp;

        }
    }
}
