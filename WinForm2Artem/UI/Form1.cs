using WinForm2Artem.Core;
using WinForm2Artem.Infastructure;
using WinForm2Artem.UI;
using WinForm2Artem.UseCase;

namespace WinForm2Artem
{
    public partial class Form1 : Form
    {

        public List<Person> people { get; set; }
        public Person person { get; set; }
        public IRepository repository { get; set; }
        public AddPersonUseCase AddPersonUseCase { get; set; }
        public DeletePersonUseCase DeletePersonUseCase { get; set; }
        public GetAllPersonUseCase GetAllPersonUseCase { get; set; }
        public Form1()
        {
            InitializeComponent();
            people = new List<Person>();
            person = new Person();
            if (radiobtnDB.Checked && radiobtnDB.Text == "DBRepository")
            {
                repository = new DBRepository();
                AddPersonUseCase = new AddPersonUseCase(new DBRepository());
                DeletePersonUseCase = new DeletePersonUseCase(new DBRepository());
                GetAllPersonUseCase = new GetAllPersonUseCase(new DBRepository());

            }
            else
            {
                repository = new FileRepository();
                AddPersonUseCase = new AddPersonUseCase(new FileRepository());
                DeletePersonUseCase = new DeletePersonUseCase(new FileRepository());
                GetAllPersonUseCase = new GetAllPersonUseCase(new FileRepository());
            }
        }
        private void radiobtnDB_CheckedChanged(object sender, EventArgs e)
        {
            repository = new DBRepository();
            AddPersonUseCase = new AddPersonUseCase(new DBRepository());
            DeletePersonUseCase = new DeletePersonUseCase(new DBRepository());
            GetAllPersonUseCase = new GetAllPersonUseCase(new DBRepository());
        }
        private void radioBtnFile_CheckedChanged(object sender, EventArgs e)
        {
            repository = new FileRepository();
            AddPersonUseCase = new AddPersonUseCase(new FileRepository());
            DeletePersonUseCase = new DeletePersonUseCase(new FileRepository());
            GetAllPersonUseCase = new GetAllPersonUseCase(new FileRepository());
        }
        private void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile(textBox3.Text);
        }
        private async void btnLoad_Click(object sender, EventArgs e) // загрузить
        {

            dataGridView1.DataSource = null;
            dataGridView1.DataSource =await GetAllPersonUseCase.Handler();
        }
        private async void btnAdd_Click(object sender, EventArgs e) // добавить
        {
            person = new Person()
            {
                Id = people.Count + 1,
                Name = textBox1.Text,
                Age = textBox2.TextLength,
                Photo = textBox3.Text
            };
            await AddPersonUseCase.Handle(person);
            dataGridView1.DataSource = null; // —брасываем текущий источник данных
            dataGridView1.DataSource = await GetAllPersonUseCase.Handler();

        }
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null; // —брасываем текущий источник данных
            int chislo = Convert.ToInt32(textBox4.Text);

            await DeletePersonUseCase.Handle(chislo);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource =await GetAllPersonUseCase.Handler();

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            var product = (Person)dataGridView1.Rows[e.RowIndex].DataBoundItem;
            try
            {
                pictureBox1.Image = Image.FromFile(product.Photo);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ќшибка загрузки изображени€: {ex.Message}");
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

    }
}
