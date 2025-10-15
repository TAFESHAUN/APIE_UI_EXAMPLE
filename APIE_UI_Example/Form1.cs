namespace APIE_UI_Example
{
    public partial class Form1 : Form
    {
        List<string> subjects = new List<string> { "Math", "Science", "History", "Art", "Sport" };

        Enrolment enrolment = new Enrolment();
        Student student = new Student(); // Uses default constructor
        Student student2 = new Student(new Enrolment()); // Uses parameterized constructor


        Repo repo = new Repo();

        public Form1()
        {
            InitializeComponent();
            txtName.Text = "Placeholder";
            enrolment.Subjects = subjects;

            //student.Enrolment.Subjects = subjects; FIX this

            subjectBox.DataSource = subjects;

        }

        private void ClickMe_Click(object sender, EventArgs e)
        {
            //MessageBox.Show($"Hello student: {txtName.Text}");
            enrolment.StudentName = txtName.Text;
            //outputTxt.Text = $"S: {txtName.Text}";
            outputTxt.Text = $"S: {enrolment.GetInfo()}";

            MessageBox.Show($"SHOW CONNECTION STRING {repo.conectionString}");
        }

        private void subjectBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            outputTxt.Text = $"Your selection {
                enrolment.GetCurrentClass(
                    subjectBox.SelectedItem.ToString())}";
            //outputTxt.Text = $"You selected: {subjectBox.SelectedItem.ToString()}";
        }
    }
}
