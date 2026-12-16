namespace Maison;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var appIcon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        try
        {
            var db = new Database(); db.Initialize();
            while (true)
            {
                using var login = new LoginForm(db);
                if (appIcon != null) login.Icon = appIcon;
                if (login.ShowDialog() != DialogResult.OK || login.User is null) break;
                using var main = new MainForm(db,login.User);
                if (appIcon != null) main.Icon = appIcon;
                main.ShowDialog();
                if(!main.LogoutRequested) break;
            }
        }
        catch(Exception ex) { MessageBox.Show(ex.Message,"Maison startup error",MessageBoxButtons.OK,MessageBoxIcon.Error); }
    }
}
