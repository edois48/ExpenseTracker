# ExpenseTracker

Windows Forms ile geliştirilmiş kişisel gelir ve gider takip uygulaması.

## Özellikler

- Gelir ve gider kaydı ekleme
- Kayıt güncelleme ve silme
- Ay bazlı listeleme
- Kategoriye göre işlemler
- Toplam gelir, gider ve bakiye görünümü
- SQLite yerel veritabanı

## Çalıştırma

Windows üzerinde:

```powershell
dotnet run --project src/ExpenseTracker/ExpenseTracker.csproj
```

Veritabanı Windows yerel uygulama verileri klasöründe `ExpenseTracker/expenses.db` olarak saklanır.
