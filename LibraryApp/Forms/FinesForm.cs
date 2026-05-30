using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class FinesForm : Form
{
    private readonly User _currentUser;
    private readonly FineRepository _repo = new();
    private readonly ActionLogRepository _logRepo = new();

    public FinesForm(User user)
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
    private void btnAdd_Click(object sender, EventArgs e) => AddFine();
    private void btnEdit_Click(object sender, EventArgs e) => EditFine();
    private void btnDelete_Click(object sender, EventArgs e) => DeleteFine();
    private void btnExport_Click(object sender, EventArgs e) => ExportToCsv();

    private void AddFine()
    {
        MessageBox.Show("Функция добавления штрафа требует выбора просроченной выдачи.");
    }

    private void EditFine()
    {
        if (dgv.CurrentRow?.DataBoundItem is Fine f)
        {
            var form = new Form { Text = "Редактирование штрафа", Size = new Size(400, 250) };
            var nudAmount = new NumericUpDown { Location = new Point(120, 20), Size = new Size(150, 25), DecimalPlaces = 2, Value = f.Amount };
            var chkPaid = new CheckBox { Text = "Оплачен", Location = new Point(120, 60), Checked = f.IsPaid };
            var dtpPaid = new DateTimePicker { Location = new Point(120, 100), Size = new Size(150, 25), Format = DateTimePickerFormat.Short, Enabled = f.IsPaid };
            var btnSave = new Button { Text = "Сохранить", Location = new Point(120, 150), Size = new Size(100, 35) };
            btnSave.Click += (s, ev) =>
            {
                f.Amount = nudAmount.Value;
                f.IsPaid = chkPaid.Checked;
                f.PaymentDate = chkPaid.Checked ? dtpPaid.Value.ToString("yyyy-MM-dd") : "";
                _repo.Update(f);
                _logRepo.Log(_currentUser.Login, "UPDATE", "Fine", f.Id.ToString(), $"Изменён штраф");
                AppEvents.NotifyDataChanged();
                LoadData();
                form.Close();
            };
            form.Controls.Add(new Label { Text = "Сумма:", Location = new Point(30, 20) }); form.Controls.Add(nudAmount);
            form.Controls.Add(chkPaid);
            form.Controls.Add(new Label { Text = "Дата оплаты:", Location = new Point(30, 100) }); form.Controls.Add(dtpPaid);
            form.Controls.Add(btnSave);
            form.ShowDialog();
        }
        else MessageBox.Show("Выберите запись.");
    }

    private void DeleteFine()
    {
        if (dgv.CurrentRow?.DataBoundItem is Fine f && MessageBox.Show("Удалить штраф?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            _repo.Delete(f.Id);
            _logRepo.Log(_currentUser.Login, "DELETE", "Fine", f.Id.ToString(), "Удалён штраф");
            AppEvents.NotifyDataChanged();
            LoadData();
        }
    }

    private void ExportToCsv()
    {
        var data = _repo.GetAll(txtSearch.Text);
        CsvExporter.ExportToCsv(data, $"Fines_{DateTime.Now:yyyyMMdd_HHmmss}.csv", _currentUser.Login, _logRepo);
    }

    private void ApplyPermissions()
    {
        bool canEdit = _currentUser.RoleName != "user";
        btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = canEdit;
    }
}