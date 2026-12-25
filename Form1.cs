namespace OssetianWordGame
{
    public partial class Form1 : System.Windows.Forms.Form
    {
       
        string[] rusWords = { "Хлеб", "Вода", "Вино", "Стол", "Сыр", "Соль", "Нож", "Молоко", "Суп" };
        string[] ossWords = { "Дзул", "Дон", "Сæн", "Фынг", "Цыхт", "Цæх", "Кард", "Æхсыр", "Хъæрхуп" };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < rusWords.Length; i++)
            {
                listViewTheory.Items.Add(new ListViewItem(new string[] { rusWords[i], ossWords[i] }));
            }
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            Form2 gameForm = new Form2();
            gameForm.Show();
            this.Hide();
        }
    }

}

