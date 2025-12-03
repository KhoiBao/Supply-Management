
namespace SupplyManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            ContentPanel.Controls.Clear();
            ListSP listSP = new ListSP();
            listSP.Dock = DockStyle.Fill;
            ContentPanel.Controls.Add(listSP);
        }

        private void btnSP_Click_1(object sender, EventArgs e)
        {
            ContentPanel.Controls.Clear();
            ListSP listSP = new ListSP();
            listSP.Dock = DockStyle.Fill;
            ContentPanel.Controls.Add(listSP);
        }
    }
}
