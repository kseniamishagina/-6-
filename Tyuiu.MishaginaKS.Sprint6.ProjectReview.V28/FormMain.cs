using System;
using System.Windows.Forms;
using Tyuiu.MishaginaKS.Sprint6.ProjectReview.V28.Lib;

namespace Tyuiu.MishaginaKS.Sprint6.ProjectReview.V28;

public partial class FormMain : Form
{
    private int[,] currentMatrix;

    public FormMain()
    {
        InitializeComponent();
        // Привязываем генерацию таблицы к событию загрузки формы
        this.Load += FormMain_Load;
    }

    private void FormMain_Load(object sender, EventArgs e)
    {
        GenerateAndDisplayMatrix();
    }

    // Метод для генерации и вывода таблицы
    private void GenerateAndDisplayMatrix()
    {
        try
        {
            int n1 = Convert.ToInt32(textBoxN1_KEA.Text);
            int n2 = Convert.ToInt32(textBoxN2_KEA.Text);

            int rows = 5;
            int cols = 5;
            currentMatrix = new int[rows, cols];
            Random rnd = new Random();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    int num = rnd.Next(n1, n2 + 1);

                    // ЧЕРЕДОВАНИЕ В СТОЛБЦАХ: 
                    // Если сумма индексов строки и столбца четная, делаем число четным
                    bool needEven = ((i + j) % 2 == 0);

                    if (needEven && num % 2 != 0)
                    {
                        num = (num + 1 <= n2) ? num + 1 : num - 1;
                    }
                    else if (!needEven && num % 2 == 0)
                    {
                        num = (num + 1 <= n2) ? num + 1 : num - 1;
                    }

                    currentMatrix[i, j] = num;
                }
            }

            dataGridViewResult_KEA.Columns.Clear();
            dataGridViewResult_KEA.Rows.Clear();

            for (int j = 0; j < cols; j++) dataGridViewResult_KEA.Columns.Add("", "");

            for (int i = 0; i < rows; i++)
            {
                dataGridViewResult_KEA.Rows.Add();
                for (int j = 0; j < cols; j++)
                {
                    dataGridViewResult_KEA.Rows[i].Cells[j].Value = currentMatrix[i, j];
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonDone_KEA_Click(object sender, EventArgs e)
    {
        DataService ds = new DataService();
        try
        {
            // Перегенерируем, если пользователь поменял n1 и n2
            GenerateAndDisplayMatrix();

            int n1 = Convert.ToInt32(textBoxN1_KEA.Text);
            int n2 = Convert.ToInt32(textBoxN2_KEA.Text);
            int c = Convert.ToInt32(textBoxC_KEA.Text); // Строка R
            int k = Convert.ToInt32(textBoxK_KEA.Text);
            int l = Convert.ToInt32(textBoxL_KEA.Text);

            double result = ds.GetMatrix(currentMatrix, n1, n2, c, k, l);
            textBoxResult_KEA.Text = Convert.ToString(result);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonHelp_KEA_Click(object sender, EventArgs e)
    {
        {
            MessageBox.Show("Итоговый проект (Вариант 28) выполнила студентка группы АСОиУб-26-1 Мишагина К. С.", "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
    


