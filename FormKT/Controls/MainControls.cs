namespace FormKT;
public partial class Form1 : Form
{
    private LogInForm logInForm = new LogInForm();
    private SignInForm signInForm = new SignInForm();
    private Button logInButton = new Button();
    private Button signInButton = new Button();
    private void MainControls()
    {
        logInButton = new Button()
        {
            Location = new Point(20, 20),
            Size = new Size(200, 100),
            Text = "Log in",
            BackColor = Color.SkyBlue  
        };
        logInButton.Click += (s, e) =>
        {
            logInForm.ShowDialog();  
        };

        signInButton = new Button()
        {
            Location = new Point(20, 140),
            Size = new Size(200, 100),
            Text = "Sign in",
            BackColor = Color.LimeGreen  
        };
        signInButton.Click += (s, e) =>
        {
            signInForm.ShowDialog();  
        };

        Controls.AddRange([logInButton, signInButton]);
    }
}