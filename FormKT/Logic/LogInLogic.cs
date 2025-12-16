using System.Data;
using System.Data.SqlClient;

public class LogInLogic
{
    private string _connectionString;
    private Button logInButton = new Button()
    {
        Location = new Point(20, 170),
        Size = new Size(100, 50),
        Text = "Log in",
        BackColor = Color.ForestGreen
    };
    public Button LogInButton => logInButton;
    public LogInLogic(string connectionString)
    {
        _connectionString = connectionString;
        logInButton.Click += LogInClick;
    }
    private void LogInClick(object sender, EventArgs e)
    {
        using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
        {
            sqlConnection.Open();
            string sqlRequest = $@"
            USE finalDB;
            SELECT 1 FROM userData WHERE email = @email AND name = @name";
            MessageBox.Show(
    $"EMAIL: '{LogInControls.Email.Text}'\nNAME: '{LogInControls.Name.Text}'");

            using (SqlCommand sqlCommand = new SqlCommand(sqlRequest, sqlConnection))
            {
                sqlCommand.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = LogInControls.Email.Text;
                sqlCommand.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = LogInControls.Name.Text;

                var result = sqlCommand.ExecuteScalar();

                if (result != null)
                {
                    MessageBox.Show("Вход выполнен успешно!");
                    LogInControls.Name.Clear();
                    LogInControls.Email.Clear();
                }
                else
                {
                    MessageBox.Show($"Неверный email или имя");
                }
            }
        }
    }
}