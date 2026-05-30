using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class LoansForm : Form
{
    private readonly User _currentUser;
    private readonly LoanRepository _repo = new();
    private readonly ActionLogRepository _logRepo = new();

    public LoansForm(User user)
    {
        InitializeComponent();
        _currentUser = user;
        LoadData();
        ApplyPermissions();
    }

    private void LoadData()
    {
        dgv.DataSource = null;
        dgv.DataSource = _repo.GetAll(txtSearch.Text);
        if (dgv.Columns.Contains("Id")) dgv.Columns["Id"].Visible = false;
    }

    private void btnSearch_Click(object sender, EventArgs e) => LoadData();
    private void btnAdd_Click(object sender, EventArgs e) => AddLoan();
    private void btnEdit_Click(object sender, EventArgs e) => EditLoan();
    private void btnDelete_Click(object sender, EventArgs e) => DeleteLoan();
    private void btnExport_Click(object sender, EventArgs e) => ExportToCsv();
    private void btnReturn_Click(object sender, EventArgs e) => ReturnBook();

    private void AddLoan()
    {
        var form = new LoanEditForm(_currentUser, null);
        if (form.ShowDialog() == DialogResult.OK) LoadData();
    }

    private void EditLoan()
    {
        if (dgv.CurrentRow?.DataBoundItem is Loan l)
        {
            var form = new LoanEditForm(_currentUser, l);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }
        else MessageBox.Show("Выберите запись.");
    }

    private void DeleteLoan()
    {
        if (dgv.CurrentRow?.DataBoundItem is Loan l && MessageBox.Show("Удалить запись о выдаче?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _repo.Delete(l.Id);
            _logRepo.Log(_currentUser.Login, "DELETE", "Loan", l.BookTitle, $"Удалена выдача книги {l.BookTitle}");
            LoadData();
        }
    }

    private void ReturnBook()
    {
        if (dgv.CurrentRow?.DataBoundItem is Loan l && l.Status == "Выдана")
        {
            l.Status = "Возвращена";
            l.ReturnDate = DateTime.Now.ToString("yyyy-MM-dd");
            _repo.Update(l);
            var bookRepo = new BookRepository();
            bookRepo.UpdateQuantity(l.BookId, +1);
            _logRepo.Log(_currentUser.Login, "UPDATE", "Loan", l.BookTitle, $"Возврат книги {l.BookTitle}");
            LoadData();
        }
        else if (dgv.CurrentRow?.DataBoundItem is Loan l2 && l2.Status != "Выдана")
            MessageBox.Show("Эта книга уже возвращена.");
        else
            MessageBox.Show("Выберите запись.");
    }

    private void ExportToCsv()
    {
        var data = _repo.GetAll(txtSearch.Text);
        CsvExporter.ExportToCsv(data, $"Loans_{DateTime.Now:yyyyMMdd_HHmmss}.csv", _currentUser.Login, _logRepo);
    }

    private void ApplyPermissions()
    {
        bool canEdit = _currentUser.RoleName != "user";
        btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = btnReturn.Enabled = canEdit;
    }
}