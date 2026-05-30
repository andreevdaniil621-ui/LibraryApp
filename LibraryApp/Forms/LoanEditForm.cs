using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class LoanEditForm : Form
{
    private readonly User _currentUser;
    private readonly Loan _loan;
    private readonly LoanRepository _loanRepo = new();
    private readonly BookRepository _bookRepo = new();
    private readonly ReaderRepository _readerRepo = new();
    private readonly ActionLogRepository _logRepo = new();

    public LoanEditForm(User user, Loan loan)
    {
        _currentUser = user;
        _loan = loan;
        InitializeComponent();
        LoadData();
        if (loan != null) LoadLoanData();
    }

    private void LoadData()
    {
        var books = _bookRepo.GetAll();
        cbBook.DataSource = books.Where(b => b.AvailableQuantity > 0 || (_loan != null && b.Id == _loan.BookId)).ToList();
        var readers = _readerRepo.GetAll();
        cbReader.DataSource = readers;
    }

    private void LoadLoanData()
    {
        if (_loan == null) return;
        cbBook.SelectedValue = _loan.BookId;
        cbReader.SelectedValue = _loan.ReaderId;
        dtpLoanDate.Value = DateTime.Parse(_loan.LoanDate);
        dtpDueDate.Value = DateTime.Parse(_loan.DueDate);
        txtStatus.Text = _loan.Status;
        if (_loan.Status != "Выдана") btnSave.Enabled = false;
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (cbBook.SelectedItem == null || cbReader.SelectedItem == null)
        {
            MessageBox.Show("Выберите книгу и читателя.");
            return;
        }
        var loan = new Loan
        {
            BookId = (int)cbBook.SelectedValue,
            ReaderId = (int)cbReader.SelectedValue,
            LoanDate = dtpLoanDate.Value.ToString("yyyy-MM-dd"),
            DueDate = dtpDueDate.Value.ToString("yyyy-MM-dd"),
            Status = "Выдана"
        };
        if (_loan == null)
        {
            var book = _bookRepo.GetById(loan.BookId);
            if (book == null || book.AvailableQuantity <= 0)
            {
                MessageBox.Show("Нет доступных экземпляров книги.");
                return;
            }
            _loanRepo.Add(loan);
            AppEvents.NotifyDataChanged();
            _bookRepo.UpdateQuantity(loan.BookId, -1);
            _logRepo.Log(_currentUser.Login, "CREATE", "Loan", book.Title, $"Выдана книга {book.Title} читателю {cbReader.Text}");
        }
        else
        {
            loan.Id = _loan.Id;
            loan.Status = _loan.Status;
            loan.ReturnDate = _loan.ReturnDate;
            _loanRepo.Update(loan);
            _logRepo.Log(_currentUser.Login, "UPDATE", "Loan", loan.Id.ToString(), "Изменена выдача");
            AppEvents.NotifyDataChanged();
        }
        this.DialogResult = DialogResult.OK;
        this.Close();
    }
}