namespace Amaar
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtCode, txtPhone;
        private CheckBox chkScholarship;
        private RadioButton rbDay;
        private CheckedListBox clbSubjects;
        private NumericUpDown nudAge;
        private DateTimePicker dtpBirth;
        private Button btnRegister;
        private Label lblTotal;
        private LinkLabel lnkClear;
        private ListBox lstLanguages;
        private ListView lvStudents;
        private TreeView tvFaculty;
        private RichTextBox rtbResult;
        private StatusStrip statusStrip1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtCode = new TextBox { Location = new Point(10, 25), Size = new Size(135, 23), Text = "M.SW23D044" };

            lblTotal = new Label { Location = new Point(248, 28), AutoSize = true, Text = "Нийт: 0" };

            lnkClear = new LinkLabel { Location = new Point(542, 28), AutoSize = true, Text = "Цэвэрлэх" };
            lnkClear.LinkClicked += lnkClear_LinkClicked;

            chkScholarship = new CheckBox { Location = new Point(10, 65), AutoSize = true, Text = "Тэтгэлэгтэй", Checked = true };

            rbDay = new RadioButton { Location = new Point(10, 113), AutoSize = true, Text = "Өдрийн сургалт", Checked = true };

            clbSubjects = new CheckedListBox
            {
                Location = new Point(10, 168),
                Size = new Size(162, 124),
                CheckOnClick = true
            };
            clbSubjects.Items.AddRange(new object[] { "Програмчлал", "Өгөгдлийн бүтэц", "Алгоритм", "Өгөгдлийн сан", "Сүлжээ" });
            clbSubjects.SetItemChecked(2, true);

            nudAge = new NumericUpDown { Location = new Point(10, 348), Size = new Size(160, 23), Minimum = 15, Maximum = 99, Value = 21 };

            txtPhone = new TextBox { Location = new Point(10, 426), Size = new Size(135, 23), Text = "80197484" };

            dtpBirth = new DateTimePicker
            {
                Location = new Point(10, 454),
                Size = new Size(190, 23),
                Format = DateTimePickerFormat.Short,
                ShowUpDown = false,
                Value = new DateTime(2006, 1, 23)
            };

            btnRegister = new Button
            {
                Location = new Point(23, 600),
                Size = new Size(100, 40),
                Text = "Нэмэх",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.DodgerBlue
            };
            btnRegister.Click += btnRegister_Click;

            lstLanguages = new ListBox { Location = new Point(210, 85), Size = new Size(160, 125) };
            lstLanguages.Items.AddRange(new object[] { "Монгол", "Англи", "Орос", "Хятад", "Япон", "Солонгос" });
            lstLanguages.SelectedIndex = 1;

            lvStudents = new ListView
            {
                Location = new Point(433, 76),
                Size = new Size(266, 130),
                View = View.Details,
                FullRowSelect = true,
                BorderStyle = BorderStyle.FixedSingle
            };
            lvStudents.Columns.Add("Овог нэр", 80);
            lvStudents.Columns.Add("Утас", 80);
            lvStudents.Columns.Add("Нас", 80);



            tvFaculty = new TreeView
            {
                Location = new Point(457, 250),
                Size = new Size(242, 153),
                ShowLines = true
            };
            var it = new TreeNode("Мэдээллийн технологи");
            it.Nodes.Add("Программ хангамж");
            var cs = new TreeNode("Компьютерын ухаан");
            cs.Nodes.Add(it);
            var nat = new TreeNode("Байгалийн ухаан");
            nat.Nodes.Add("Математик");
            nat.Nodes.Add("Физик");
            tvFaculty.Nodes.AddRange(new[] { cs, nat });
            tvFaculty.ExpandAll();

            rtbResult = new RichTextBox
            {
                Location = new Point(211, 488),
                Size = new Size(460, 232),
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            statusStrip1 = new StatusStrip();

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(711, 745);
            Text = "Оюутны Бүртгэлийн Програм";
            Controls.AddRange(new Control[] {
                txtCode, lblTotal, lnkClear, chkScholarship, rbDay, clbSubjects, nudAge,
                txtPhone, dtpBirth, btnRegister, lstLanguages, lvStudents,
                tvFaculty, rtbResult, statusStrip1
            });
        }
    }
}