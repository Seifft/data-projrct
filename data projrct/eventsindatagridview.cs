using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace data_projrct
{
    public static class DataGridViewEvents
    {
        
        public static void AddDataGridView(List<Word> wordsList, TextBox txtWord, TextBox txtDefinition, DataGridView dgvWord)
        {
            Word newWord = new Word(txtWord.Text, txtDefinition.Text);
            functions.InsertWordSorted(wordsList, newWord);

            dgvWord.DataSource = null;
            dgvWord.DataSource = wordsList;

            txtWord.Text = "";
            txtDefinition.Text = "";
        }

        
        public static void DeleteDataGridView(List<Word> wordsList, DataGridView dgvWord)
        {
            if (dgvWord.SelectedRows.Count == 0)
                return;

            int selectedIndex = dgvWord.SelectedRows[0].Index;
            if (selectedIndex >= 0 && selectedIndex < wordsList.Count)
            {
                wordsList.RemoveAt(selectedIndex);

                dgvWord.DataSource = null;
                dgvWord.DataSource = wordsList;
            }
        }

        
        public static void EditDataGridView(List<Word> wordsList, TextBox txtWord, TextBox txtDefinition, DataGridView dgvWord)
        {
            if (dgvWord.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a word first.");
                return;
            }

            int index = dgvWord.SelectedRows[0].Index;

            Word oldWord = wordsList[index];
            wordsList.RemoveAt(index);

            oldWord.Text = txtWord.Text;
            oldWord.Definition = txtDefinition.Text;

            functions.InsertWordSorted(wordsList, oldWord);

            dgvWord.DataSource = null;
            dgvWord.DataSource = wordsList;

            MessageBox.Show("Updated and sorted!");
        }

        
        public static void SearchDataGridView(List<Word> wordsList, TextBox txtWord, TextBox txtDefinition, DataGridView dgvWord)
        {
            if (wordsList.Count == 0)
            {
                MessageBox.Show("List is empty!");
                return;
            }

            int index = functions.BinarySearchByText(wordsList, txtWord.Text);

            if (index != -1)
            {
                
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(0, index);
                CellClickDataGridView(wordsList, txtWord, txtDefinition, dgvWord, args);
            }
            else
            {
                MessageBox.Show("Word not found");
            }
        }


        
        public static void CellClickDataGridView(List<Word> wordsList, TextBox txtWord, TextBox txtDefinition, DataGridView dgvWord, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= wordsList.Count)
                return;

            DataGridViewRow row = dgvWord.Rows[e.RowIndex];

            txtWord.Text = row.Cells[0].Value.ToString();
            txtDefinition.Text = row.Cells[1].Value.ToString();
        }
    }
}

