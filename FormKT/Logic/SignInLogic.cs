using System.Data.SqlClient;
using System.Configuration;
public partial class SignInForm : Form
{
    private string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    private Button signInButton = new Button()
    {
        Location = new Point(20, 170),
        Size = new Size(100, 50),
        Text = "Sign in",
        BackColor = Color.ForestGreen
    };

    private void AddButton()
    {
        signInButton.Click += SignInClick;
        Controls.Add(signInButton);
    }

    private void SignInClick(object sender, EventArgs e)
    {
        using (SqlConnection sqlConnection = new SqlConnection(connectionString))
        {
            sqlConnection.Open();
            string sqlRequest = @"
            USE finalDB;
            INSERT INTO userData (name, email)
            VALUES (@name, @email);";
            using (SqlCommand sqlCommand = new SqlCommand(sqlRequest, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@name", interfaceControls.Name.Text);
                sqlCommand.Parameters.AddWithValue("@email", interfaceControls.Email.Text);

                int rowsAffected = sqlCommand.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Регистрация выполнена успешно!");
                    interfaceControls.Name.Clear();
                    interfaceControls.Email.Clear();
                }
            }
        }
    }
}