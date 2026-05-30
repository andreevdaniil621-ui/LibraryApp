namespace LibraryApp.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        menuStrip1 = new MenuStrip();
        файлToolStripMenuItem = new ToolStripMenuItem();
        exitMenuItem = new ToolStripMenuItem();
        библиотекаToolStripMenuItem = new ToolStripMenuItem();
        booksMenuItem = new ToolStripMenuItem();
        readersMenuItem = new ToolStripMenuItem();
        loansMenuItem = new ToolStripMenuItem();
        finesMenuItem = new ToolStripMenuItem();
        администрированиеToolStripMenuItem = new ToolStripMenuItem();
        logsMenuItem = new ToolStripMenuItem();
        actionLogsMenuItem = new ToolStripMenuItem();
        summaryPanel = new Panel();
        lblTotalBooks = new Label();
        lblAvailableBooks = new Label();
        lblActiveLoans = new Label();
        lblSearchLoan = new Label();
        txtSearchLoan = new TextBox();
        btnSearch = new Button();
        dgvRecentLoans = new DataGridView();
        menuStrip1.SuspendLayout();
        summaryPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRecentLoans).BeginInit();
        SuspendLayout();
        // 
        // menuStrip1
        // 
        menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, библиотекаToolStripMenuItem, администрированиеToolStripMenuItem });
        menuStrip1.Location = new Point(0, 0);
        menuStrip1.Name = "menuStrip1";
        menuStrip1.Size = new Size(936, 24);
        menuStrip1.TabIndex = 5;
        // 
        // файлToolStripMenuItem
        // 
        файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { exitMenuItem });
        файлToolStripMenuItem.Name = "файлToolStripMenuItem";
        файлToolStripMenuItem.Size = new Size(48, 20);
        файлToolStripMenuItem.Text = "Файл";
        // 
        // exitMenuItem
        // 
        exitMenuItem.Name = "exitMenuItem";
        exitMenuItem.Size = new Size(32, 19);
        exitMenuItem.Text = "Выход";
        exitMenuItem.Click += exitMenuItem_Click;
        // 
        // библиотекаToolStripMenuItem
        // 
        библиотекаToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { booksMenuItem, readersMenuItem, loansMenuItem, finesMenuItem });
        библиотекаToolStripMenuItem.Name = "библиотекаToolStripMenuItem";
        библиотекаToolStripMenuItem.Size = new Size(84, 20);
        библиотекаToolStripMenuItem.Text = "Библиотека";
        // 
        // booksMenuItem
        // 
        booksMenuItem.Name = "booksMenuItem";
        booksMenuItem.Size = new Size(125, 22);
        booksMenuItem.Text = "Книги";
        booksMenuItem.Click += booksMenuItem_Click;
        // 
        // readersMenuItem
        // 
        readersMenuItem.Name = "readersMenuItem";
        readersMenuItem.Size = new Size(125, 22);
        readersMenuItem.Text = "Читатели";
        readersMenuItem.Click += readersMenuItem_Click;
        // 
        // loansMenuItem
        // 
        loansMenuItem.Name = "loansMenuItem";
        loansMenuItem.Size = new Size(125, 22);
        loansMenuItem.Text = "Выдачи";
        loansMenuItem.Click += loansMenuItem_Click;
        // 
        // finesMenuItem
        // 
        finesMenuItem.Name = "finesMenuItem";
        finesMenuItem.Size = new Size(125, 22);
        finesMenuItem.Text = "Штрафы";
        finesMenuItem.Click += finesMenuItem_Click;
        // 
        // администрированиеToolStripMenuItem
        // 
        администрированиеToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logsMenuItem, actionLogsMenuItem });
        администрированиеToolStripMenuItem.Name = "администрированиеToolStripMenuItem";
        администрированиеToolStripMenuItem.Size = new Size(134, 20);
        администрированиеToolStripMenuItem.Text = "Администрирование";
        // 
        // logsMenuItem
        // 
        logsMenuItem.Name = "logsMenuItem";
        logsMenuItem.Size = new Size(180, 22);
        logsMenuItem.Text = "Журнал входов";
        logsMenuItem.Click += logsMenuItem_Click;
        // 
        // actionLogsMenuItem
        // 
        actionLogsMenuItem.Name = "actionLogsMenuItem";
        actionLogsMenuItem.Size = new Size(180, 22);
        actionLogsMenuItem.Text = "Журнал действий";
        actionLogsMenuItem.Click += actionLogsMenuItem_Click;
        // 
        // summaryPanel
        // 
        summaryPanel.BorderStyle = BorderStyle.FixedSingle;
        summaryPanel.Controls.Add(lblTotalBooks);
        summaryPanel.Controls.Add(lblAvailableBooks);
        summaryPanel.Controls.Add(lblActiveLoans);
        summaryPanel.Location = new Point(20, 40);
        summaryPanel.Name = "summaryPanel";
        summaryPanel.Size = new Size(400, 100);
        summaryPanel.TabIndex = 4;
        // 
        // lblTotalBooks
        // 
        lblTotalBooks.Location = new Point(10, 10);
        lblTotalBooks.Name = "lblTotalBooks";
        lblTotalBooks.Size = new Size(100, 23);
        lblTotalBooks.TabIndex = 0;
        lblTotalBooks.Text = "Всего книг: 0";
        // 
        // lblAvailableBooks
        // 
        lblAvailableBooks.Location = new Point(10, 40);
        lblAvailableBooks.Name = "lblAvailableBooks";
        lblAvailableBooks.Size = new Size(100, 23);
        lblAvailableBooks.TabIndex = 1;
        lblAvailableBooks.Text = "Доступно: 0";
        // 
        // lblActiveLoans
        // 
        lblActiveLoans.Location = new Point(10, 70);
        lblActiveLoans.Name = "lblActiveLoans";
        lblActiveLoans.Size = new Size(100, 23);
        lblActiveLoans.TabIndex = 2;
        lblActiveLoans.Text = "Активных выдач: 0";
        // 
        // lblSearchLoan
        // 
        lblSearchLoan.Location = new Point(450, 45);
        lblSearchLoan.Name = "lblSearchLoan";
        lblSearchLoan.Size = new Size(100, 23);
        lblSearchLoan.TabIndex = 3;
        lblSearchLoan.Text = "Поиск по названию книги или читателю:";
        // 
        // txtSearchLoan
        // 
        txtSearchLoan.Location = new Point(680, 45);
        txtSearchLoan.Name = "txtSearchLoan";
        txtSearchLoan.Size = new Size(150, 23);
        txtSearchLoan.TabIndex = 2;
        // 
        // btnSearch
        // 
        btnSearch.Location = new Point(840, 44);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(80, 28);
        btnSearch.TabIndex = 1;
        btnSearch.Text = "Искать";
        btnSearch.Click += btnSearch_Click;
        // 
        // dgvRecentLoans
        // 
        dgvRecentLoans.AllowUserToAddRows = false;
        dgvRecentLoans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRecentLoans.Location = new Point(20, 160);
        dgvRecentLoans.Name = "dgvRecentLoans";
        dgvRecentLoans.ReadOnly = true;
        dgvRecentLoans.Size = new Size(900, 370);
        dgvRecentLoans.TabIndex = 0;
        // 
        // MainForm
        // 
        ClientSize = new Size(936, 565);
        Controls.Add(dgvRecentLoans);
        Controls.Add(btnSearch);
        Controls.Add(txtSearchLoan);
        Controls.Add(lblSearchLoan);
        Controls.Add(summaryPanel);
        Controls.Add(menuStrip1);
        MainMenuStrip = menuStrip1;
        Name = "MainForm";
        Text = "Библиотека";
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        summaryPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvRecentLoans).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private MenuStrip menuStrip1;
    private ToolStripMenuItem файлToolStripMenuItem, exitMenuItem;
    private ToolStripMenuItem библиотекаToolStripMenuItem, booksMenuItem, readersMenuItem, loansMenuItem, finesMenuItem;
    private ToolStripMenuItem администрированиеToolStripMenuItem, logsMenuItem, actionLogsMenuItem;
    private Panel summaryPanel;
    private Label lblTotalBooks, lblAvailableBooks, lblActiveLoans;
    private Label lblSearchLoan;
    private TextBox txtSearchLoan;
    private Button btnSearch;
    private DataGridView dgvRecentLoans;
}