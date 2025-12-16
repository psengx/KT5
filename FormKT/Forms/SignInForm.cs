using System.Configuration;

public partial class SignInForm : Form
{
    private string connectionString = ConfigurationManager.ConnectionStrings["MyConnectionString"].ConnectionString;
    private SignInLogic signIn;
    public SignInForm()
    {
        signIn = new SignInLogic(connectionString);
        Controls.AddRange(Interface.interfaceControls());
        Controls.AddRange(SignInControls.signInControls());
        Controls.Add(signIn.SignInButton);
    }
}