using LiverpoolPlayersClient.Model;
using System.Net.Http.Json;
using System.Text.Json;

namespace LiverpoolPlayersClient
{
    public partial class Form1 : Form
    {
        private readonly HttpClient liverpoolClient = new HttpClient();
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            liverpoolClient.BaseAddress = new Uri("http://localhost:5112/");

            liverpoolGrid.AllowUserToAddRows = false;
            liverpoolGrid.ReadOnly = true;
            liverpoolGrid.MultiSelect = false;
            liverpoolGrid.SelectionChanged += liverpoolGrid_SelectionChanged;

        }

        private LiverpoolPlayer BuildPlayerFromInputs(int? id = null)
        {
            return new LiverpoolPlayer
            {
                Id = id ?? 0, // 0 for Add
                Name = txtName.Text.Trim(),
                Position = txtPosition.Text.Trim(),
                JerseyNumber = (int)numJersey.Value,
                Age = (int)numAge.Value,
                Nationality = txtNationality.Text.Trim()
            };
        }

        private bool ValidateInputs(out string msg)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { msg = "Name is required."; return false; }
            if (string.IsNullOrWhiteSpace(txtPosition.Text)) { msg = "Position is required."; return false; }
            if (string.IsNullOrWhiteSpace(txtNationality.Text)) { msg = "Nationality is required."; return false; }
            msg = "";
            return true;
        }

        private void ClearInputs()
        {
            txtId.Text = "";
            txtName.Clear();
            txtPosition.Clear();
            txtNationality.Clear();
            numJersey.Value = Math.Max(numJersey.Minimum, 1);
            numAge.Value = Math.Max(numAge.Minimum, 15);
            btnUpdatePlayer.Enabled = false;
            btnDeletePlayer.Enabled = false;
        }

        private async Task RefreshPlayersAsync()
        {
            var res = await liverpoolClient.GetAsync("api/LiverpoolPlayers");
            if (!res.IsSuccessStatusCode)
            {
                MessageBox.Show($"Load failed {(int)res.StatusCode}: {await res.Content.ReadAsStringAsync()}");
                return;
            }

            var list = await res.Content.ReadFromJsonAsync<List<LiverpoolPlayer>>();
            liverpoolGrid.DataSource = list;
        }

        private void liverpoolGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (liverpoolGrid.CurrentRow?.DataBoundItem is LiverpoolPlayer p)
            {
                txtId.Text = p.Id.ToString();
                txtName.Text = p.Name;
                txtPosition.Text = p.Position;
                numJersey.Value = p.JerseyNumber;
                numAge.Value = p.Age;
                txtNationality.Text = p.Nationality;

                btnUpdatePlayer.Enabled = true;
                btnDeletePlayer.Enabled = true;
            }
            else
            {
                btnUpdatePlayer.Enabled = false;
                btnDeletePlayer.Enabled = false;
            }
        }
        private async void btnGetPlayers_Click(object sender, EventArgs e)
        {
            await RefreshPlayersAsync();
        }

        private async void btnAddPlayer_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out var msg)) { MessageBox.Show(msg); return; }

            
            var newPlayer = BuildPlayerFromInputs();

            var res = await liverpoolClient.PostAsJsonAsync("api/LiverpoolPlayers", newPlayer);
            var body = await res.Content.ReadAsStringAsync();

            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Player added");
                ClearInputs();
                await RefreshPlayersAsync();
            }
            else
            {
                MessageBox.Show($"Add failed {(int)res.StatusCode}: {body}");
            }
        }

       
        private async void btnUpdatePlayer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out var id))
            {
                MessageBox.Show("Select a player to update.");
                return;
            }
            if (!ValidateInputs(out var msg)) { MessageBox.Show(msg); return; }

            var updated = BuildPlayerFromInputs(id);

            var res = await liverpoolClient.PutAsJsonAsync($"api/LiverpoolPlayers/{id}", updated);
            var body = await res.Content.ReadAsStringAsync();

            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Player updated");
                await RefreshPlayersAsync();
            }
            else
            {
                MessageBox.Show($"Update failed {(int)res.StatusCode}: {body}");
            }
        }

        private async void btnDeletePlayer_Click(object sender, EventArgs e)
        { 
            if (!int.TryParse(txtId.Text, out var id)) 
            { 
                MessageBox.Show("Select a player to delete."); 
                return; 
            }
            var res = await liverpoolClient.DeleteAsync($"api/LiverpoolPlayers/{id}");
            var body = await res.Content.ReadAsStringAsync();
            if (res.IsSuccessStatusCode) 
            { 
                MessageBox.Show("Deleted"); 
                ClearInputs(); 
                await RefreshPlayersAsync(); 
            }
            else 
                MessageBox.Show($"Delete failed {(int)res.StatusCode}: {body}");
        }
    }
}
