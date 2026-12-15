namespace ExpenseTracker;

public partial class Form1 : Form
{
    private readonly ExpenseRepository _repository = new();
    private Expense? _selectedExpense;

    public Form1()
    {
        InitializeComponent();
        Load += (_, _) => RefreshData();
    }

    private void RefreshData()
    {
        var month = monthPicker.Value;
        var expenses = _repository.GetByMonth(month.Year, month.Month);

        expenseGrid.DataSource = expenses
            .Select(expense => new
            {
                expense.Id,
                Tarih = expense.Date.ToString("dd.MM.yyyy"),
                Tür = expense.Type,
                Kategori = expense.Category,
                Tutar = expense.Amount.ToString("C2"),
                Açıklama = expense.Description
            })
            .ToList();

        var income = expenses
            .Where(expense => expense.Type == "Gelir")
            .Sum(expense => expense.Amount);
        var outcome = expenses
            .Where(expense => expense.Type == "Gider")
            .Sum(expense => expense.Amount);

        incomeLabel.Text = $"Gelir: {income:C2}";
        expenseLabel.Text = $"Gider: {outcome:C2}";
        balanceLabel.Text = $"Bakiye: {income - outcome:C2}";
        ClearForm();
    }

    private void SaveExpense(object? sender, EventArgs e)
    {
        if (!TryReadExpense(out var expense))
        {
            return;
        }

        if (_selectedExpense is null)
        {
            _repository.Add(expense);
        }
        else
        {
            expense.Id = _selectedExpense.Id;
            _repository.Update(expense);
        }

        RefreshData();
    }

    private bool TryReadExpense(out Expense expense)
    {
        expense = new Expense
        {
            Date = datePicker.Value.Date,
            Type = typePicker.Text,
            Category = categoryPicker.Text.Trim(),
            Amount = amountPicker.Value,
            Description = descriptionBox.Text.Trim()
        };

        if (expense.Category.Length == 0)
        {
            MessageBox.Show("Lütfen bir kategori seçin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (expense.Amount <= 0)
        {
            MessageBox.Show("Tutar sıfırdan büyük olmalıdır.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true;
    }

    private void SelectExpense(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        var id = Convert.ToInt32(expenseGrid.Rows[e.RowIndex].Cells["Id"].Value);
        var month = monthPicker.Value;
        _selectedExpense = _repository.GetByMonth(month.Year, month.Month).First(expense => expense.Id == id);

        datePicker.Value = _selectedExpense.Date;
        typePicker.Text = _selectedExpense.Type;
        categoryPicker.Text = _selectedExpense.Category;
        amountPicker.Value = _selectedExpense.Amount;
        descriptionBox.Text = _selectedExpense.Description;
        saveButton.Text = "Güncelle";
    }

    private void DeleteExpense(object? sender, EventArgs e)
    {
        if (_selectedExpense is null)
        {
            MessageBox.Show("Silmek için listeden bir kayıt seçin.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var result = MessageBox.Show(
            "Seçili kayıt silinsin mi?",
            "Onay",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            _repository.Delete(_selectedExpense.Id);
            RefreshData();
        }
    }

    private void ClearForm()
    {
        _selectedExpense = null;
        datePicker.Value = DateTime.Today;
        typePicker.SelectedIndex = 0;
        categoryPicker.SelectedIndex = 0;
        amountPicker.Value = 0;
        descriptionBox.Clear();
        saveButton.Text = "Kaydet";
    }
}
