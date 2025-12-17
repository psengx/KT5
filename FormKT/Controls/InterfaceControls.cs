public class InterfaceControls : UserControl
{
    private Label title;
    
    private Label enterName;
    private TextBox name;
    public TextBox Name { get => name; }

    private Label enterEmail;
    private TextBox email;
    public TextBox Email { get => email; }

    public InterfaceControls()
    {
        InitializeControls();
    }
    private void InitializeControls()
    {
        AutoSize = true;

        title = new Label()
        {
            Location = new Point(20, 20),
            AutoSize = true,
            Text = "Добро пожаловать!",
            Font = new Font("Consolas", 20)
        };
        enterName = new Label()
        {
            Location = new Point(20, 60),
            AutoSize = true,
            Text = "Введите имя"
        };
        name = new TextBox()
        {
            Location = new Point(20, 80),
            Size = new Size(200, 50),
        };
        enterEmail = new Label()
        {
            Location = new Point(20, 110),
            AutoSize = true,
            Text = "Введите email"
        };
        email = new TextBox()
        {
            Location = new Point(20, 130),
            Size = new Size(200, 50),
        };
        Controls.AddRange(title, enterEmail, enterName, name, email);
    }
}