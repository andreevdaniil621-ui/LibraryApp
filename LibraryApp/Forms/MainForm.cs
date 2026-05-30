using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class MainForm : Form
{
    private readonly User _currentUser;
    private readonly BookRepository _bookRepo = new();
    private readonly LoanRepository _loanRepo = new();

    public MainForm(User user)
    {
        InitializeComponent();
        _currentUser = user;
        this.Text = $"Библиотека - {_currentUser.FullName} ({_currentUser.RoleName})";
        AppEvents.DataChanged += () => { LoadDashboard(); LoadRecentLoans(); };
        LoadDashboard();
        LoadRecentLoans();
        ApplyRolePermissions();
        this.FormClosed += (s, e) => Application.Exit();
    }

    private void LoadDashboard()
    {
        lblTotalBooks.Text = $"Всего книг: {_bookRepo.GetTotalCount()}";
        lblAvailableBooks.Text = $"Доступно экземпляров: {_bookRepo.GetAvailableCount()}";
        lblActiveLoans.Text = $"Активных выдач: {_loanRepo.GetActiveLoansCount()}";
    }

    private void LoadRecentLoans()
    {
        var list = _loanRepo.GetAll(txtSearchLoan.Text);
        dgvRecentLoans.DataSource = list.Select(l => new
        {
            l.Id,
            Книга = l.BookTitle,
            Читатель = l.ReaderName,
            ДатаВыдачи = l.LoanDate,
            СрокВозврата = l.DueDate,
            Статус = l.Status
        }).ToList();
        if (dgvRecentLoans.Columns.Contains("Id"))
            dgvRecentLoans.Columns["Id"].Visible = false;
    }

    private void ApplyRolePermissions()
    {
        bool isAdmin = _currentUser.RoleName == "admin";
        logsMenuItem.Visible = isAdmin;
        actionLogsMenuItem.Visible = isAdmin;
    }

    private void booksMenuItem_Click(object sender, EventArgs e) => new BooksForm(_currentUser).ShowDialog();
    private void readersMenuItem_Click(object sender, EventArgs e) => new ReadersForm(_currentUser).ShowDialog();
    private void loansMenuItem_Click(object sender, EventArgs e) => new LoansForm(_currentUser).ShowDialog();
    private void finesMenuItem_Click(object sender, EventArgs e) => new FinesForm(_currentUser).ShowDialog();
    private void logsMenuItem_Click(object sender, EventArgs e) => new LoginAttemptsForm().ShowDialog();
    private void actionLogsMenuItem_Click(object sender, EventArgs e) => ShowActionLogs();
    private void btnSearch_Click(object sender, EventArgs e) => LoadRecentLoans();
    private void exitMenuItem_Click(object sender, EventArgs e) => Application.Exit();

    private void ShowActionLogs()
    {
        var repo = new ActionLogRepository();
        var logs = repo.GetAll();
        var frm = new Form { Text = "Журнал действий", Size = new Size(900, 400) };
        var dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true };
        dgv.DataSource = logs.Select(l => new { l.UserLogin, l.ActionType, l.EntityName, l.EntityId, l.Details, l.CreatedAt }).ToList();
        frm.Controls.Add(dgv);
        frm.ShowDialog();
    }
}