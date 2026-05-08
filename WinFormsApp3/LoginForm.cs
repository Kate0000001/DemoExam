using bootsShop;

namespace WinFormsApp3
{
    public partial class LoginForm : Form
    {
        private readonly Service service;
        public LoginForm()
        {
            InitializeComponent();
            var data = new Data();
            var work = new sqlWork(data);
            service = new Service(work);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            loginBox.Select();
        }

        private async void submit_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(loginBox.Text) || string.IsNullOrWhiteSpace(pwdBox.Text))
            {
                return;
            }
            if(await service.authUser(loginBox.Text, pwdBox.Text))
            {


                this.Hide();
                mainForm mf = new mainForm(service);
                mf.Show();
            }
        }
    }
}
