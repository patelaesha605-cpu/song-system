using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace song_system
{
    public partial class Form2 : Form
    {
        string constr = "User Id=system;Password=it4;Data Source=localhost:1521;";
        OracleConnection con;
        OracleDataAdapter da;
        public Form2()
        {
            InitializeComponent();
            con = new OracleConnection(constr);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            da = new OracleDataAdapter("Select * from Customer_table", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "CustomerEmail";
            comboBox1.DataSource = dt;

            da = new OracleDataAdapter("Select * from Songs_table", con);
            DataTable dt1 = new DataTable();
            da.Fill(dt1);
            comboBox2.DisplayMember = "Title";
            comboBox2.ValueMember = "songID";
            comboBox2.DataSource = dt1;

        }

        private void comboBox1_DropDownClosed(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string q = $@"select s.* from Songs_table s join Subscribe sub on s.SongID=sub.SongID
                                               join Customer_table c on sub.CustomerEmail=c.CustomEremail where CustomerEmail='{comboBox1.SelectedValue}'";
                //string q = $@"select c.name,s.songid,s.title,s.movie,s.genre,s.main_singer,s.price,sub.customeremail
                //        from songs s join subscribe sub on s.songid=sub.songid
                //                     join customer c on sub.customeremail=c.customeremail
                //                     where c.customeremail='{comboBox1.SelectedValue}'";
                da = new OracleDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            // con.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string q = $@"select c.* from Customer_table c join Subscribe sub on c.CustomerEmail=sub.CustomerEmail 
                join Songs_table s on s.SongID=sub.SongID where SongID='{comboBox2.SelectedValue}'";
                da = new OracleDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
