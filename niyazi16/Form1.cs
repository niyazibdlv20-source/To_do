namespace To_Do
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void add_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Any(c => char.IsDigit(c) || char.IsLetter(c)))
            {
                if (textBox2.Text.Any(c => char.IsLetter(c))){
                    string taskName = textBox1.Text;
                    string taskDescription = textBox2.Text;
                    string taskDate = dateTimePicker1.Value.ToString("dd MM yyyy");
                    dataGridView1.Rows.Add(taskName, taskDescription, taskDate);
                    textBox1.Clear();
                    textBox2.Clear();
                }
                else
                {
                    MessageBox.Show("Zəhmət olmasa düzgün təsvir daxil edin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Zəhmət olmasa bütün sahələri doldurun.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex] is DataGridViewCheckBoxColumn)
            {
                dataGridView1.EndEdit();
                DialogResult d = MessageBox.Show("Tapşırığı tamamladığınızdan əminsiniz? Tapşırıq silinəcək.", "Təsdiqləmə", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (d == DialogResult.Yes)
                {
                    dataGridView1.Rows.RemoveAt(e.RowIndex);
                }
                else
                {
                    bool oldValue = !(bool)dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                    dataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = oldValue;
                }
            }
        }

        private void info_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Xoş gəlmisiniz!\nYeni bir tapşırıq əlavə etmək üçün bütün sahələri doldurun və 'Əlavə et' düyməsinə basın. " +
                "Tapşırığı tamamladıqda, siyahıdan silmək üçün status (check) qutusunu işarələyin. " +
                "Əgər hər hansı bir hissəni redaktə etmək istəyirsinizsə həmin hissəyə klik edin və yazmağa başlayın.\n" +
                "Ümid edirəm faydalı olar.......", "Təlimat", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
