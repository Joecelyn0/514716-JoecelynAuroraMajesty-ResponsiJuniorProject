using System;
using Npgsql;
using System.Data;
using System.Windows.Forms;

namespace Responsi2_514716
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnInsert.Click += btnInsert_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            dvgDaftarPerformaTim.CellClick += dvgDaftarPerformaTim_CellClick;
        }

        private NpgsqlConnection conn;
        string connString = "Host=localhost;Username=postgres;Password=informatika;Database=Responsi2";

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
