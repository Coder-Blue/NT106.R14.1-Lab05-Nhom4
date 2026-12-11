using NT106.R14._1_Lab05_Nhom4.Bai01;
using NT106.R14._1_Lab05_Nhom4.Bai02;
using NT106.R14._1_Lab05_Nhom4.Bai04;
using NT106.R14._1_Lab05_Nhom4.Bai05;

namespace NT106.R14._1_Lab05_Nhom4;

public partial class NavigationMenu : Form
{
    private Bai01Form? bai01Form = null;
    private Bai02Form? bai02Form = null;
    private Bai04Form? bai04Form = null;
    private Bai05Form? bai05Form = null;

    public NavigationMenu()
    {
        InitializeComponent();
    }

    private void btnBai01_Click(object sender, EventArgs e)
    {
        if (bai01Form == null || bai01Form.IsDisposed)
        {
            bai01Form = new Bai01Form();
            bai01Form.FormClosed += Bai01Form_FormClosed;
            bai01Form.Show(this);
        }
        else
        {
            bai01Form.Activate();
        }
    }

    private void Bai01Form_FormClosed(object? sender, FormClosedEventArgs e)
    {
        bai01Form = null;
    }

    private void btnBai02_Click(object sender, EventArgs e)
    {
        if (bai02Form == null || bai02Form.IsDisposed)
        {
            bai02Form = new Bai02Form();
            bai02Form.FormClosed += Bai02Form_FormClosed;
            bai02Form.Show(this);
        }
        else
        {
            bai02Form.Activate();
        }
    }

    private void Bai02Form_FormClosed(object? sender, FormClosedEventArgs e)
    {
        bai02Form = null;
    }

    private void btnBai04_Click(object sender, EventArgs e)
    {
        if (bai04Form == null || bai04Form.IsDisposed)
        {
            bai04Form = new Bai04Form();
            bai04Form.FormClosed += Bai04Form_FormClosed;
            bai04Form.Show(this);
        }
        else
        {
            bai04Form.Activate();
        }
    }

    private void Bai04Form_FormClosed(object? sender, FormClosedEventArgs e)
    {
        bai04Form = null;
    }

    private void btnBai05_Click(object sender, EventArgs e)
    {
        if (bai05Form == null || bai05Form.IsDisposed)
        {
            bai05Form = new Bai05Form();
            bai05Form.FormClosed += Bai05Form_FormClosed;
            bai05Form.Show(this);
        }
        else
        {
            bai05Form.Activate();
        }
    }

    private void Bai05Form_FormClosed(object? sender, FormClosedEventArgs e)
    {
        bai05Form = null;
    }
}
