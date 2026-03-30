namespace sql_server_code_genrator
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.lblTableName = new System.Windows.Forms.Label();
            this.btnCreate = new System.Windows.Forms.Button();
            this.txtTableName = new System.Windows.Forms.TextBox();
            this.lblColumnsNames = new System.Windows.Forms.Label();
            this.txtColumnsNames = new System.Windows.Forms.TextBox();
            this.txtOutput = new System.Windows.Forms.RichTextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.gbOutputarea = new System.Windows.Forms.GroupBox();
            this.btnCopy = new System.Windows.Forms.Button();
            this.gbInputArea = new System.Windows.Forms.GroupBox();
            this.lblConnString = new System.Windows.Forms.Label();
            this.txtConnString = new System.Windows.Forms.TextBox();
            this.cmbAggregates = new System.Windows.Forms.ComboBox();
            this.chkDistinct = new System.Windows.Forms.CheckBox();
            this.lblGroupBy = new System.Windows.Forms.Label();
            this.txtGroupBy = new System.Windows.Forms.TextBox();
            this.rdbInsert = new System.Windows.Forms.RadioButton();
            this.rdbUpdate = new System.Windows.Forms.RadioButton();
            this.rdbDelete = new System.Windows.Forms.RadioButton();
            this.rdbSelect = new System.Windows.Forms.RadioButton();
            this.lblWhere = new System.Windows.Forms.Label();
            this.txtWhere = new System.Windows.Forms.TextBox();
            this.gbOutputarea.SuspendLayout();
            this.gbInputArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTableName
            // 
            this.lblTableName.AutoSize = true;
            this.lblTableName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTableName.ForeColor = System.Drawing.Color.LightGray;
            this.lblTableName.Location = new System.Drawing.Point(20, 130);
            this.lblTableName.Name = "lblTableName";
            this.lblTableName.Size = new System.Drawing.Size(114, 28);
            this.lblTableName.TabIndex = 0;
            this.lblTableName.Text = "Table Name";
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.btnCreate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(90)))), ((int)(((byte)(20)))));
            this.btnCreate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(120)))), ((int)(((byte)(28)))));
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnCreate.Location = new System.Drawing.Point(12, 485);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(197, 60);
            this.btnCreate.TabIndex = 1;
            this.btnCreate.Text = "⚡ Generate CRUD";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // txtTableName
            // 
            this.txtTableName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.txtTableName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTableName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTableName.ForeColor = System.Drawing.Color.LightGray;
            this.txtTableName.Location = new System.Drawing.Point(20, 164);
            this.txtTableName.Name = "txtTableName";
            this.txtTableName.Size = new System.Drawing.Size(220, 34);
            this.txtTableName.TabIndex = 2;
            // 
            // lblColumnsNames
            // 
            this.lblColumnsNames.AutoSize = true;
            this.lblColumnsNames.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblColumnsNames.ForeColor = System.Drawing.Color.LightGray;
            this.lblColumnsNames.Location = new System.Drawing.Point(-3, 193);
            this.lblColumnsNames.Name = "lblColumnsNames";
            this.lblColumnsNames.Size = new System.Drawing.Size(162, 28);
            this.lblColumnsNames.TabIndex = 3;
            this.lblColumnsNames.Text = "Columns Names ,";
            // 
            // txtColumnsNames
            // 
            this.txtColumnsNames.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.txtColumnsNames.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtColumnsNames.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtColumnsNames.ForeColor = System.Drawing.Color.LightGray;
            this.txtColumnsNames.Location = new System.Drawing.Point(19, 227);
            this.txtColumnsNames.Multiline = true;
            this.txtColumnsNames.Name = "txtColumnsNames";
            this.txtColumnsNames.Size = new System.Drawing.Size(360, 60);
            this.txtColumnsNames.TabIndex = 4;
            // 
            // txtOutput
            // 
            this.txtOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOutput.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOutput.ForeColor = System.Drawing.Color.LightGray;
            this.txtOutput.Location = new System.Drawing.Point(10, 37);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.Size = new System.Drawing.Size(758, 593);
            this.txtOutput.TabIndex = 5;
            this.txtOutput.Text = "";
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.IndianRed;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(205)))), ((int)(((byte)(92)))), ((int)(((byte)(92)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnClear.Location = new System.Drawing.Point(247, 485);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(197, 60);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "🧹 Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // gbOutputarea
            // 
            this.gbOutputarea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.gbOutputarea.Controls.Add(this.btnCopy);
            this.gbOutputarea.Controls.Add(this.txtOutput);
            this.gbOutputarea.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbOutputarea.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.gbOutputarea.Location = new System.Drawing.Point(529, 1);
            this.gbOutputarea.Name = "gbOutputarea";
            this.gbOutputarea.Padding = new System.Windows.Forms.Padding(10);
            this.gbOutputarea.Size = new System.Drawing.Size(778, 640);
            this.gbOutputarea.TabIndex = 7;
            this.gbOutputarea.TabStop = false;
            this.gbOutputarea.Text = "Output area";
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnCopy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCopy.FlatAppearance.BorderSize = 0;
            this.btnCopy.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(179)))));
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnCopy.Location = new System.Drawing.Point(281, 496);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(227, 48);
            this.btnCopy.TabIndex = 6;
            this.btnCopy.Text = "📋 Copy";
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // gbInputArea
            // 
            this.gbInputArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.gbInputArea.Controls.Add(this.lblConnString);
            this.gbInputArea.Controls.Add(this.lblTableName);
            this.gbInputArea.Controls.Add(this.txtTableName);
            this.gbInputArea.Controls.Add(this.lblColumnsNames);
            this.gbInputArea.Controls.Add(this.txtColumnsNames);
            this.gbInputArea.Controls.Add(this.btnClear);
            this.gbInputArea.Controls.Add(this.txtConnString);
            this.gbInputArea.Controls.Add(this.cmbAggregates);
            this.gbInputArea.Controls.Add(this.chkDistinct);
            this.gbInputArea.Controls.Add(this.btnCreate);
            this.gbInputArea.Controls.Add(this.lblGroupBy);
            this.gbInputArea.Controls.Add(this.txtGroupBy);
            this.gbInputArea.Controls.Add(this.rdbInsert);
            this.gbInputArea.Controls.Add(this.rdbUpdate);
            this.gbInputArea.Controls.Add(this.rdbDelete);
            this.gbInputArea.Controls.Add(this.rdbSelect);
            this.gbInputArea.Controls.Add(this.lblWhere);
            this.gbInputArea.Controls.Add(this.txtWhere);
            this.gbInputArea.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbInputArea.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.gbInputArea.Location = new System.Drawing.Point(0, 1);
            this.gbInputArea.Name = "gbInputArea";
            this.gbInputArea.Padding = new System.Windows.Forms.Padding(12);
            this.gbInputArea.Size = new System.Drawing.Size(536, 634);
            this.gbInputArea.TabIndex = 8;
            this.gbInputArea.TabStop = false;
            this.gbInputArea.Text = "Input Area";
            // 
            // lblConnString
            // 
            this.lblConnString.AutoSize = true;
            this.lblConnString.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConnString.ForeColor = System.Drawing.Color.LightGray;
            this.lblConnString.Location = new System.Drawing.Point(14, 66);
            this.lblConnString.Name = "lblConnString";
            this.lblConnString.Size = new System.Drawing.Size(249, 28);
            this.lblConnString.TabIndex = 12;
            this.lblConnString.Text = "How u call Your ConnString";
            // 
            // txtConnString
            // 
            this.txtConnString.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.txtConnString.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConnString.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtConnString.ForeColor = System.Drawing.Color.LightGray;
            this.txtConnString.Location = new System.Drawing.Point(20, 94);
            this.txtConnString.Name = "txtConnString";
            this.txtConnString.Size = new System.Drawing.Size(360, 34);
            this.txtConnString.TabIndex = 11;
            // 
            // cmbAggregates
            // 
            this.cmbAggregates.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.cmbAggregates.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbAggregates.ForeColor = System.Drawing.Color.LightGray;
            this.cmbAggregates.FormattingEnabled = true;
            this.cmbAggregates.Items.AddRange(new object[] {
            "None",
            "Sum",
            "Count",
            "AVG",
            "Min",
            "Max"});
            this.cmbAggregates.Location = new System.Drawing.Point(306, 367);
            this.cmbAggregates.Name = "cmbAggregates";
            this.cmbAggregates.Size = new System.Drawing.Size(200, 36);
            this.cmbAggregates.TabIndex = 10;
            this.cmbAggregates.Text = "Aggregates";
            // 
            // chkDistinct
            // 
            this.chkDistinct.AutoSize = true;
            this.chkDistinct.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chkDistinct.ForeColor = System.Drawing.Color.LightGray;
            this.chkDistinct.Location = new System.Drawing.Point(393, 255);
            this.chkDistinct.Name = "chkDistinct";
            this.chkDistinct.Size = new System.Drawing.Size(104, 32);
            this.chkDistinct.TabIndex = 8;
            this.chkDistinct.Text = "Distinct";
            this.chkDistinct.UseVisualStyleBackColor = true;
            // 
            // lblGroupBy
            // 
            this.lblGroupBy.AutoSize = true;
            this.lblGroupBy.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGroupBy.ForeColor = System.Drawing.Color.LightGray;
            this.lblGroupBy.Location = new System.Drawing.Point(21, 370);
            this.lblGroupBy.Name = "lblGroupBy";
            this.lblGroupBy.Size = new System.Drawing.Size(89, 28);
            this.lblGroupBy.TabIndex = 7;
            this.lblGroupBy.Text = "GroupBy";
            // 
            // txtGroupBy
            // 
            this.txtGroupBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.txtGroupBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGroupBy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGroupBy.ForeColor = System.Drawing.Color.LightGray;
            this.txtGroupBy.Location = new System.Drawing.Point(20, 421);
            this.txtGroupBy.Name = "txtGroupBy";
            this.txtGroupBy.Size = new System.Drawing.Size(360, 34);
            this.txtGroupBy.TabIndex = 6;
            // 
            // rdbInsert
            // 
            this.rdbInsert.AutoSize = true;
            this.rdbInsert.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbInsert.ForeColor = System.Drawing.Color.LightGray;
            this.rdbInsert.Location = new System.Drawing.Point(404, 140);
            this.rdbInsert.Name = "rdbInsert";
            this.rdbInsert.Size = new System.Drawing.Size(85, 32);
            this.rdbInsert.TabIndex = 5;
            this.rdbInsert.TabStop = true;
            this.rdbInsert.Tag = "Insert";
            this.rdbInsert.Text = "Insert";
            this.rdbInsert.UseVisualStyleBackColor = true;
            // 
            // rdbUpdate
            // 
            this.rdbUpdate.AutoSize = true;
            this.rdbUpdate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbUpdate.ForeColor = System.Drawing.Color.LightGray;
            this.rdbUpdate.Location = new System.Drawing.Point(404, 110);
            this.rdbUpdate.Name = "rdbUpdate";
            this.rdbUpdate.Size = new System.Drawing.Size(102, 32);
            this.rdbUpdate.TabIndex = 4;
            this.rdbUpdate.TabStop = true;
            this.rdbUpdate.Tag = "Update";
            this.rdbUpdate.Text = "Update";
            this.rdbUpdate.UseVisualStyleBackColor = true;
            // 
            // rdbDelete
            // 
            this.rdbDelete.AutoSize = true;
            this.rdbDelete.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbDelete.ForeColor = System.Drawing.Color.LightGray;
            this.rdbDelete.Location = new System.Drawing.Point(404, 80);
            this.rdbDelete.Name = "rdbDelete";
            this.rdbDelete.Size = new System.Drawing.Size(93, 32);
            this.rdbDelete.TabIndex = 3;
            this.rdbDelete.TabStop = true;
            this.rdbDelete.Tag = "Delete";
            this.rdbDelete.Text = "Delete";
            this.rdbDelete.UseVisualStyleBackColor = true;
            // 
            // rdbSelect
            // 
            this.rdbSelect.AutoSize = true;
            this.rdbSelect.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rdbSelect.ForeColor = System.Drawing.Color.LightGray;
            this.rdbSelect.Location = new System.Drawing.Point(404, 50);
            this.rdbSelect.Name = "rdbSelect";
            this.rdbSelect.Size = new System.Drawing.Size(89, 32);
            this.rdbSelect.TabIndex = 2;
            this.rdbSelect.TabStop = true;
            this.rdbSelect.Tag = "Select";
            this.rdbSelect.Text = "Select";
            this.rdbSelect.UseVisualStyleBackColor = true;
            // 
            // lblWhere
            // 
            this.lblWhere.AutoSize = true;
            this.lblWhere.ForeColor = System.Drawing.Color.LightGray;
            this.lblWhere.Location = new System.Drawing.Point(21, 282);
            this.lblWhere.Name = "lblWhere";
            this.lblWhere.Size = new System.Drawing.Size(69, 28);
            this.lblWhere.TabIndex = 1;
            this.lblWhere.Text = "Where";
            // 
            // txtWhere
            // 
            this.txtWhere.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            this.txtWhere.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWhere.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWhere.ForeColor = System.Drawing.Color.LightGray;
            this.txtWhere.Location = new System.Drawing.Point(20, 314);
            this.txtWhere.Name = "txtWhere";
            this.txtWhere.Size = new System.Drawing.Size(360, 34);
            this.txtWhere.TabIndex = 0;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(1319, 546);
            this.Controls.Add(this.gbOutputarea);
            this.Controls.Add(this.gbInputArea);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.LightGray;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "MainForm";
            this.Text = "Sql Server Code Genrator";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbOutputarea.ResumeLayout(false);
            this.gbInputArea.ResumeLayout(false);
            this.gbInputArea.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblTableName;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.TextBox txtTableName;
        private System.Windows.Forms.Label lblColumnsNames;
        private System.Windows.Forms.TextBox txtColumnsNames;
        private System.Windows.Forms.RichTextBox txtOutput;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox gbOutputarea;
        private System.Windows.Forms.GroupBox gbInputArea;
        private System.Windows.Forms.Label lblWhere;
        private System.Windows.Forms.TextBox txtWhere;
        private System.Windows.Forms.RadioButton rdbInsert;
        private System.Windows.Forms.RadioButton rdbUpdate;
        private System.Windows.Forms.RadioButton rdbDelete;
        private System.Windows.Forms.RadioButton rdbSelect;
        private System.Windows.Forms.TextBox txtGroupBy;
        private System.Windows.Forms.CheckBox chkDistinct;
        private System.Windows.Forms.Label lblGroupBy;
        private System.Windows.Forms.ComboBox cmbAggregates;
        private System.Windows.Forms.Label lblConnString;
        private System.Windows.Forms.TextBox txtConnString;
        private System.Windows.Forms.Button btnCopy;
    }
}

