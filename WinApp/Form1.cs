namespace StudentNamespace
{

    public partial class StudentInfoApp : Form
    {
        public StudentInfoApp()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int student_id;
            string firstname = textBox2.Text.Trim();
            string lastname = textBox3.Text.Trim();

            if (!int.TryParse(textBox1.Text, out student_id))
            {
                student_id = 0;
            }


            StudentInfo student = new StudentInfo(
                 student_id,
                 string.IsNullOrWhiteSpace(firstname) ? "No Name" : firstname,
                 string.IsNullOrWhiteSpace(lastname) ? "No Name" : lastname
             );

            listBox1.Items.Add(student.studentId);
            listBox2.Items.Add(student.first_name);
            listBox3.Items.Add(student.last_name);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void StudentInfoApp_Load(object sender, EventArgs e)
        {
            BackColor = Color.Yellow;
        }
    }
}
