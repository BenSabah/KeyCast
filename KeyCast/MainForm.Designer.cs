namespace KeyCast
{
    partial class MainForm
    {
        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.targetCard = new KeyCast.RoundedCard();
            this.targetLayout = new System.Windows.Forms.TableLayoutPanel();
            this.targetHeader = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTarget = new System.Windows.Forms.Label();
            this.rbAuto = new System.Windows.Forms.RadioButton();
            this.rbManual = new System.Windows.Forms.RadioButton();
            this.targetStack = new System.Windows.Forms.Panel();
            this.cboWindows = new KeyCast.ThemedComboBox();
            this.txtTitleWrap = new KeyCast.RoundedCard();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.btnRefresh = new KeyCast.RoundedButton();
            this.paletteCard = new KeyCast.RoundedCard();
            this.paletteLayout = new System.Windows.Forms.TableLayoutPanel();
            this.tabBar = new System.Windows.Forms.FlowLayoutPanel();
            this.lblPalette = new System.Windows.Forms.Label();
            this.tabHost = new System.Windows.Forms.Panel();
            this.seqCard = new KeyCast.RoundedCard();
            this.seqLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblSeq = new System.Windows.Forms.Label();
            this.keysWrap = new KeyCast.RoundedCard();
            this.flpSequence = new System.Windows.Forms.FlowLayoutPanel();
            this.actionsRow = new System.Windows.Forms.TableLayoutPanel();
            this.leftActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLoad = new KeyCast.RoundedButton();
            this.btnSave = new KeyCast.RoundedButton();
            this.btnClear = new KeyCast.RoundedButton();
            this.rightActions = new System.Windows.Forms.FlowLayoutPanel();
            this.repeatWrap = new KeyCast.RoundedCard();
            this.numRepeat = new System.Windows.Forms.NumericUpDown();
            this.btnRepeat = new KeyCast.RoundedButton();
            this.btnDelete = new KeyCast.RoundedButton();
            this.footerPanel = new System.Windows.Forms.TableLayoutPanel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.ctaPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnClose = new KeyCast.RoundedButton();
            this.btnSend = new KeyCast.RoundedButton();
            this.openFileDlg = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDlg = new System.Windows.Forms.SaveFileDialog();
            this.rootLayout.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.targetCard.SuspendLayout();
            this.targetLayout.SuspendLayout();
            this.targetHeader.SuspendLayout();
            this.targetStack.SuspendLayout();
            this.txtTitleWrap.SuspendLayout();
            this.paletteCard.SuspendLayout();
            this.paletteLayout.SuspendLayout();
            this.tabBar.SuspendLayout();
            this.seqCard.SuspendLayout();
            this.seqLayout.SuspendLayout();
            this.keysWrap.SuspendLayout();
            this.actionsRow.SuspendLayout();
            this.leftActions.SuspendLayout();
            this.rightActions.SuspendLayout();
            this.repeatWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRepeat)).BeginInit();
            this.footerPanel.SuspendLayout();
            this.ctaPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // rootLayout
            // 
            this.rootLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.rootLayout.ColumnCount = 1;
            this.rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.Controls.Add(this.headerPanel, 0, 0);
            this.rootLayout.Controls.Add(this.targetCard, 0, 1);
            this.rootLayout.Controls.Add(this.paletteCard, 0, 2);
            this.rootLayout.Controls.Add(this.seqCard, 0, 3);
            this.rootLayout.Controls.Add(this.footerPanel, 0, 4);
            this.rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rootLayout.Location = new System.Drawing.Point(0, 0);
            this.rootLayout.Margin = new System.Windows.Forms.Padding(4);
            this.rootLayout.Name = "rootLayout";
            this.rootLayout.Padding = new System.Windows.Forms.Padding(22, 20, 22, 18);
            this.rootLayout.RowCount = 5;
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 218F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rootLayout.Size = new System.Drawing.Size(950, 812);
            this.rootLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(22, 20);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(906, 72);
            this.headerPanel.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(120, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "KeyCast";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.lblSubtitle.Location = new System.Drawing.Point(2, 45);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(357, 21);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Send keystroke sequences to any desktop window";
            // 
            // targetCard
            // 
            this.targetCard.AutoSize = true;
            this.targetCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.targetCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.targetCard.Controls.Add(this.targetLayout);
            this.targetCard.CornerRadius = 8;
            this.targetCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.targetCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.targetCard.Location = new System.Drawing.Point(22, 104);
            this.targetCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.targetCard.Name = "targetCard";
            this.targetCard.Padding = new System.Windows.Forms.Padding(18, 12, 18, 15);
            this.targetCard.Size = new System.Drawing.Size(906, 98);
            this.targetCard.TabIndex = 1;
            // 
            // targetLayout
            // 
            this.targetLayout.AutoSize = true;
            this.targetLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.targetLayout.ColumnCount = 2;
            this.targetLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.targetLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.targetLayout.Controls.Add(this.targetHeader, 0, 0);
            this.targetLayout.Controls.Add(this.targetStack, 0, 1);
            this.targetLayout.Controls.Add(this.btnRefresh, 1, 1);
            this.targetLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.targetLayout.Location = new System.Drawing.Point(18, 12);
            this.targetLayout.Margin = new System.Windows.Forms.Padding(4);
            this.targetLayout.Name = "targetLayout";
            this.targetLayout.RowCount = 2;
            this.targetLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.targetLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.targetLayout.Size = new System.Drawing.Size(870, 71);
            this.targetLayout.TabIndex = 0;
            // 
            // targetHeader
            // 
            this.targetHeader.AutoSize = true;
            this.targetHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.targetLayout.SetColumnSpan(this.targetHeader, 2);
            this.targetHeader.Controls.Add(this.lblTarget);
            this.targetHeader.Controls.Add(this.rbAuto);
            this.targetHeader.Controls.Add(this.rbManual);
            this.targetHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.targetHeader.Location = new System.Drawing.Point(0, 0);
            this.targetHeader.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.targetHeader.Name = "targetHeader";
            this.targetHeader.Size = new System.Drawing.Size(870, 25);
            this.targetHeader.TabIndex = 0;
            this.targetHeader.WrapContents = false;
            // 
            // lblTarget
            // 
            this.lblTarget.AutoSize = true;
            this.lblTarget.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.lblTarget.Location = new System.Drawing.Point(0, 4);
            this.lblTarget.Margin = new System.Windows.Forms.Padding(0, 4, 22, 0);
            this.lblTarget.Name = "lblTarget";
            this.lblTarget.Size = new System.Drawing.Size(128, 19);
            this.lblTarget.TabIndex = 0;
            this.lblTarget.Text = "TARGET WINDOW";
            // 
            // rbAuto
            // 
            this.rbAuto.AutoSize = true;
            this.rbAuto.Checked = true;
            this.rbAuto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.rbAuto.Location = new System.Drawing.Point(150, 0);
            this.rbAuto.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.rbAuto.Name = "rbAuto";
            this.rbAuto.Size = new System.Drawing.Size(149, 25);
            this.rbAuto.TabIndex = 1;
            this.rbAuto.TabStop = true;
            this.rbAuto.Text = "Running window";
            this.rbAuto.CheckedChanged += new System.EventHandler(this.rbMode_CheckedChanged);
            // 
            // rbManual
            // 
            this.rbManual.AutoSize = true;
            this.rbManual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.rbManual.Location = new System.Drawing.Point(317, 0);
            this.rbManual.Margin = new System.Windows.Forms.Padding(0);
            this.rbManual.Name = "rbManual";
            this.rbManual.Size = new System.Drawing.Size(115, 25);
            this.rbManual.TabIndex = 2;
            this.rbManual.Text = "Custom title";
            this.rbManual.CheckedChanged += new System.EventHandler(this.rbMode_CheckedChanged);
            // 
            // targetStack
            // 
            this.targetStack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.targetStack.Controls.Add(this.cboWindows);
            this.targetStack.Controls.Add(this.txtTitleWrap);
            this.targetStack.Dock = System.Windows.Forms.DockStyle.Fill;
            this.targetStack.Location = new System.Drawing.Point(0, 33);
            this.targetStack.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.targetStack.Name = "targetStack";
            this.targetStack.Size = new System.Drawing.Size(752, 38);
            this.targetStack.TabIndex = 1;
            // 
            // cboWindows
            // 
            this.cboWindows.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.cboWindows.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cboWindows.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cboWindows.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWindows.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboWindows.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.cboWindows.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.cboWindows.ItemHeight = 22;
            this.cboWindows.Location = new System.Drawing.Point(0, 0);
            this.cboWindows.Margin = new System.Windows.Forms.Padding(4);
            this.cboWindows.Name = "cboWindows";
            this.cboWindows.Size = new System.Drawing.Size(752, 28);
            this.cboWindows.TabIndex = 0;
            // 
            // txtTitleWrap
            // 
            this.txtTitleWrap.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.txtTitleWrap.Controls.Add(this.txtTitle);
            this.txtTitleWrap.CornerRadius = 6;
            this.txtTitleWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTitleWrap.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.txtTitleWrap.Location = new System.Drawing.Point(0, 0);
            this.txtTitleWrap.Margin = new System.Windows.Forms.Padding(4);
            this.txtTitleWrap.Name = "txtTitleWrap";
            this.txtTitleWrap.Padding = new System.Windows.Forms.Padding(10, 8, 10, 6);
            this.txtTitleWrap.Size = new System.Drawing.Size(752, 38);
            this.txtTitleWrap.TabIndex = 1;
            this.txtTitleWrap.Visible = false;
            // 
            // txtTitle
            // 
            this.txtTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.txtTitle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.txtTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.txtTitle.Location = new System.Drawing.Point(10, 8);
            this.txtTitle.Margin = new System.Windows.Forms.Padding(4);
            this.txtTitle.Name = "txtTitle";
            this.txtTitle.Size = new System.Drawing.Size(732, 21);
            this.txtTitle.TabIndex = 0;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRefresh.CornerRadius = 6;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnRefresh.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.btnRefresh.Location = new System.Drawing.Point(762, 33);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(0);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.btnRefresh.PressColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnRefresh.ShowBorder = true;
            this.btnRefresh.Size = new System.Drawing.Size(108, 35);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // paletteCard
            // 
            this.paletteCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.paletteCard.Controls.Add(this.paletteLayout);
            this.paletteCard.CornerRadius = 8;
            this.paletteCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.paletteCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.paletteCard.Location = new System.Drawing.Point(22, 214);
            this.paletteCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.paletteCard.Name = "paletteCard";
            this.paletteCard.Padding = new System.Windows.Forms.Padding(18, 12, 18, 15);
            this.paletteCard.Size = new System.Drawing.Size(906, 206);
            this.paletteCard.TabIndex = 2;
            // 
            // paletteLayout
            // 
            this.paletteLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.paletteLayout.ColumnCount = 1;
            this.paletteLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.paletteLayout.Controls.Add(this.tabBar, 0, 0);
            this.paletteLayout.Controls.Add(this.tabHost, 0, 1);
            this.paletteLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.paletteLayout.Location = new System.Drawing.Point(18, 12);
            this.paletteLayout.Margin = new System.Windows.Forms.Padding(4);
            this.paletteLayout.Name = "paletteLayout";
            this.paletteLayout.RowCount = 2;
            this.paletteLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.paletteLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.paletteLayout.Size = new System.Drawing.Size(870, 179);
            this.paletteLayout.TabIndex = 0;
            // 
            // tabBar
            // 
            this.tabBar.AutoSize = true;
            this.tabBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.tabBar.Controls.Add(this.lblPalette);
            this.tabBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabBar.Location = new System.Drawing.Point(0, 0);
            this.tabBar.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.tabBar.Name = "tabBar";
            this.tabBar.Size = new System.Drawing.Size(870, 28);
            this.tabBar.TabIndex = 0;
            this.tabBar.WrapContents = false;
            // 
            // lblPalette
            // 
            this.lblPalette.AutoSize = true;
            this.lblPalette.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.lblPalette.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblPalette.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.lblPalette.Location = new System.Drawing.Point(0, 9);
            this.lblPalette.Margin = new System.Windows.Forms.Padding(0, 9, 18, 0);
            this.lblPalette.Name = "lblPalette";
            this.lblPalette.Size = new System.Drawing.Size(93, 19);
            this.lblPalette.TabIndex = 0;
            this.lblPalette.Text = "KEY PALETTE";
            // 
            // tabHost
            // 
            this.tabHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.tabHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabHost.Location = new System.Drawing.Point(0, 38);
            this.tabHost.Margin = new System.Windows.Forms.Padding(0);
            this.tabHost.Name = "tabHost";
            this.tabHost.Size = new System.Drawing.Size(870, 141);
            this.tabHost.TabIndex = 1;
            // 
            // seqCard
            // 
            this.seqCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.seqCard.Controls.Add(this.seqLayout);
            this.seqCard.CornerRadius = 8;
            this.seqCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seqCard.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.seqCard.Location = new System.Drawing.Point(22, 432);
            this.seqCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this.seqCard.Name = "seqCard";
            this.seqCard.Padding = new System.Windows.Forms.Padding(18, 12, 18, 15);
            this.seqCard.Size = new System.Drawing.Size(906, 308);
            this.seqCard.TabIndex = 3;
            // 
            // seqLayout
            // 
            this.seqLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.seqLayout.ColumnCount = 1;
            this.seqLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.seqLayout.Controls.Add(this.lblSeq, 0, 0);
            this.seqLayout.Controls.Add(this.keysWrap, 0, 1);
            this.seqLayout.Controls.Add(this.actionsRow, 0, 2);
            this.seqLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.seqLayout.Location = new System.Drawing.Point(18, 12);
            this.seqLayout.Margin = new System.Windows.Forms.Padding(4);
            this.seqLayout.Name = "seqLayout";
            this.seqLayout.RowCount = 3;
            this.seqLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.seqLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.seqLayout.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.seqLayout.Size = new System.Drawing.Size(870, 281);
            this.seqLayout.TabIndex = 0;
            // 
            // lblSeq
            // 
            this.lblSeq.AutoSize = true;
            this.lblSeq.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.lblSeq.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblSeq.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.lblSeq.Location = new System.Drawing.Point(0, 0);
            this.lblSeq.Margin = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.lblSeq.Name = "lblSeq";
            this.lblSeq.Size = new System.Drawing.Size(141, 19);
            this.lblSeq.TabIndex = 0;
            this.lblSeq.Text = "SEQUENCE TO SEND";
            // 
            // keysWrap
            // 
            this.keysWrap.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.keysWrap.Controls.Add(this.flpSequence);
            this.keysWrap.CornerRadius = 6;
            this.keysWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.keysWrap.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.keysWrap.Location = new System.Drawing.Point(0, 24);
            this.keysWrap.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this.keysWrap.Name = "keysWrap";
            this.keysWrap.Padding = new System.Windows.Forms.Padding(8);
            this.keysWrap.Size = new System.Drawing.Size(870, 212);
            this.keysWrap.TabIndex = 2;
            // 
            // flpSequence
            // 
            this.flpSequence.AllowDrop = true;
            this.flpSequence.AutoScroll = true;
            this.flpSequence.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.flpSequence.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSequence.Location = new System.Drawing.Point(8, 8);
            this.flpSequence.Margin = new System.Windows.Forms.Padding(4);
            this.flpSequence.Name = "flpSequence";
            this.flpSequence.Padding = new System.Windows.Forms.Padding(2);
            this.flpSequence.Size = new System.Drawing.Size(854, 196);
            this.flpSequence.TabIndex = 0;
            // 
            // actionsRow
            // 
            this.actionsRow.AutoSize = true;
            this.actionsRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.actionsRow.ColumnCount = 2;
            this.actionsRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.actionsRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.actionsRow.Controls.Add(this.leftActions, 0, 0);
            this.actionsRow.Controls.Add(this.rightActions, 1, 0);
            this.actionsRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actionsRow.Location = new System.Drawing.Point(0, 246);
            this.actionsRow.Margin = new System.Windows.Forms.Padding(0);
            this.actionsRow.Name = "actionsRow";
            this.actionsRow.RowCount = 1;
            this.actionsRow.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.actionsRow.Size = new System.Drawing.Size(870, 35);
            this.actionsRow.TabIndex = 3;
            // 
            // leftActions
            // 
            this.leftActions.AutoSize = true;
            this.leftActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.leftActions.Controls.Add(this.btnLoad);
            this.leftActions.Controls.Add(this.btnSave);
            this.leftActions.Controls.Add(this.btnClear);
            this.leftActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftActions.Location = new System.Drawing.Point(0, 0);
            this.leftActions.Margin = new System.Windows.Forms.Padding(0);
            this.leftActions.Name = "leftActions";
            this.leftActions.Size = new System.Drawing.Size(435, 35);
            this.leftActions.TabIndex = 0;
            this.leftActions.WrapContents = false;
            // 
            // btnLoad
            // 
            this.btnLoad.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnLoad.CornerRadius = 6;
            this.btnLoad.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoad.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.btnLoad.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnLoad.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.btnLoad.Location = new System.Drawing.Point(0, 0);
            this.btnLoad.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.btnLoad.PressColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnLoad.ShowBorder = true;
            this.btnLoad.Size = new System.Drawing.Size(92, 35);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Load...";
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnSave
            // 
            this.btnSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnSave.CornerRadius = 6;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnSave.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.btnSave.Location = new System.Drawing.Point(100, 0);
            this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSave.Name = "btnSave";
            this.btnSave.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.btnSave.PressColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnSave.ShowBorder = true;
            this.btnSave.Size = new System.Drawing.Size(92, 35);
            this.btnSave.TabIndex = 1;
            this.btnSave.Text = "Save...";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClear
            // 
            this.btnClear.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClear.CornerRadius = 6;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnClear.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.btnClear.Location = new System.Drawing.Point(200, 0);
            this.btnClear.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnClear.Name = "btnClear";
            this.btnClear.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.btnClear.PressColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnClear.ShowBorder = true;
            this.btnClear.Size = new System.Drawing.Size(75, 35);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // rightActions
            // 
            this.rightActions.AutoSize = true;
            this.rightActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.rightActions.Controls.Add(this.repeatWrap);
            this.rightActions.Controls.Add(this.btnRepeat);
            this.rightActions.Controls.Add(this.btnDelete);
            this.rightActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightActions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.rightActions.Location = new System.Drawing.Point(435, 0);
            this.rightActions.Margin = new System.Windows.Forms.Padding(0);
            this.rightActions.Name = "rightActions";
            this.rightActions.Size = new System.Drawing.Size(435, 35);
            this.rightActions.TabIndex = 1;
            this.rightActions.WrapContents = false;
            // 
            // repeatWrap
            // 
            this.repeatWrap.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.repeatWrap.Controls.Add(this.numRepeat);
            this.repeatWrap.CornerRadius = 6;
            this.repeatWrap.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.repeatWrap.Location = new System.Drawing.Point(357, 0);
            this.repeatWrap.Margin = new System.Windows.Forms.Padding(0);
            this.repeatWrap.Name = "repeatWrap";
            this.repeatWrap.Padding = new System.Windows.Forms.Padding(8, 6, 2, 5);
            this.repeatWrap.Size = new System.Drawing.Size(78, 35);
            this.repeatWrap.TabIndex = 0;
            // 
            // numRepeat
            // 
            this.numRepeat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.numRepeat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numRepeat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numRepeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.numRepeat.Location = new System.Drawing.Point(8, 6);
            this.numRepeat.Margin = new System.Windows.Forms.Padding(4);
            this.numRepeat.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numRepeat.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRepeat.Name = "numRepeat";
            this.numRepeat.Size = new System.Drawing.Size(68, 24);
            this.numRepeat.TabIndex = 0;
            this.numRepeat.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnRepeat
            // 
            this.btnRepeat.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnRepeat.CornerRadius = 6;
            this.btnRepeat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRepeat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRepeat.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.btnRepeat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnRepeat.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.btnRepeat.Location = new System.Drawing.Point(251, 0);
            this.btnRepeat.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnRepeat.Name = "btnRepeat";
            this.btnRepeat.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.btnRepeat.PressColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnRepeat.ShowBorder = true;
            this.btnRepeat.Size = new System.Drawing.Size(98, 35);
            this.btnRepeat.TabIndex = 1;
            this.btnRepeat.Text = "Repeat ×";
            this.btnRepeat.Click += new System.EventHandler(this.btnRepeat_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnDelete.CornerRadius = 6;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnDelete.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.btnDelete.Location = new System.Drawing.Point(158, 0);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.btnDelete.PressColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnDelete.ShowBorder = true;
            this.btnDelete.Size = new System.Drawing.Size(85, 35);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // footerPanel
            // 
            this.footerPanel.AutoSize = true;
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.footerPanel.ColumnCount = 2;
            this.footerPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footerPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.footerPanel.Controls.Add(this.lblStatus, 0, 0);
            this.footerPanel.Controls.Add(this.ctaPanel, 1, 0);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerPanel.Location = new System.Drawing.Point(22, 752);
            this.footerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.RowCount = 1;
            this.footerPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.footerPanel.Size = new System.Drawing.Size(906, 42);
            this.footerPanel.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.lblStatus.Location = new System.Drawing.Point(2, 0);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 15, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(626, 42);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Ready — click any key to build a sequence.";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ctaPanel
            // 
            this.ctaPanel.AutoSize = true;
            this.ctaPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.ctaPanel.Controls.Add(this.btnClose);
            this.ctaPanel.Controls.Add(this.btnSend);
            this.ctaPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.ctaPanel.Location = new System.Drawing.Point(643, 0);
            this.ctaPanel.Margin = new System.Windows.Forms.Padding(0);
            this.ctaPanel.Name = "ctaPanel";
            this.ctaPanel.Size = new System.Drawing.Size(263, 42);
            this.ctaPanel.TabIndex = 1;
            this.ctaPanel.WrapContents = false;
            // 
            // btnClose
            // 
            this.btnClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClose.CornerRadius = 6;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.btnClose.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.btnClose.Location = new System.Drawing.Point(158, 0);
            this.btnClose.Margin = new System.Windows.Forms.Padding(0);
            this.btnClose.Name = "btnClose";
            this.btnClose.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(53)))), ((int)(((byte)(53)))));
            this.btnClose.PressColor = System.Drawing.Color.FromArgb(((int)(((byte)(78)))), ((int)(((byte)(78)))), ((int)(((byte)(78)))));
            this.btnClose.ShowBorder = true;
            this.btnClose.Size = new System.Drawing.Size(105, 42);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSend
            // 
            this.btnSend.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(194)))), ((int)(((byte)(255)))));
            this.btnSend.CornerRadius = 6;
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(20)))), ((int)(((byte)(25)))));
            this.btnSend.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(206)))), ((int)(((byte)(255)))));
            this.btnSend.Location = new System.Drawing.Point(0, 0);
            this.btnSend.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnSend.Name = "btnSend";
            this.btnSend.NormalColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(194)))), ((int)(((byte)(255)))));
            this.btnSend.PressColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(168)))), ((int)(((byte)(226)))));
            this.btnSend.ShowBorder = false;
            this.btnSend.Size = new System.Drawing.Size(148, 42);
            this.btnSend.TabIndex = 0;
            this.btnSend.Text = "Send Keys";
            this.btnSend.Click += new System.EventHandler(this.btnSendKeys_Click);
            // 
            // openFileDlg
            // 
            this.openFileDlg.Filter = "KeyCast Files (*.kcast)|*.kcast|All Files (*.*)|*.*";
            // 
            // saveFileDlg
            // 
            this.saveFileDlg.DefaultExt = "kcast";
            this.saveFileDlg.Filter = "KeyCast Files (*.kcast)|*.kcast|All Files (*.*)|*.*";
            // 
            // MainForm
            // 
            this.AcceptButton = this.btnSend;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(32)))), ((int)(((byte)(32)))));
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(950, 812);
            this.Controls.Add(this.rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(796, 663);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KeyCast";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.rootLayout.ResumeLayout(false);
            this.rootLayout.PerformLayout();
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.targetCard.ResumeLayout(false);
            this.targetCard.PerformLayout();
            this.targetLayout.ResumeLayout(false);
            this.targetLayout.PerformLayout();
            this.targetHeader.ResumeLayout(false);
            this.targetHeader.PerformLayout();
            this.targetStack.ResumeLayout(false);
            this.txtTitleWrap.ResumeLayout(false);
            this.txtTitleWrap.PerformLayout();
            this.paletteCard.ResumeLayout(false);
            this.paletteLayout.ResumeLayout(false);
            this.paletteLayout.PerformLayout();
            this.tabBar.ResumeLayout(false);
            this.tabBar.PerformLayout();
            this.seqCard.ResumeLayout(false);
            this.seqLayout.ResumeLayout(false);
            this.seqLayout.PerformLayout();
            this.keysWrap.ResumeLayout(false);
            this.actionsRow.ResumeLayout(false);
            this.actionsRow.PerformLayout();
            this.leftActions.ResumeLayout(false);
            this.rightActions.ResumeLayout(false);
            this.repeatWrap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numRepeat)).EndInit();
            this.footerPanel.ResumeLayout(false);
            this.footerPanel.PerformLayout();
            this.ctaPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel rootLayout;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private KeyCast.RoundedCard targetCard;
        private System.Windows.Forms.TableLayoutPanel targetLayout;
        private System.Windows.Forms.FlowLayoutPanel targetHeader;
        private System.Windows.Forms.Label lblTarget;
        private System.Windows.Forms.RadioButton rbAuto;
        private System.Windows.Forms.RadioButton rbManual;
        private System.Windows.Forms.Panel targetStack;
        private KeyCast.ThemedComboBox cboWindows;
        private KeyCast.RoundedCard txtTitleWrap;
        private System.Windows.Forms.TextBox txtTitle;
        private KeyCast.RoundedButton btnRefresh;
        private KeyCast.RoundedCard paletteCard;
        private System.Windows.Forms.TableLayoutPanel paletteLayout;
        private System.Windows.Forms.FlowLayoutPanel tabBar;
        private System.Windows.Forms.Label lblPalette;
        private System.Windows.Forms.Panel tabHost;
        private KeyCast.RoundedCard seqCard;
        private System.Windows.Forms.TableLayoutPanel seqLayout;
        private System.Windows.Forms.Label lblSeq;
        private KeyCast.RoundedCard keysWrap;
        private System.Windows.Forms.FlowLayoutPanel flpSequence;
        private System.Windows.Forms.TableLayoutPanel actionsRow;
        private System.Windows.Forms.FlowLayoutPanel leftActions;
        private KeyCast.RoundedButton btnLoad;
        private KeyCast.RoundedButton btnSave;
        private System.Windows.Forms.FlowLayoutPanel rightActions;
        private KeyCast.RoundedCard repeatWrap;
        private System.Windows.Forms.NumericUpDown numRepeat;
        private KeyCast.RoundedButton btnRepeat;
        private KeyCast.RoundedButton btnDelete;
        private KeyCast.RoundedButton btnClear;
        private System.Windows.Forms.TableLayoutPanel footerPanel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FlowLayoutPanel ctaPanel;
        private KeyCast.RoundedButton btnClose;
        private KeyCast.RoundedButton btnSend;
        private System.Windows.Forms.OpenFileDialog openFileDlg;
        private System.Windows.Forms.SaveFileDialog saveFileDlg;
    }
}
