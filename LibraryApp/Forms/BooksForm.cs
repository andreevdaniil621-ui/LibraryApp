using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class BooksForm : Form
{
    private readonly User _currentUser;
    private readonly BookRepository _repo = new();
    private readonly ActionLogRepository _logRepo = new();

    public BooksForm(User user)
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
    private void btnAdd_Click(object sender, EventArgs e) => AddEditBook(null);
    private void btnEdit_Click(object sender, EventArgs e) => EditBook();
    private void btnDelete_Click(object sender, EventArgs e) => DeleteBook();
    private void btnExport_Click(object sender, EventArgs e) => ExportToCsv();

    private void AddEditBook(Book book)
    {
        var form = new BookEditForm(_currentUser, book);
        if (form.ShowDialog() == DialogResult.OK) LoadData();
    }

    private void EditBook()
    {
        if (dgv.CurrentRow?.DataBoundItem is Book b)
            AddEditBook(b);
        else
            MessageBox.Show("Выберите запись.");
    }

    private void DeleteBook()
    {
        if (dgv.CurrentRow?.DataBoundItem is Book b && MessageBox.Show("Удалить книгу?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _repo.Delete(b.Id);
            _logRepo.Log(_currentUser.Login, "DELETE", "Book", b.Title, $"Удалена книга {b.Title}");
            AppEvents.NotifyDataChanged();
            LoadData();
        }
    }

    private void ExportToCsv()
    {
        var data = _repo.GetAll(txtSearch.Text);
        CsvExporter.ExportToCsv(data, $"Books_{DateTime.Now:yyyyMMdd_HHmmss}.csv", _currentUser.Login, _logRepo);
    }

    private void ApplyPermissions()
    {
        bool canEdit = _currentUser.RoleName != "user";
        btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = canEdit;
    }
}