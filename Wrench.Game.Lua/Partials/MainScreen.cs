namespace Zomboid.Lua;

public partial class MainScreen
{
    /// <summary>Gets a label stored on the screen under a custom field name.</summary>
    public ISLabel? GetLabel(string name) => Get<ISLabel?>(name);

    /// <summary>Stores a label on the screen so subsequent menu builds can find it.</summary>
    public void SetLabel(string name, ISLabel label) => Set(name, label);
}
