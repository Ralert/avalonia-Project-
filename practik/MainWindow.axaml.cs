using System.Data;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Npgsql;

namespace practik;

public partial class MainWindow : Window
{
    private string connectionString = "Server=localhost;Port=5432;Database=marafone_zankevich;User Id=postgres;Password=0000;";
    
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            using (NpgsqlConnection sqlConnection = new NpgsqlConnection(connectionString))
            {
                sqlConnection.Open();
                using (NpgsqlCommand command = new NpgsqlCommand())
                {
                    command.Connection = sqlConnection;
                    command.CommandType = CommandType.Text;
                    command.CommandText = "SELECT * FROM country";

                    using (NpgsqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            DataTable datatable = new DataTable();
                            datatable.Load(reader);
                            DataGrid1.ItemsSource = datatable.DefaultView;
                            DataGrid1.InvalidateVisual();
                            TextBlock1.Text = $"Данные успешно загружены. Записей: {datatable.Rows.Count}";
                            TextBlockInfo.Text = $"Столбов в вашей базе данных: {datatable.Columns.Count}";
                        }
                        else
                        {
                            TextBlock1.Text = "Ошибка: Нет данных";
                        }
                    }
                }
            }
        }
        catch (NpgsqlException ex)
        {
            TextBlock1.Text = "Ошибка в подключении к БД";
        }

    }

    private void Button_OnClickNewWindow(object? sender, RoutedEventArgs e)
    {
        var newWindow = new NewWindow();
        newWindow.Show();
    }
}