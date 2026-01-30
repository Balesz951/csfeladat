using csfeladat;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace csfeladat
{
    public partial class Form1 : Form
    {
        HttpClient client = new HttpClient();
        string baseUrl = "https://retoolapi.dev/QPKNFM/data";

        public Form1()
        {
            InitializeComponent();

            dataGridView1.AutoGenerateColumns = true;

            
            this.Load += Form1_Load;

            
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;

            
            dataGridView1.CellClick += dataGridView1_CellClick;
        }



        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadData();
        }

        
        private async Task LoadData()
        {
            var response = await client.GetAsync(baseUrl);
            var json = await response.Content.ReadAsStringAsync();

            var list = JsonConvert.DeserializeObject<List<Person>>(json);

            
            

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = list;
        }
        
        private async void btnAdd_Click(object sender, EventArgs e)
        {
            var person = new Person
            {
                nevek = txtNev.Text
            };

            var json = JsonConvert.SerializeObject(person);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PostAsync(baseUrl, content);
            await LoadData();
        }

        
        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;

            var json = JsonConvert.SerializeObject(new
            {
                nevek = txtNev.Text
            });

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            await client.PutAsync($"{baseUrl}/{id}", content);

            await LoadData();
        }

        
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int id = (int)dataGridView1.CurrentRow.Cells["id"].Value;
            await client.DeleteAsync($"{baseUrl}/{id}");

            await LoadData();
        }

        
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                txtNev.Text =
                    dataGridView1.CurrentRow.Cells["nevek"].Value.ToString();
            }
        }
    }
}
