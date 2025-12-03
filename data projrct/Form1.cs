using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace data_projrct
{
    public partial class form1 : Form
    {

        private List<Word> wordsList = new List<Word>();



       

        public form1()
        {
            InitializeComponent();
            dgvword.AutoGenerateColumns = false;

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void btnaddword_Click(object sender, EventArgs e)
        {
            
            DataGridViewEvents.AddDataGridView(wordsList, txtwordadd, txtdefinition, dgvword);

        }

        private void form1_Load(object sender, EventArgs e)
        {
            dgvword.AutoGenerateColumns = false;

        }

        private void btndeleteword_Click(object sender, EventArgs e)
        {
            

        
            DataGridViewEvents.DeleteDataGridView(wordsList, dgvword);
        
        }


        

        private void dgvword_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            DataGridViewEvents.CellClickDataGridView(wordsList, txtwordadd, txtdefinition, dgvword, e);
        }

        private void btneditword_Click(object sender, EventArgs e)
        {
           
            DataGridViewEvents.EditDataGridView(wordsList, txtwordadd, txtdefinition, dgvword);
        }

        private void btnsearchword_Click(object sender, EventArgs e)
        {
            
            DataGridViewEvents.SearchDataGridView(wordsList, txtwordadd, txtdefinition, dgvword);


        }
    }
}