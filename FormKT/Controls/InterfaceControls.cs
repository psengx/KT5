public static class Interface
{
    private static Label title = new Label()
    {
        Location = new Point(20, 20),
        AutoSize = true,
        Text = "Добро пожаловать!",
        Font = new Font("Consolas", 20)
    };
    private static Label enterName = new Label()
    {
        Location = new Point(20, 60),
        AutoSize = true,
        Text = "Введите имя"
    };
    private static Label enterEmail = new Label()
    {
        Location = new Point(20, 110),
        AutoSize = true,
        Text = "Введите email"  
    };
    public static Control[] interfaceControls() {
        return [title, enterName, enterEmail];
    }
}