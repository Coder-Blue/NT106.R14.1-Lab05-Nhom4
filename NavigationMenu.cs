using NT106.R14._1_Lab05_Nhom4.Bai01;
using NT106.R14._1_Lab05_Nhom4.Bai02;

namespace NT106.R14._1_Lab05_Nhom4;

public partial class NavigationMenu : Form
{
    private Bai01Form? bai01Form;
    private Bai02Form? bai02Form;

    public NavigationMenu() => InitializeComponent();

    private void btnBai01_Click(object sender, EventArgs e)
    {
        if (bai01Form is null || bai01Form.IsDisposed)
        {
            bai01Form = new Bai01Form();
            bai01Form.FormClosed += (_, _) => bai01Form = null;
            bai01Form.Show(this);
            return;
        }

        bai01Form.Activate();
    }

    private void btnBai02_Click(object sender, EventArgs e)
    {
        if (bai02Form is null || bai02Form.IsDisposed)
        {
            bai02Form = new Bai02Form();
            bai02Form.FormClosed += (_, _) => bai02Form = null;
            bai02Form.Show(this);
            return;
        }

        bai02Form.Activate();
    }
}
