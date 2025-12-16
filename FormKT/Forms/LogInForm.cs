using System.Configuration;

public partial class LogInForm : Form
{
    private string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    private LogInLogic logIn;
    public LogInForm()
    {
        logIn = new LogInLogic(connectionString);
        Controls.AddRange(Interface.interfaceControls());
        Controls.AddRange(LogInControls.logInControls());
        Controls.Add(logIn.LogInButton);
    }
}