using System.Data.SqlClient;
using System.Data;
using System.Configuration;
using FormKT;
public class SignInLogic
{
    private string _connectionString;
    private Button signInButton = new Button()
    {
        Location = new Point(20, 170),
        Size = new Size(100, 50),
        Text = "Sign in",
        BackColor = Color.ForestGreen
    };
    public Button SignInButton => signInButton;
    public SignInLogic(string connectionString)
    {
        _connectionString = connectionString;
        signInButton.Click += SignInClick;
    }
    private void SignInClick(object sender, EventArgs e)
    {
        using (SqlConnection sqlConnection = new SqlConnection(_connectionString))
        {
            sqlConnection.Open();
            string sqlRequest = @"
            USE finalDB;
            INSERT INTO userData (name, email)
            VALUES (@name, @email);";
            using (SqlCommand sqlCommand = new SqlCommand(sqlRequest, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@name", SignInControls.Name.Text);
                sqlCommand.Parameters.AddWithValue("@email", SignInControls.Email.Text);

                int rowsAffected = sqlCommand.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Регистрация выполнена успешно!");
                    SignInControls.Name.Clear();
                    SignInControls.Email.Clear();
                }
            }
        }
    }
}