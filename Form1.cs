namespace Amaar
{
    public partial class Form1 : Form
    {
        private int total = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Код оруулна уу.");
                return;
            }

            total++;
            lblTotal.Text = $"Нийт: {total}";

            // Add a row to the ListView
            var item = new ListViewItem(txtCode.Text);
            item.SubItems.Add(txtPhone.Text);
            item.SubItems.Add(nudAge.Value.ToString());
            lvStudents.Items.Add(item);

            // Build the result panel
            rtbResult.Clear();
            Append("ОЮУТНЫ БҮРТГЭЛ\n\n", 16, Color.DarkBlue);
            Line("Код: ", txtCode.Text);
            Line("Утас: ", txtPhone.Text);
            Line("Нас: ", nudAge.Value.ToString());
            Line("Төрсөн өдөр: ", dtpBirth.Value.ToString("yyyy-MM-dd"));
            Line("Сургалт: ", rbDay.Checked ? "Өдрийн" : "-");
        }

        private void Line(string label, string value)
        {
            Append(label, 10, Color.Black, bold: true);
            Append(value + "\n", 10, Color.Green);
        }

        private void Append(string text, float size, Color color, bool bold = true)
        {
            rtbResult.SelectionStart = rtbResult.TextLength;
            rtbResult.SelectionFont = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            rtbResult.SelectionColor = color;
            rtbResult.AppendText(text);
        }

        private void lnkClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            total = 0;
            lblTotal.Text = "Нийт: 0";
            lvStudents.Items.Clear();
            rtbResult.Clear();
        }
        private void picPhoto_Click(object sender, EventArgs e)
{
    using var dlg = new OpenFileDialog
    {
        Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
    };

    
}
    }
    
}