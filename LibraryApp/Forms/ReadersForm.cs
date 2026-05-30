using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class ReadersForm : Form
{
    private readonly User _currentUser;
    private readonly ReaderRepository _repo = new();
    private readonly ActionLogRepository _logRepo = new();

    public ReadersForm(User user)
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
    private void btnAdd_Click(object sender, EventArgs e) => AddEditReader(null);
    private void btnEdit_Click(object sender, EventArgs e) => EditReader();
    private void btnDelete_Click(object sender, EventArgs e) => DeleteReader();
    private void btnExport_Click(object sender, EventArgs e) => ExportToCsv();

    private void AddEditReader(Reader reader)
    {
        var form = new Form
        {
            Text = reader == null ? "Добавление читателя" : "Редактирование читателя",
            Size = new Size(450, 350),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent
        };
        var txtFullName = new TextBox { Location = new Point(140, 20), Size = new Size(250, 25) };
        var txtCard = new TextBox { Location = new Point(140, 60), Size = new Size(250, 25) };
        var txtPhone = new TextBox { Location = new Point(140, 100), Size = new Size(250, 25) };
        var txtEmail = new TextBox { Location = new Point(140, 140), Size = new Size(250, 25) };
        var chkActive = new CheckBox { Text = "Активен", Location = new Point(140, 180), Size = new Size(100, 25), Checked = true };
        var dtpReg = new DateTimePicker { Location = new Point(140, 220), Size = new Size(150, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Now };

        if (reader != null)
        {
            txtFullName.Text = reader.FullName;
            txtCard.Text = reader.LibraryCardNumber;
            txtPhone.Text = reader.Phone;
            txtEmail.Text = reader.Email;
            chkActive.Checked = reader.IsActive;
            dtpReg.Value = DateTime.Parse(reader.RegistrationDate);
        }

        var btnSave = new Button { Text = "Сохранить", Location = new Point(140, 270), Size = new Size(100, 35) };
        btnSave.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtCard.Text))
            {
                MessageBox.Show("ФИО и номер читательского билета обязательны.");
                return;
            }
            var newReader = new Reader
            {
                FullName = txtFullName.Text.Trim(),
                LibraryCardNumber = txtCard.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                RegistrationDate = dtpReg.Value.ToString("yyyy-MM-dd"),
                IsActive = chkActive.Checked
            };
            if (reader == null)
            {
                _repo.Add(newReader);
                _logRepo.Log(_currentUser.Login, "CREATE", "Reader", newReader.FullName, $"Добавлен читатель {newReader.FullName}");
                AppEvents.NotifyDataChanged();

            }
            else
            {
                newReader.Id = reader.Id;
                _repo.Update(newReader);
                _logRepo.Log(_currentUser.Login, "UPDATE", "Reader", newReader.FullName, $"Изменён читатель {newReader.FullName}");
                AppEvents.NotifyDataChanged();

            }
            LoadData();
            form.Close();
        };

        form.Controls.Add(new Label { Text = "ФИО:", Location = new Point(30, 20), Size = new Size(100, 25) }); form.Controls.Add(txtFullName);
        form.Controls.Add(new Label { Text = "№ билета:", Location = new Point(30, 60), Size = new Size(100, 25) }); form.Controls.Add(txtCard);
        form.Controls.Add(new Label { Text = "Телефон:", Location = new Point(30, 100), Size = new Size(100, 25) }); form.Controls.Add(txtPhone);
        form.Controls.Add(new Label { Text = "Email:", Location = new Point(30, 140), Size = new Size(100, 25) }); form.Controls.Add(txtEmail);
        form.Controls.Add(chkActive);
        form.Controls.Add(new Label { Text = "Дата регистрации:", Location = new Point(30, 220), Size = new Size(100, 25) }); form.Controls.Add(dtpReg);
        form.Controls.Add(btnSave);
        form.ShowDialog();
    }

    private void EditReader()
    {
        if (dgv.CurrentRow?.DataBoundItem is Reader r) AddEditReader(r);
        else MessageBox.Show("Выберите запись.");
    }

    private void DeleteReader()
    {
        if (dgv.CurrentRow?.DataBoundItem is Reader r)
        {
            if (_repo.HasActiveLoans(r.Id))
            {
                MessageBox.Show("Нельзя удалить читателя, у которого есть выданные книги. Сначала верните все книги.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Удалить читателя?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _repo.Delete(r.Id);
                _logRepo.Log(_currentUser.Login, "DELETE", "Reader", r.FullName, $"Удалён читатель {r.FullName}");
                AppEvents.NotifyDataChanged();
                LoadData();
            }
        }
        else MessageBox.Show("Выберите запись.");
    }

    private void ExportToCsv()
    {
        var data = _repo.GetAll(txtSearch.Text);
        CsvExporter.ExportToCsv(data, $"Readers_{DateTime.Now:yyyyMMdd_HHmmss}.csv", _currentUser.Login, _logRepo);
    }

    private void ApplyPermissions()
    {
        bool canEdit = _currentUser.RoleName != "user";
        btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = canEdit;
    }
}