using System.Drawing.Text;
using System.Globalization;

namespace zad2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (open.ShowDialog() != DialogResult.OK)
                return;

            txtPath.Text = open.FileName;
            lstResult.Items.Clear();

            Queue<Gets> young = new Queue<Gets>();
            Queue<Gets> old = new Queue<Gets>();

            string[] lines = File.ReadAllLines(open.FileName);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];

                if (line == "")
                    return;

                Gets ge;
                string error;

                if (TryParse(line, out ge, out error))
                {
                    if (ge.Age < 30)
                        young.Enqueue(ge);
                    else
                        old.Enqueue(ge);
                }
                else
                {
                    lstResult.Items.Add("Строка " + (i + 1) + "; " + error);
                }
            }
            lstResult.Items.Add("  Младше 30  ");
            PrintQueue(young);

            lstResult.Items.Add("  Старше 30  ");
            PrintQueue(old);

        }
        private void PrintQueue(Queue<Gets> queue)
        {
            if (queue.Count == 0)
            {
                lstResult.Items.Add("Нет данных");
                return;
            }
            while (queue.Count > 0)
            {
                lstResult.Items.Add(queue.Dequeue().ToString());
            }
        }
        private bool TryParse(string line, out Gets ge, out string error)
        {
            ge = new Gets();
            error = "";
            string[] parts = line.Split(';').Select(x => x.Trim()).ToArray();

            if (parts.Length != 6)
            {
                error = "Неверный формат";
                return false;
            }
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i] == "")
                {
                    error = "Пустое поле";
                    return false;
                }
            }
            int age;
            if (!int.TryParse(parts[4], out age))
            {
                error = "Неверный возраст";
                return false;
            }
            double salary;
            if (!double.TryParse(parts[5], out salary))
            {
                error = "Неверная зарплата";
                return false;
            }
            if (parts[3] != "М" && parts[3] != "Ж" && (parts[3] != "м" && parts[3] != "ж"))
            {
                error = "Неверный пол";
                return false;
            }
            ge.Surname = parts[0];
            ge.Name = parts[1];
            ge.Otchecstvo = parts[2];
            ge.Gender = parts[3];
            ge.Age = age;
            ge.Salary = salary;
            return true;
        }
    }
}


