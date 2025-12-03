namespace data_projrct
{
    partial class form1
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
            this.components = new System.ComponentModel.Container();
            this.tapword = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.txtdefinition = new System.Windows.Forms.TextBox();
            this.lblwordcount = new System.Windows.Forms.Label();
            this.btndeleteword = new System.Windows.Forms.Button();
            this.btnsearchword = new System.Windows.Forms.Button();
            this.btnaddword = new System.Windows.Forms.Button();
            this.btneditword = new System.Windows.Forms.Button();
            this.txtwordadd = new System.Windows.Forms.TextBox();
            this.dgvword = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnclear = new System.Windows.Forms.Button();
            this.checkIsFavorite = new System.Windows.Forms.CheckBox();
            this.btncancel = new System.Windows.Forms.Button();
            this.btnsaveword = new System.Windows.Forms.Button();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.txtword = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnMarkAsReviewed = new System.Windows.Forms.Button();
            this.btnremovereview = new System.Windows.Forms.Button();
            this.btnAddToReview = new System.Windows.Forms.Button();
            this.btnNextInQueue = new System.Windows.Forms.Button();
            this.btnClearReviewQueue = new System.Windows.Forms.Button();
            this.listBoxReviewQueue = new System.Windows.Forms.ListBox();
            this.listBoxFavorites = new System.Windows.Forms.ListBox();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.listBoxActionHistory = new System.Windows.Forms.ListBox();
            this.listBoxSearchHistory = new System.Windows.Forms.ListBox();
            this.btnClearHistory = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnRedo = new System.Windows.Forms.Button();
            this.btnClearSearchHistory = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.colword = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDefinition = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colfavorite = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.tapword.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvword)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tapword
            // 
            this.tapword.Controls.Add(this.tabPage1);
            this.tapword.Controls.Add(this.tabPage2);
            this.tapword.Controls.Add(this.tabPage3);
            this.tapword.Controls.Add(this.tabPage4);
            this.tapword.Location = new System.Drawing.Point(0, 0);
            this.tapword.Name = "tapword";
            this.tapword.SelectedIndex = 0;
            this.tapword.Size = new System.Drawing.Size(1259, 438);
            this.tapword.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.txtdefinition);
            this.tabPage1.Controls.Add(this.lblwordcount);
            this.tabPage1.Controls.Add(this.btndeleteword);
            this.tabPage1.Controls.Add(this.btnsearchword);
            this.tabPage1.Controls.Add(this.btnaddword);
            this.tabPage1.Controls.Add(this.btneditword);
            this.tabPage1.Controls.Add(this.txtwordadd);
            this.tabPage1.Controls.Add(this.dgvword);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1251, 409);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // txtdefinition
            // 
            this.txtdefinition.Location = new System.Drawing.Point(471, 193);
            this.txtdefinition.Name = "txtdefinition";
            this.txtdefinition.Size = new System.Drawing.Size(308, 22);
            this.txtdefinition.TabIndex = 8;
            // 
            // lblwordcount
            // 
            this.lblwordcount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblwordcount.Location = new System.Drawing.Point(1172, 358);
            this.lblwordcount.Name = "lblwordcount";
            this.lblwordcount.Size = new System.Drawing.Size(73, 48);
            this.lblwordcount.TabIndex = 7;
            this.lblwordcount.Text = "0";
            // 
            // btndeleteword
            // 
            this.btndeleteword.Location = new System.Drawing.Point(296, 257);
            this.btndeleteword.Name = "btndeleteword";
            this.btndeleteword.Size = new System.Drawing.Size(75, 23);
            this.btndeleteword.TabIndex = 6;
            this.btndeleteword.Text = "Delete";
            this.btndeleteword.UseVisualStyleBackColor = true;
            this.btndeleteword.Click += new System.EventHandler(this.btndeleteword_Click);
            // 
            // btnsearchword
            // 
            this.btnsearchword.Location = new System.Drawing.Point(42, 316);
            this.btnsearchword.Name = "btnsearchword";
            this.btnsearchword.Size = new System.Drawing.Size(75, 23);
            this.btnsearchword.TabIndex = 4;
            this.btnsearchword.Text = "search";
            this.btnsearchword.UseVisualStyleBackColor = true;
            this.btnsearchword.Click += new System.EventHandler(this.btnsearchword_Click);
            // 
            // btnaddword
            // 
            this.btnaddword.Location = new System.Drawing.Point(31, 257);
            this.btnaddword.Name = "btnaddword";
            this.btnaddword.Size = new System.Drawing.Size(75, 36);
            this.btnaddword.TabIndex = 3;
            this.btnaddword.Text = "Add";
            this.btnaddword.UseVisualStyleBackColor = true;
            this.btnaddword.Click += new System.EventHandler(this.btnaddword_Click);
            // 
            // btneditword
            // 
            this.btneditword.Location = new System.Drawing.Point(176, 257);
            this.btneditword.Name = "btneditword";
            this.btneditword.Size = new System.Drawing.Size(75, 23);
            this.btneditword.TabIndex = 2;
            this.btneditword.Text = "Edit";
            this.btneditword.UseVisualStyleBackColor = true;
            this.btneditword.Click += new System.EventHandler(this.btneditword_Click);
            // 
            // txtwordadd
            // 
            this.txtwordadd.Location = new System.Drawing.Point(21, 195);
            this.txtwordadd.Name = "txtwordadd";
            this.txtwordadd.Size = new System.Drawing.Size(308, 22);
            this.txtwordadd.TabIndex = 1;
            // 
            // dgvword
            // 
            this.dgvword.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvword.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colword,
            this.colDefinition,
            this.colfavorite});
            this.dgvword.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvword.Location = new System.Drawing.Point(3, 3);
            this.dgvword.MultiSelect = false;
            this.dgvword.Name = "dgvword";
            this.dgvword.RowHeadersWidth = 51;
            this.dgvword.RowTemplate.Height = 24;
            this.dgvword.Size = new System.Drawing.Size(1245, 168);
            this.dgvword.TabIndex = 0;
            this.dgvword.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvword_CellClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnclear);
            this.tabPage2.Controls.Add(this.checkIsFavorite);
            this.tabPage2.Controls.Add(this.btncancel);
            this.tabPage2.Controls.Add(this.btnsaveword);
            this.tabPage2.Controls.Add(this.richTextBox1);
            this.tabPage2.Controls.Add(this.txtword);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1251, 409);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnclear
            // 
            this.btnclear.Location = new System.Drawing.Point(670, 244);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(75, 23);
            this.btnclear.TabIndex = 5;
            this.btnclear.Text = "clear";
            this.btnclear.UseVisualStyleBackColor = true;
            // 
            // checkIsFavorite
            // 
            this.checkIsFavorite.AutoSize = true;
            this.checkIsFavorite.Location = new System.Drawing.Point(529, 244);
            this.checkIsFavorite.Name = "checkIsFavorite";
            this.checkIsFavorite.Size = new System.Drawing.Size(78, 20);
            this.checkIsFavorite.TabIndex = 4;
            this.checkIsFavorite.Text = "Favorite";
            this.checkIsFavorite.UseVisualStyleBackColor = true;
            // 
            // btncancel
            // 
            this.btncancel.Location = new System.Drawing.Point(399, 244);
            this.btncancel.Name = "btncancel";
            this.btncancel.Size = new System.Drawing.Size(75, 23);
            this.btncancel.TabIndex = 3;
            this.btncancel.Text = "cancel";
            this.btncancel.UseVisualStyleBackColor = true;
            // 
            // btnsaveword
            // 
            this.btnsaveword.Location = new System.Drawing.Point(201, 244);
            this.btnsaveword.Name = "btnsaveword";
            this.btnsaveword.Size = new System.Drawing.Size(75, 23);
            this.btnsaveword.TabIndex = 2;
            this.btnsaveword.Text = "save";
            this.btnsaveword.UseVisualStyleBackColor = true;
            // 
            // richTextBox1
            // 
            this.richTextBox1.Location = new System.Drawing.Point(655, 39);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(100, 96);
            this.richTextBox1.TabIndex = 1;
            this.richTextBox1.Text = "";
            // 
            // txtword
            // 
            this.txtword.Location = new System.Drawing.Point(52, 76);
            this.txtword.MaxLength = 100;
            this.txtword.Name = "txtword";
            this.txtword.Size = new System.Drawing.Size(100, 22);
            this.txtword.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnMarkAsReviewed);
            this.tabPage3.Controls.Add(this.btnremovereview);
            this.tabPage3.Controls.Add(this.btnAddToReview);
            this.tabPage3.Controls.Add(this.btnNextInQueue);
            this.tabPage3.Controls.Add(this.btnClearReviewQueue);
            this.tabPage3.Controls.Add(this.listBoxReviewQueue);
            this.tabPage3.Controls.Add(this.listBoxFavorites);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1251, 409);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "tabPage3";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnMarkAsReviewed
            // 
            this.btnMarkAsReviewed.Location = new System.Drawing.Point(807, 221);
            this.btnMarkAsReviewed.Name = "btnMarkAsReviewed";
            this.btnMarkAsReviewed.Size = new System.Drawing.Size(146, 62);
            this.btnMarkAsReviewed.TabIndex = 6;
            this.btnMarkAsReviewed.Text = "MarkAsReviewed";
            this.btnMarkAsReviewed.UseVisualStyleBackColor = true;
            // 
            // btnremovereview
            // 
            this.btnremovereview.Location = new System.Drawing.Point(227, 214);
            this.btnremovereview.Name = "btnremovereview";
            this.btnremovereview.Size = new System.Drawing.Size(105, 54);
            this.btnremovereview.TabIndex = 5;
            this.btnremovereview.Text = "RemoveFromFavorites\t";
            this.btnremovereview.UseVisualStyleBackColor = true;
            this.btnremovereview.Click += new System.EventHandler(this.button5_Click);
            // 
            // btnAddToReview
            // 
            this.btnAddToReview.Location = new System.Drawing.Point(87, 260);
            this.btnAddToReview.Name = "btnAddToReview";
            this.btnAddToReview.Size = new System.Drawing.Size(75, 23);
            this.btnAddToReview.TabIndex = 4;
            this.btnAddToReview.Text = "Add";
            this.btnAddToReview.UseVisualStyleBackColor = true;
            // 
            // btnNextInQueue
            // 
            this.btnNextInQueue.Location = new System.Drawing.Point(403, 260);
            this.btnNextInQueue.Name = "btnNextInQueue";
            this.btnNextInQueue.Size = new System.Drawing.Size(75, 23);
            this.btnNextInQueue.TabIndex = 3;
            this.btnNextInQueue.Text = "NextInQueue";
            this.btnNextInQueue.UseVisualStyleBackColor = true;
            // 
            // btnClearReviewQueue
            // 
            this.btnClearReviewQueue.Location = new System.Drawing.Point(626, 294);
            this.btnClearReviewQueue.Name = "btnClearReviewQueue";
            this.btnClearReviewQueue.Size = new System.Drawing.Size(140, 56);
            this.btnClearReviewQueue.TabIndex = 2;
            this.btnClearReviewQueue.Text = "ClearReviewQueue";
            this.btnClearReviewQueue.UseVisualStyleBackColor = true;
            // 
            // listBoxReviewQueue
            // 
            this.listBoxReviewQueue.FormattingEnabled = true;
            this.listBoxReviewQueue.ItemHeight = 16;
            this.listBoxReviewQueue.Location = new System.Drawing.Point(783, 26);
            this.listBoxReviewQueue.Name = "listBoxReviewQueue";
            this.listBoxReviewQueue.Size = new System.Drawing.Size(120, 84);
            this.listBoxReviewQueue.TabIndex = 1;
            // 
            // listBoxFavorites
            // 
            this.listBoxFavorites.FormattingEnabled = true;
            this.listBoxFavorites.ItemHeight = 16;
            this.listBoxFavorites.Location = new System.Drawing.Point(99, 26);
            this.listBoxFavorites.Name = "listBoxFavorites";
            this.listBoxFavorites.Size = new System.Drawing.Size(120, 84);
            this.listBoxFavorites.TabIndex = 0;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.listBoxActionHistory);
            this.tabPage4.Controls.Add(this.listBoxSearchHistory);
            this.tabPage4.Controls.Add(this.btnClearHistory);
            this.tabPage4.Controls.Add(this.btnUndo);
            this.tabPage4.Controls.Add(this.btnRedo);
            this.tabPage4.Controls.Add(this.btnClearSearchHistory);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1251, 409);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "tabPage4";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // listBoxActionHistory
            // 
            this.listBoxActionHistory.FormattingEnabled = true;
            this.listBoxActionHistory.ItemHeight = 16;
            this.listBoxActionHistory.Location = new System.Drawing.Point(577, 24);
            this.listBoxActionHistory.Name = "listBoxActionHistory";
            this.listBoxActionHistory.Size = new System.Drawing.Size(398, 164);
            this.listBoxActionHistory.TabIndex = 5;
            // 
            // listBoxSearchHistory
            // 
            this.listBoxSearchHistory.FormattingEnabled = true;
            this.listBoxSearchHistory.ItemHeight = 16;
            this.listBoxSearchHistory.Location = new System.Drawing.Point(8, 6);
            this.listBoxSearchHistory.Name = "listBoxSearchHistory";
            this.listBoxSearchHistory.Size = new System.Drawing.Size(252, 180);
            this.listBoxSearchHistory.TabIndex = 4;
            // 
            // btnClearHistory
            // 
            this.btnClearHistory.Location = new System.Drawing.Point(515, 285);
            this.btnClearHistory.Name = "btnClearHistory";
            this.btnClearHistory.Size = new System.Drawing.Size(141, 65);
            this.btnClearHistory.TabIndex = 3;
            this.btnClearHistory.Text = "ClearHistory";
            this.btnClearHistory.UseVisualStyleBackColor = true;
            // 
            // btnUndo
            // 
            this.btnUndo.Location = new System.Drawing.Point(212, 314);
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.Size = new System.Drawing.Size(75, 23);
            this.btnUndo.TabIndex = 2;
            this.btnUndo.Text = "Undo";
            this.btnUndo.UseVisualStyleBackColor = true;
            // 
            // btnRedo
            // 
            this.btnRedo.Location = new System.Drawing.Point(336, 297);
            this.btnRedo.Name = "btnRedo";
            this.btnRedo.Size = new System.Drawing.Size(88, 28);
            this.btnRedo.TabIndex = 1;
            this.btnRedo.Text = "Redo";
            this.btnRedo.UseVisualStyleBackColor = true;
            // 
            // btnClearSearchHistory
            // 
            this.btnClearSearchHistory.Location = new System.Drawing.Point(8, 297);
            this.btnClearSearchHistory.Name = "btnClearSearchHistory";
            this.btnClearSearchHistory.Size = new System.Drawing.Size(157, 40);
            this.btnClearSearchHistory.TabIndex = 0;
            this.btnClearSearchHistory.Text = "ClearSearchHistory";
            this.btnClearSearchHistory.UseVisualStyleBackColor = true;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // colword
            // 
            this.colword.DataPropertyName = "Text";
            this.colword.HeaderText = "word";
            this.colword.MinimumWidth = 6;
            this.colword.Name = "colword";
            this.colword.ReadOnly = true;
            this.colword.Width = 125;
            // 
            // colDefinition
            // 
            this.colDefinition.DataPropertyName = "Definition";
            this.colDefinition.HeaderText = "Definition";
            this.colDefinition.MinimumWidth = 6;
            this.colDefinition.Name = "colDefinition";
            this.colDefinition.ReadOnly = true;
            this.colDefinition.Width = 200;
            // 
            // colfavorite
            // 
            this.colfavorite.HeaderText = "Favorite";
            this.colfavorite.MinimumWidth = 6;
            this.colfavorite.Name = "colfavorite";
            this.colfavorite.ReadOnly = true;
            this.colfavorite.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colfavorite.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colfavorite.Width = 70;
            // 
            // form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1271, 450);
            this.Controls.Add(this.tapword);
            this.Name = "form1";
            this.Text = "form1";
            this.Load += new System.EventHandler(this.form1_Load);
            this.tapword.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvword)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tapword;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label lblwordcount;
        private System.Windows.Forms.Button btndeleteword;
        private System.Windows.Forms.Button btnsearchword;
        private System.Windows.Forms.Button btnaddword;
        private System.Windows.Forms.Button btneditword;
        private System.Windows.Forms.TextBox txtwordadd;
        private System.Windows.Forms.DataGridView dgvword;
        private System.Windows.Forms.TextBox txtword;
        private System.Windows.Forms.Button btncancel;
        private System.Windows.Forms.Button btnsaveword;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.CheckBox checkIsFavorite;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnremovereview;
        private System.Windows.Forms.Button btnAddToReview;
        private System.Windows.Forms.Button btnNextInQueue;
        private System.Windows.Forms.Button btnClearReviewQueue;
        private System.Windows.Forms.ListBox listBoxReviewQueue;
        private System.Windows.Forms.ListBox listBoxFavorites;
        private System.Windows.Forms.Button btnMarkAsReviewed;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.ListBox listBoxActionHistory;
        private System.Windows.Forms.ListBox listBoxSearchHistory;
        private System.Windows.Forms.Button btnClearHistory;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnRedo;
        private System.Windows.Forms.Button btnClearSearchHistory;
        private System.Windows.Forms.TextBox txtdefinition;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colword;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDefinition;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colfavorite;
    }
}

