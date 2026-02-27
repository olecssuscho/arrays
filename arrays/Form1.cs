using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace arrays
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            label1.Text = "Одновимірний масив.\nЧисла вводимо через кому\n.Тільки Цілі";
            label2.Text = "Двовимірний масив.\nЧисла вводимо через кому.\nКількість чисел рівна рядки*колонки\n.Тільки Цілі";
            label3.Text = "Рядки.Тільки цілі числа";
            label4.Text = "Колонки.Тільки цілі числа";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            String data = textBox1.Text;
            String[] data2 = data.Split(',');
            //Використовую List для зручності 
            List<double> data3=new List<double>();
            double r = 1;
            foreach (var item in data2)
            {
                if (double.TryParse(item, out double x))
                {
                    data3.Add(x);
                }
                else
                {
                    MessageBox.Show("Invalid input: " + item);
                }
            }
            // добуток всіх чисел, які більші за 0
            foreach(var x in data3)
            {
                if (x > 0)
                {
                    r *= x;
                }
            }
            Console.WriteLine("Multiply: " + r);
            MessageBox.Show( r.ToString());
            //суму елементів масиву, розташованих до мінімального елементу. 
            double min = double.MaxValue;
            double sum = 0;
            int minindx =0;
            for (int i =0;i< data3.Count; i++)
            {
                if (data3[i] < min)
                {
                    minindx = i;
                    min = data3[i];
                }
                
            }
            for (int i = 0; i < minindx; i++)
            {
             sum+= data3[i];   
            }
            Console.WriteLine("Sum: " + sum);
            MessageBox.Show(sum.ToString());
            //Впорядкувати за зростанням окремо елементи, що стоять на парних 
            //місцях, і елементи, що стоять на непарних місцях. Результати всіх розрахунків
            // і перетворень масиву вивести на консоль.
            
            List<double> pair = new List<double>();
            List<double> unpair = new List<double>();

            // 1. Розподіляємо елементи
            for (int i = 0; i < data3.Count; i++)
            {
                if(i % 2 == 0)
                    pair.Add(data3[i]);
                else
                    unpair.Add(data3[i]);
            }

            // 2. Сортуємо
            pair.Sort();
            unpair.Sort();

            // 3. Збираємо результат назад у масив
            List<double> result = new List<double>(new double[data3.Count]);
            int pIndex = 0;
            int uIndex = 0;
            for (int i = 0; i < data3.Count; i++)
            {
                if (i % 2 == 0)
                    result[i] = pair[pIndex++];
                else
                    result[i] = unpair[uIndex++];
            }

            // 4. Виведення 
            string resultString = string.Join(", ", result);
            Console.WriteLine("Sorted array: " + resultString);
            MessageBox.Show("Result: " + resultString);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }
        //Інформція про числа масиву
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void button2_Click(object sender, EventArgs e)
        {
            int rows = int.Parse(textBox4.Text);
            int cols = int.Parse(textBox3.Text);
            double[,] matrix = new double[rows, cols];
            String data = textBox2.Text;
            String[] data2 = data.Split(',');
            // Перетворюємо всі рядки у числа і один рядок для подальших взаємодій з матрицею
            double[] data3 = data2.Select(double.Parse).ToArray();
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int index = i * cols + j;
                    if (index < data3.Length)
                        matrix[i, j] = data3[index];
                }
            }
            string matrixString = "";// для виведення матриці у вигляді рядків
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    matrixString += matrix[i, j].ToString() + "\t";
                }
                matrixString += "\n"; 
            }
            MessageBox.Show("Matrix "+matrixString);
            MessageBox.Show("Last element"+matrix[rows-1,cols-1].ToString());
            MessageBox.Show("First element"+matrix[0, 0].ToString());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        /// Рядки
     
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        /// Колонки
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
