using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace song_system
{
    public partial class Form1 : Form
    {
        string constr = "User Id=system; Password=it4; Data Source=localhost:1521;   ";
        OracleConnection con;
        OracleDataAdapter da;
        public Form1()
        {
            InitializeComponent();
            con = new OracleConnection(constr);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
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
            comboBox2.ValueMember = "SongID";
            comboBox2.DataSource = dt1;
            loadsub();
        }

        private void comboBox1_DropDownClosed(object sender, EventArgs e)
        {
            da = new OracleDataAdapter($@"Select * from Customer_table where CustomerEmail='{comboBox1.SelectedValue}'", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            label2.Text = dt.Rows[0]["CustomerEmail"].ToString();
            label3.Text = dt.Rows[0]["Name"].ToString();
            label4.Text = dt.Rows[0]["City"].ToString();
            label5.Text = dt.Rows[0]["Gender"].ToString();
        }

        private void comboBox2_DropDownClosed(object sender, EventArgs e)
        {
            da = new OracleDataAdapter($@"select * from Songs_table where SongID={comboBox2.SelectedValue}", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            label6.Text = dt.Rows[0]["SongID"].ToString();
            label7.Text = dt.Rows[0]["Title"].ToString();
            label8.Text = dt.Rows[0]["Movie"].ToString();
            label9.Text = dt.Rows[0]["Genre"].ToString();
            label10.Text = dt.Rows[0]["Main_Singer"].ToString();
            label11.Text = dt.Rows[0]["Price"].ToString();
        }

        private void loadsub()
        {
            da = new OracleDataAdapter("Select *  from Subscribe", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string paymenttype = "";
            if (radioButton1.Checked)
            {
                paymenttype = "CC";
            }
            else if (radioButton2.Checked)
            {
                paymenttype = "DC";
            }
            else if (radioButton3.Checked)
            {
                paymenttype = "Cash";

            }
            else
            {
                MessageBox.Show("Select payment type");
                return;
            }

            try
            {
                con.Open();
                string q = $@"insert into Subscribe values(
                {textBox1.Text},{comboBox2.SelectedValue},'{comboBox1.SelectedValue}','{paymenttype}'
                )";
                OracleCommand cmd = new OracleCommand(q, con);
                //DataTable dt = new DataTable();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Subscribe successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            con.Close();
            loadsub();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            
        }
    }
}
