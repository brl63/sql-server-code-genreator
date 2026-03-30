using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Genrator_business;    

namespace sql_server_code_genrator
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbAggregates.SelectedIndex = 0;
        }

        enum enOperation
        {
            
            Select,
            Insert,
            Update,
            Delete,
            Error
        }
        private enOperation GetSelectedOperation()
        {
            if (rdbSelect.Checked) return enOperation.Select;
            if (rdbInsert.Checked) return enOperation.Insert;
            if (rdbUpdate.Checked) return enOperation.Update;
            if (rdbDelete.Checked) return enOperation.Delete;
            return enOperation.Error;
        }
        enum enaggrregate
        {
            None,
            Count,
            Sum,
            Avg,
            Min,
            Max
        }
        private enaggrregate GetSelectedAggrregate()
        {
            if (cmbAggregates.SelectedItem.ToString()== "Count") return enaggrregate.Count;
            if (cmbAggregates.SelectedItem.ToString() == "Sum") return enaggrregate.Sum;
            if (cmbAggregates.SelectedItem.ToString() == "Avg") return enaggrregate.Avg;
            if (cmbAggregates.SelectedItem.ToString() == "Min") return enaggrregate.Min;
            if (cmbAggregates.SelectedItem.ToString() == "Max") return enaggrregate.Max;
            if (cmbAggregates.SelectedItem.ToString() == "None") return 0;
            return 0;
        }

        private void CreateCode()
        {
            genrator_business business = new genrator_business();
            enOperation op = GetSelectedOperation();
            enaggrregate aggr = GetSelectedAggrregate();
            bool isDistinct = IsDistinctChecked();
            txtOutput.Text = business.GetFullCode(op.ToString(), txtTableName.Text, txtColumnsNames.Text,
                            txtWhere.Text, txtConnString.Text, aggr.ToString(), txtGroupBy.Text, isDistinct);
        }
        private void btnCreate_Click(object sender, EventArgs e)
        {

           CreateCode();
        }



       private void ResetForm()
        {
            txtTableName.Clear();
            txtColumnsNames.Clear();
            txtWhere.Clear();
            txtGroupBy.Clear();
            txtConnString.Clear();
            cmbAggregates.SelectedIndex = 0;
            rdbSelect.Checked = true;
            txtOutput.Clear();
        }   
        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtOutput.Text))
            {
                Clipboard.SetText(txtOutput.Text);
                MessageBox.Show("Code copied to clipboard!");
            }
        }

        private bool IsDistinctChecked()
        {
            return chkDistinct.Checked;
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
