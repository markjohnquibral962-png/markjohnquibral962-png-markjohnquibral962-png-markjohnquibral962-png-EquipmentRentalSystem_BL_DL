namespace EquipmentRental.UI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mFile = new ToolStripMenuItem();
            mSave = new ToolStripMenuItem();
            mOpenFolder = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mExit = new ToolStripMenuItem();
            mHelp = new ToolStripMenuItem();
            mAbout = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            tabs = new TabControl();
            tabEquipment = new TabPage();
            dgvEquipment = new DataGridView();
            pnlEq = new FlowLayoutPanel();
            txtSearch = new TextBox();
            btnAddEq = new Button();
            btnEditEq = new Button();
            btnDeleteEq = new Button();
            tabRentals = new TabPage();
            dgvRentals = new DataGridView();
            pnlRent = new FlowLayoutPanel();
            cboFilter = new ComboBox();
            btnNewRental = new Button();
            btnReturn = new Button();
            btnDeleteRental = new Button();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            tabs.SuspendLayout();
            tabEquipment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).BeginInit();
            pnlEq.SuspendLayout();
            tabRentals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRentals).BeginInit();
            pnlRent.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mFile, mHelp });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1027, 28);
            menuStrip1.TabIndex = 2;
            // 
            // mFile
            // 
            mFile.DropDownItems.AddRange(new ToolStripItem[] { mSave, mOpenFolder, toolStripSeparator1, mExit });
            mFile.Name = "mFile";
            mFile.Size = new Size(46, 24);
            mFile.Text = "&File";
            // 
            // mSave
            // 
            mSave.Name = "mSave";
            mSave.Size = new Size(210, 26);
            mSave.Text = "&Save Now";
            mSave.Click += mSave_Click;
            // 
            // mOpenFolder
            // 
            mOpenFolder.Name = "mOpenFolder";
            mOpenFolder.Size = new Size(210, 26);
            mOpenFolder.Text = "&Open Data Folder";
            mOpenFolder.Click += mOpenFolder_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(207, 6);
            // 
            // mExit
            // 
            mExit.Name = "mExit";
            mExit.Size = new Size(210, 26);
            mExit.Text = "E&xit";
            mExit.Click += mExit_Click;
            // 
            // mHelp
            // 
            mHelp.DropDownItems.AddRange(new ToolStripItem[] { mAbout });
            mHelp.Name = "mHelp";
            mHelp.Size = new Size(55, 24);
            mHelp.Text = "&Help";
            // 
            // mAbout
            // 
            mAbout.Name = "mAbout";
            mAbout.Size = new Size(133, 26);
            mAbout.Text = "&About";
            mAbout.Click += mAbout_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip1.Location = new Point(0, 578);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1027, 22);
            statusStrip1.TabIndex = 1;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 16);
            // 
            // tabs
            // 
            tabs.Controls.Add(tabEquipment);
            tabs.Controls.Add(tabRentals);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 28);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(1027, 550);
            tabs.TabIndex = 0;
            // 
            // tabEquipment
            // 
            tabEquipment.Controls.Add(dgvEquipment);
            tabEquipment.Controls.Add(pnlEq);
            tabEquipment.Location = new Point(4, 29);
            tabEquipment.Name = "tabEquipment";
            tabEquipment.Size = new Size(1019, 517);
            tabEquipment.TabIndex = 0;
            tabEquipment.Text = "Equipment";
            // 
            // dgvEquipment
            // 
            dgvEquipment.AllowUserToAddRows = false;
            dgvEquipment.AllowUserToDeleteRows = false;
            dgvEquipment.AllowUserToResizeRows = false;
            dgvEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipment.BackgroundColor = SystemColors.Window;
            dgvEquipment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEquipment.Dock = DockStyle.Fill;
            dgvEquipment.Location = new Point(0, 50);
            dgvEquipment.MultiSelect = false;
            dgvEquipment.Name = "dgvEquipment";
            dgvEquipment.ReadOnly = true;
            dgvEquipment.RowHeadersVisible = false;
            dgvEquipment.RowHeadersWidth = 51;
            dgvEquipment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipment.Size = new Size(1019, 467);
            dgvEquipment.TabIndex = 0;
            dgvEquipment.CellContentClick += dgvEquipment_CellContentClick;
            dgvEquipment.CellDoubleClick += dgvEquipment_CellDoubleClick;
            // 
            // pnlEq
            // 
            pnlEq.Controls.Add(txtSearch);
            pnlEq.Controls.Add(btnAddEq);
            pnlEq.Controls.Add(btnEditEq);
            pnlEq.Controls.Add(btnDeleteEq);
            pnlEq.Dock = DockStyle.Top;
            pnlEq.Location = new Point(0, 0);
            pnlEq.Name = "pnlEq";
            pnlEq.Padding = new Padding(8);
            pnlEq.Size = new Size(1019, 50);
            pnlEq.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(11, 13);
            txtSearch.Margin = new Padding(3, 5, 12, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search name or category...";
            txtSearch.Size = new Size(240, 27);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnAddEq
            // 
            btnAddEq.AutoSize = true;
            btnAddEq.Location = new Point(266, 11);
            btnAddEq.MinimumSize = new Size(90, 28);
            btnAddEq.Name = "btnAddEq";
            btnAddEq.Size = new Size(90, 30);
            btnAddEq.TabIndex = 1;
            btnAddEq.Text = "Add";
            btnAddEq.UseVisualStyleBackColor = true;
            btnAddEq.Click += btnAddEq_Click;
            // 
            // btnEditEq
            // 
            btnEditEq.AutoSize = true;
            btnEditEq.Location = new Point(362, 11);
            btnEditEq.MinimumSize = new Size(90, 28);
            btnEditEq.Name = "btnEditEq";
            btnEditEq.Size = new Size(90, 30);
            btnEditEq.TabIndex = 2;
            btnEditEq.Text = "Edit";
            btnEditEq.UseVisualStyleBackColor = true;
            btnEditEq.Click += btnEditEq_Click;
            // 
            // btnDeleteEq
            // 
            btnDeleteEq.AutoSize = true;
            btnDeleteEq.Location = new Point(458, 11);
            btnDeleteEq.MinimumSize = new Size(90, 28);
            btnDeleteEq.Name = "btnDeleteEq";
            btnDeleteEq.Size = new Size(90, 30);
            btnDeleteEq.TabIndex = 3;
            btnDeleteEq.Text = "Delete";
            btnDeleteEq.UseVisualStyleBackColor = true;
            btnDeleteEq.Click += btnDeleteEq_Click;
            // 
            // tabRentals
            // 
            tabRentals.Controls.Add(dgvRentals);
            tabRentals.Controls.Add(pnlRent);
            tabRentals.Location = new Point(4, 29);
            tabRentals.Name = "tabRentals";
            tabRentals.Size = new Size(1019, 517);
            tabRentals.TabIndex = 1;
            tabRentals.Text = "Rentals";
            // 
            // dgvRentals
            // 
            dgvRentals.AllowUserToAddRows = false;
            dgvRentals.AllowUserToDeleteRows = false;
            dgvRentals.AllowUserToResizeRows = false;
            dgvRentals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRentals.BackgroundColor = SystemColors.Window;
            dgvRentals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRentals.Dock = DockStyle.Fill;
            dgvRentals.Location = new Point(0, 50);
            dgvRentals.MultiSelect = false;
            dgvRentals.Name = "dgvRentals";
            dgvRentals.ReadOnly = true;
            dgvRentals.RowHeadersVisible = false;
            dgvRentals.RowHeadersWidth = 51;
            dgvRentals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRentals.Size = new Size(1019, 467);
            dgvRentals.TabIndex = 0;
            dgvRentals.CellContentClick += dgvRentals_CellContentClick;
            dgvRentals.DataBindingComplete += dgvRentals_DataBindingComplete;
            // 
            // pnlRent
            // 
            pnlRent.Controls.Add(cboFilter);
            pnlRent.Controls.Add(btnNewRental);
            pnlRent.Controls.Add(btnReturn);
            pnlRent.Controls.Add(btnDeleteRental);
            pnlRent.Dock = DockStyle.Top;
            pnlRent.Location = new Point(0, 0);
            pnlRent.Name = "pnlRent";
            pnlRent.Padding = new Padding(8);
            pnlRent.Size = new Size(1019, 50);
            pnlRent.TabIndex = 1;
            // 
            // cboFilter
            // 
            cboFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilter.FormattingEnabled = true;
            cboFilter.Items.AddRange(new object[] { "All", "Active", "Overdue", "Returned" });
            cboFilter.Location = new Point(11, 13);
            cboFilter.Margin = new Padding(3, 5, 12, 3);
            cboFilter.Name = "cboFilter";
            cboFilter.Size = new Size(140, 28);
            cboFilter.TabIndex = 0;
            cboFilter.SelectedIndexChanged += cboFilter_SelectedIndexChanged;
            // 
            // btnNewRental
            // 
            btnNewRental.AutoSize = true;
            btnNewRental.Location = new Point(166, 11);
            btnNewRental.MinimumSize = new Size(90, 28);
            btnNewRental.Name = "btnNewRental";
            btnNewRental.Size = new Size(105, 30);
            btnNewRental.TabIndex = 1;
            btnNewRental.Text = "New Rental";
            btnNewRental.UseVisualStyleBackColor = true;
            btnNewRental.Click += btnNewRental_Click;
            // 
            // btnReturn
            // 
            btnReturn.AutoSize = true;
            btnReturn.Location = new Point(277, 11);
            btnReturn.MinimumSize = new Size(90, 28);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(105, 30);
            btnReturn.TabIndex = 2;
            btnReturn.Text = "Return Item";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnDeleteRental
            // 
            btnDeleteRental.AutoSize = true;
            btnDeleteRental.Location = new Point(388, 11);
            btnDeleteRental.MinimumSize = new Size(90, 28);
            btnDeleteRental.Name = "btnDeleteRental";
            btnDeleteRental.Size = new Size(120, 30);
            btnDeleteRental.TabIndex = 3;
            btnDeleteRental.Text = "Delete Record";
            btnDeleteRental.UseVisualStyleBackColor = true;
            btnDeleteRental.Click += btnDeleteRental_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1027, 600);
            Controls.Add(tabs);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(900, 500);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Equipment Rental Management System";
            Load += frmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tabs.ResumeLayout(false);
            tabEquipment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvEquipment).EndInit();
            pnlEq.ResumeLayout(false);
            pnlEq.PerformLayout();
            tabRentals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRentals).EndInit();
            pnlRent.ResumeLayout(false);
            pnlRent.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mFile;
        private ToolStripMenuItem mSave;
        private ToolStripMenuItem mOpenFolder;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem mExit;
        private ToolStripMenuItem mHelp;
        private ToolStripMenuItem mAbout;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblStatus;
        private TabControl tabs;
        private TabPage tabEquipment;
        private TabPage tabRentals;

        private DataGridView dgvEquipment;
        private DataGridViewTextBoxColumn colEqId;
        private DataGridViewTextBoxColumn colEqName;
        private DataGridViewTextBoxColumn colEqCategory;
        private DataGridViewTextBoxColumn colEqRate;
        private DataGridViewTextBoxColumn colEqTotal;
        private DataGridViewTextBoxColumn colEqAvailable;
        private DataGridViewTextBoxColumn colEqCondition;
        private FlowLayoutPanel pnlEq;
        private TextBox txtSearch;
        private Button btnAddEq;
        private Button btnEditEq;
        private Button btnDeleteEq;

        private DataGridView dgvRentals;
        private DataGridViewTextBoxColumn colRtId;
        private DataGridViewTextBoxColumn colRtEquipment;
        private DataGridViewTextBoxColumn colRtCustomer;
        private DataGridViewTextBoxColumn colRtContact;
        private DataGridViewTextBoxColumn colRtQty;
        private DataGridViewTextBoxColumn colRtStart;
        private DataGridViewTextBoxColumn colRtDue;
        private DataGridViewTextBoxColumn colRtReturn;
        private DataGridViewTextBoxColumn colRtTotal;
        private DataGridViewTextBoxColumn colRtLate;
        private DataGridViewTextBoxColumn colRtStatus;
        private FlowLayoutPanel pnlRent;
        private ComboBox cboFilter;
        private Button btnNewRental;
        private Button btnReturn;
        private Button btnDeleteRental;
    }
}
