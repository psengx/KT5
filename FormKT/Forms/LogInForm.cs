public partial class LogInForm : Form
{
    private InterfaceControls interfaceControls = new InterfaceControls();
    public LogInForm()
    {
        Controls.Add(interfaceControls);
        AddButton();
    }
}