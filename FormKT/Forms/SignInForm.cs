public partial class SignInForm : Form
{
    private InterfaceControls interfaceControls = new InterfaceControls();
    public SignInForm()
    {
        Controls.Add(interfaceControls);
        AddButton();
    }
}