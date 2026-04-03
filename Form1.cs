using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace pr14_3_5_Shitov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Load();
        }
        private Queue<int> queue = new Queue<int>();
        private List<Person> people = new List<Person>();
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                label2.Text = "Размерность очереди";
                listBox1.Items.Clear();
                label3.Text = "Верхний элемент очереди";
                Queue<int> queue = new Queue<int>();
                int count = Convert.ToInt32(textBox1.Text);
                if (count <= 0)
                {
                    MessageBox.Show("Число n не может быть меньше или равно 0");
                }
                else
                {
                    for (int i = 1; i <= count; i++)
                    {
                        queue.Enqueue(i);
                        listBox1.Items.Add($"{i} добавлено в очередь");
                    }
                }
                label2.Text += $" {queue.Count}";
                label3.Text += $" {queue.Peek()}";
            }
            catch(Exception)
            {
                Console.WriteLine("Неверный формат данных");
            }
        }

        private void Load()
        {
            string[] lines = File.ReadAllLines("info.txt");
            foreach (string line in lines)
            {
                string[] parts = line.Split(' ');
                //Person peop = new Person(parts[0], parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]));
                Person p = new Person();
                p.SetSurname(parts[0]);
                p.SetName(parts[1]);
                p.SetOtchestvo(parts[2]);
                p.SetAge(int.Parse(parts[3]));
                p.SetVes(int.Parse(parts[4]));
                people.Add(p);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            foreach (var p in people)
            {
                if (p.Age < 40)
                {
                    listBox2.Items.Add($"{p.Surname} {p.Name} {p.Otchestvo}, {p.Age} лет, {p.Ves} кг");
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            foreach (var p in people)
            {
                listBox2.Items.Add($"{p.Surname} {p.Name} {p.Otchestvo}, {p.Age} лет, {p.Ves} кг");
            }
        }
    }
}
