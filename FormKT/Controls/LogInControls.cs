public static class LogInControls
{
    private static TextBox name = new TextBox()
    {
        Location = new Point(20, 80),
        Size = new Size(200, 50),
    };
    public static TextBox Name { get { return name; } }
    private static TextBox email = new TextBox()
    {
        Location = new Point(20, 130),
        Size = new Size(200, 50),
    };
    public static TextBox Email { get { return email; } }
    public static Control[] logInControls()
    {
        return [name, email];
    }
}