using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public partial class LogInForm : Form
{
    private string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    private Button logInButton = new Button()
    {
        Location = new Point(20, 170),
        Size = new Size(100, 50),
        Text = "Log in",
        BackColor = Color.ForestGreen,

    };
    public void AddButton()
    {
        logInButton.Click += LogInClick;
        Controls.Add(logInButton);
    }
    private void LogInClick(object sender, EventArgs e)
    {
        using (SqlConnection sqlConnection = new SqlConnection(connectionString))
        {
            sqlConnection.Open();
            string sqlRequest = $@"
            USE finalDB;
            SELECT 1 FROM userData WHERE email = @email AND name = @name";
            MessageBox.Show($"EMAIL: '{interfaceControls.Email.Text}'\nNAME: '{interfaceControls.Name.Text}'");

            using (SqlCommand sqlCommand = new SqlCommand(sqlRequest, sqlConnection))
            {
                sqlCommand.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = interfaceControls.Email.Text;
                sqlCommand.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = interfaceControls.Name.Text;

                var result = sqlCommand.ExecuteScalar();

                if (result != null)
                {
                    MessageBox.Show("Вход выполнен успешно!");
                    interfaceControls.Name.Clear();
                    interfaceControls.Email.Clear();
                }
                else
                {
                    MessageBox.Show($"Неверный email или имя");
                }
            }
        }
    }
}