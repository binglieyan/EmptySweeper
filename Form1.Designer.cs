namespace EmptySweeper
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel = new TableLayoutPanel();
            selectionPanel = new FlowLayoutPanel();
            driveComboBox = new ComboBox();
            pathTextBox = new TextBox();
            browseButton = new Button();
            actionPanel = new FlowLayoutPanel();
            scanDeleteButton = new Button();
            cancelButton = new Button();
            progressPanel = new FlowLayoutPanel();
            progressBar = new ProgressBar();
            statusLabel = new Label();
            logTextBox = new TextBox();
            folderBrowserDialog = new FolderBrowserDialog();
            tableLayoutPanel.SuspendLayout();
            selectionPanel.SuspendLayout();
            actionPanel.SuspendLayout();
            progressPanel.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel
            // 
            tableLayoutPanel.ColumnCount = 1;
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel.Controls.Add(selectionPanel, 0, 0);
            tableLayoutPanel.Controls.Add(actionPanel, 0, 1);
            tableLayoutPanel.Controls.Add(progressPanel, 0, 2);
            tableLayoutPanel.Controls.Add(logTextBox, 0, 3);
            tableLayoutPanel.Dock = DockStyle.Fill;
            tableLayoutPanel.Location = new Point(0, 0);
            tableLayoutPanel.Name = "tableLayoutPanel";
            tableLayoutPanel.Padding = new Padding(12);
            tableLayoutPanel.RowCount = 4;
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel.Size = new Size(802, 503);
            tableLayoutPanel.TabIndex = 0;
            // 
            // selectionPanel
            // 
            selectionPanel.Controls.Add(driveComboBox);
            selectionPanel.Controls.Add(pathTextBox);
            selectionPanel.Controls.Add(browseButton);
            selectionPanel.Dock = DockStyle.Fill;
            selectionPanel.Location = new Point(15, 15);
            selectionPanel.Name = "selectionPanel";
            selectionPanel.Size = new Size(772, 35);
            selectionPanel.TabIndex = 0;
            selectionPanel.WrapContents = false;
            selectionPanel.Paint += selectionPanel_Paint;
            // 
            // driveComboBox
            // 
            driveComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            driveComboBox.Location = new Point(3, 3);
            driveComboBox.Name = "driveComboBox";
            driveComboBox.Size = new Size(115, 28);
            driveComboBox.TabIndex = 0;
            driveComboBox.SelectedIndexChanged += driveComboBox_SelectedIndexChanged;
            // 
            // pathTextBox
            // 
            pathTextBox.Location = new Point(124, 3);
            pathTextBox.Name = "pathTextBox";
            pathTextBox.ReadOnly = true;
            pathTextBox.Size = new Size(360, 27);
            pathTextBox.TabIndex = 1;
            // 
            // browseButton
            // 
            browseButton.Location = new Point(490, 3);
            browseButton.Name = "browseButton";
            browseButton.Size = new Size(75, 28);
            browseButton.TabIndex = 2;
            browseButton.Text = "浏览…";
            browseButton.Click += browseButton_Click;
            // 
            // actionPanel
            // 
            actionPanel.Controls.Add(scanDeleteButton);
            actionPanel.Controls.Add(cancelButton);
            actionPanel.Dock = DockStyle.Fill;
            actionPanel.Location = new Point(15, 56);
            actionPanel.Name = "actionPanel";
            actionPanel.Size = new Size(772, 35);
            actionPanel.TabIndex = 1;
            actionPanel.WrapContents = false;
            actionPanel.Paint += actionPanel_Paint;
            // 
            // scanDeleteButton
            // 
            scanDeleteButton.Location = new Point(3, 3);
            scanDeleteButton.Name = "scanDeleteButton";
            scanDeleteButton.Size = new Size(105, 28);
            scanDeleteButton.TabIndex = 0;
            scanDeleteButton.Text = "开始扫描";
            scanDeleteButton.Click += scanDeleteButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.Enabled = false;
            cancelButton.Location = new Point(114, 3);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(75, 28);
            cancelButton.TabIndex = 1;
            cancelButton.Text = "取消";
            cancelButton.Click += cancelButton_Click;
            // 
            // progressPanel
            // 
            progressPanel.Controls.Add(progressBar);
            progressPanel.Controls.Add(statusLabel);
            progressPanel.Dock = DockStyle.Fill;
            progressPanel.Location = new Point(15, 97);
            progressPanel.Name = "progressPanel";
            progressPanel.Size = new Size(772, 35);
            progressPanel.TabIndex = 2;
            progressPanel.WrapContents = false;
            progressPanel.Paint += progressPanel_Paint;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(3, 3);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(186, 28);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.TabIndex = 0;
            progressBar.Visible = false;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Location = new Point(195, 0);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(0, 20);
            statusLabel.TabIndex = 1;
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // logTextBox
            // 
            logTextBox.Dock = DockStyle.Fill;
            logTextBox.Font = new Font("Consolas", 9F);
            logTextBox.Location = new Point(15, 138);
            logTextBox.Multiline = true;
            logTextBox.Name = "logTextBox";
            logTextBox.ReadOnly = true;
            logTextBox.ScrollBars = ScrollBars.Vertical;
            logTextBox.Size = new Size(772, 350);
            logTextBox.TabIndex = 3;
            logTextBox.TextChanged += logTextBox_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(802, 503);
            Controls.Add(tableLayoutPanel);
            MinimumSize = new Size(500, 350);
            Name = "Form1";
            Text = "EmptySweeper — 空文件夹清理工具";
            tableLayoutPanel.ResumeLayout(false);
            tableLayoutPanel.PerformLayout();
            selectionPanel.ResumeLayout(false);
            selectionPanel.PerformLayout();
            actionPanel.ResumeLayout(false);
            progressPanel.ResumeLayout(false);
            progressPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel;
        private FlowLayoutPanel selectionPanel;
        private ComboBox driveComboBox;
        private TextBox pathTextBox;
        private Button browseButton;
        private FlowLayoutPanel actionPanel;
        private Button scanDeleteButton;
        private Button cancelButton;
        private FlowLayoutPanel progressPanel;
        private ProgressBar progressBar;
        private Label statusLabel;
        private TextBox logTextBox;
        private FolderBrowserDialog folderBrowserDialog;
    }
}
