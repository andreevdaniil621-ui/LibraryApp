using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Services;

namespace LibraryApp.Forms;

public partial class BookEditForm : Form
{
    private readonly User _currentUser;
    private readonly Book _book;
    private readonly BookRepository _bookRepo = new();
    private readonly AuthorRepository _authorRepo = new();
    private readonly GenreRepository _genreRepo = new();
    private readonly PublisherRepository _publisherRepo = new();
    private readonly ActionLogRepository _logRepo = new();

    public BookEditForm(User user, Book book = null)
    {
        _currentUser = user;
        _book = book;
        InitializeComponent();
        LoadData();
        if (book != null) LoadBookData();
    }

    private void LoadData()
    {
        var genres = _genreRepo.GetAll();
        cbGenre.DataSource = genres;
        cbGenre.DisplayMember = "Name";
        cbGenre.ValueMember = "Id";
        cbGenre.SelectedIndex = -1;

        var publishers = _publisherRepo.GetAll();
        cbPublisher.DataSource = publishers;
        cbPublisher.DisplayMember = "Name";
        cbPublisher.ValueMember = "Id";
        cbPublisher.SelectedIndex = -1;

        var authors = _authorRepo.GetAll();
        clbAuthors.DataSource = authors;
        clbAuthors.DisplayMember = "FullName";
        clbAuthors.ValueMember = "Id";
    }

    private void LoadBookData()
    {
        if (_book == null) return;
        txtTitle.Text = _book.Title;
        txtIsbn.Text = _book.Isbn;
        nudYear.Value = _book.YearPublished;
        nudQuantity.Value = _book.Quantity;

        if (_book.GenreId.HasValue) cbGenre.SelectedValue = _book.GenreId.Value;
        if (_book.PublisherId.HasValue) cbPublisher.SelectedValue = _book.PublisherId.Value;

        using var connection = DbConnectionFactory.Create();
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT AuthorId FROM BookAuthors WHERE BookId = $bookId";
        cmd.Parameters.AddWithValue("$bookId", _book.Id);
        using var reader = cmd.ExecuteReader();
        var authorIds = new HashSet<int>();
        while (reader.Read()) authorIds.Add(reader.GetInt32(0));
        for (int i = 0; i < clbAuthors.Items.Count; i++)
        {
            var author = (Author)clbAuthors.Items[i];
            clbAuthors.SetItemChecked(i, authorIds.Contains(author.Id));
        }
    }

    private void BtnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            MessageBox.Show("Введите название книги.");
            return;
        }
        if (string.IsNullOrWhiteSpace(txtIsbn.Text))
        {
            MessageBox.Show("Введите ISBN.");
            return;
        }
        if (_bookRepo.IsbnExists(txtIsbn.Text.Trim(), _book?.Id ?? 0))
        {
            MessageBox.Show("Книга с таким ISBN уже существует.");
            return;
        }

        var selectedAuthorIds = new List<int>();
        for (int i = 0; i < clbAuthors.CheckedItems.Count; i++)
        {
            var author = (Author)clbAuthors.CheckedItems[i];
            selectedAuthorIds.Add(author.Id);
        }
        if (selectedAuthorIds.Count == 0)
        {
            MessageBox.Show("Выберите хотя бы одного автора.");
            return;
        }

        var book = new Book
        {
            Title = txtTitle.Text.Trim(),
            Isbn = txtIsbn.Text.Trim(),
            YearPublished = (int)nudYear.Value,
            Quantity = (int)nudQuantity.Value,
            AvailableQuantity = (int)nudQuantity.Value,
            GenreId = cbGenre.SelectedItem != null ? (int?)cbGenre.SelectedValue : null,
            PublisherId = cbPublisher.SelectedItem != null ? (int?)cbPublisher.SelectedValue : null
        };

        if (_book == null)
        {
            _bookRepo.Add(book, selectedAuthorIds);
            _logRepo.Log(_currentUser.Login, "CREATE", "Book", book.Title, $"Добавлена книга {book.Title}");
        }
        else
        {
            book.Id = _book.Id;
            book.AvailableQuantity = _book.AvailableQuantity;
            _bookRepo.Update(book, selectedAuthorIds);
            _logRepo.Log(_currentUser.Login, "UPDATE", "Book", book.Title, $"Изменена книга {book.Title}");
        }
        DialogResult = DialogResult.OK;
        Close();
    }
}