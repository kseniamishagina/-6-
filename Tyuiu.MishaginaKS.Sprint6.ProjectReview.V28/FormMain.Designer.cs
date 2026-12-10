namespace Tyuiu.MishaginaKS.Sprint6.ProjectReview.V28
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            groupBoxCondition = new GroupBox();
            labelTaskText = new Label();
            groupBoxInput = new GroupBox();
            labelL = new Label();
            textBoxL_KEA = new TextBox();
            labelK = new Label();
            textBoxK_KEA = new TextBox();
            labelC = new Label();
            textBoxC_KEA = new TextBox();
            labelN2 = new Label();
            textBoxN2_KEA = new TextBox();
            labelN1 = new Label();
            textBoxN1_KEA = new TextBox();
            groupBoxRes = new GroupBox();
            textBoxResult_KEA = new TextBox();
            labelResult = new Label();
            dataGridViewResult_KEA = new DataGridView();
            buttonDone_KEA = new Button();
            buttonHelp_KEA = new Button();
            groupBoxCondition.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxRes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KEA).BeginInit();
            SuspendLayout();
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(buttonHelp_KEA);
            groupBoxCondition.Controls.Add(labelTaskText);
            groupBoxCondition.Location = new Point(10, 9);
            groupBoxCondition.Margin = new Padding(3, 2, 3, 2);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Padding = new Padding(3, 2, 3, 2);
            groupBoxCondition.Size = new Size(665, 60);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие";
            // 
            // labelTaskText
            // 
            labelTaskText.AutoSize = true;
            labelTaskText.Location = new Point(9, 15);
            labelTaskText.Name = "labelTaskText";
            labelTaskText.Size = new Size(496, 30);
            labelTaskText.TabIndex = 0;
            labelTaskText.Text = "Найти среднее арифметическое всех элементов массива, кроме элементов с номерами\r\nот K до L (нумерация с нуля) включительно в заданной строке R.";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(labelL);
            groupBoxInput.Controls.Add(textBoxL_KEA);
            groupBoxInput.Controls.Add(labelK);
            groupBoxInput.Controls.Add(textBoxK_KEA);
            groupBoxInput.Controls.Add(labelC);
            groupBoxInput.Controls.Add(textBoxC_KEA);
            groupBoxInput.Controls.Add(labelN2);
            groupBoxInput.Controls.Add(textBoxN2_KEA);
            groupBoxInput.Controls.Add(labelN1);
            groupBoxInput.Controls.Add(textBoxN1_KEA);
            groupBoxInput.Location = new Point(10, 74);
            groupBoxInput.Margin = new Padding(3, 2, 3, 2);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Padding = new Padding(3, 2, 3, 2);
            groupBoxInput.Size = new Size(665, 60);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";
            // 
            // labelL
            // 
            labelL.AutoSize = true;
            labelL.Location = new Point(315, 19);
            labelL.Name = "labelL";
            labelL.Size = new Size(13, 15);
            labelL.TabIndex = 8;
            labelL.Text = "l:";
            // 
            // textBoxL_KEA
            // 
            textBoxL_KEA.Location = new Point(315, 34);
            textBoxL_KEA.Margin = new Padding(3, 2, 3, 2);
            textBoxL_KEA.Name = "textBoxL_KEA";
            textBoxL_KEA.Size = new Size(53, 23);
            textBoxL_KEA.TabIndex = 9;
            textBoxL_KEA.Text = "1";
            // 
            // labelK
            // 
            labelK.AutoSize = true;
            labelK.Location = new Point(236, 19);
            labelK.Name = "labelK";
            labelK.Size = new Size(16, 15);
            labelK.TabIndex = 6;
            labelK.Text = "k:";
            // 
            // textBoxK_KEA
            // 
            textBoxK_KEA.Location = new Point(236, 34);
            textBoxK_KEA.Margin = new Padding(3, 2, 3, 2);
            textBoxK_KEA.Name = "textBoxK_KEA";
            textBoxK_KEA.Size = new Size(53, 23);
            textBoxK_KEA.TabIndex = 7;
            textBoxK_KEA.Text = "0";
            // 
            // labelC
            // 
            labelC.AutoSize = true;
            labelC.Location = new Point(158, 19);
            labelC.Name = "labelC";
            labelC.Size = new Size(31, 15);
            labelC.TabIndex = 4;
            labelC.Text = "c(R):";
            // 
            // textBoxC_KEA
            // 
            textBoxC_KEA.Location = new Point(158, 34);
            textBoxC_KEA.Margin = new Padding(3, 2, 3, 2);
            textBoxC_KEA.Name = "textBoxC_KEA";
            textBoxC_KEA.Size = new Size(53, 23);
            textBoxC_KEA.TabIndex = 5;
            textBoxC_KEA.Text = "1";
            // 
            // labelN2
            // 
            labelN2.AutoSize = true;
            labelN2.Location = new Point(79, 19);
            labelN2.Name = "labelN2";
            labelN2.Size = new Size(23, 15);
            labelN2.TabIndex = 2;
            labelN2.Text = "n2:";
            // 
            // textBoxN2_KEA
            // 
            textBoxN2_KEA.Location = new Point(79, 34);
            textBoxN2_KEA.Margin = new Padding(3, 2, 3, 2);
            textBoxN2_KEA.Name = "textBoxN2_KEA";
            textBoxN2_KEA.Size = new Size(53, 23);
            textBoxN2_KEA.TabIndex = 3;
            textBoxN2_KEA.Text = "10";
            // 
            // labelN1
            // 
            labelN1.AutoSize = true;
            labelN1.Location = new Point(9, 19);
            labelN1.Name = "labelN1";
            labelN1.Size = new Size(23, 15);
            labelN1.TabIndex = 0;
            labelN1.Text = "n1:";
            // 
            // textBoxN1_KEA
            // 
            textBoxN1_KEA.Location = new Point(9, 34);
            textBoxN1_KEA.Margin = new Padding(3, 2, 3, 2);
            textBoxN1_KEA.Name = "textBoxN1_KEA";
            textBoxN1_KEA.Size = new Size(53, 23);
            textBoxN1_KEA.TabIndex = 1;
            textBoxN1_KEA.Text = "-10";
            // 
            // groupBoxRes
            // 
            groupBoxRes.Controls.Add(textBoxResult_KEA);
            groupBoxRes.Controls.Add(labelResult);
            groupBoxRes.Controls.Add(dataGridViewResult_KEA);
            groupBoxRes.Location = new Point(10, 138);
            groupBoxRes.Margin = new Padding(3, 2, 3, 2);
            groupBoxRes.Name = "groupBoxRes";
            groupBoxRes.Padding = new Padding(3, 2, 3, 2);
            groupBoxRes.Size = new Size(490, 262);
            groupBoxRes.TabIndex = 2;
            groupBoxRes.TabStop = false;
            groupBoxRes.Text = "Вывод данных";
            // 
            // textBoxResult_KEA
            // 
            textBoxResult_KEA.Location = new Point(88, 223);
            textBoxResult_KEA.Margin = new Padding(3, 2, 3, 2);
            textBoxResult_KEA.Name = "textBoxResult_KEA";
            textBoxResult_KEA.ReadOnly = true;
            textBoxResult_KEA.Size = new Size(132, 23);
            textBoxResult_KEA.TabIndex = 2;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(13, 225);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(63, 15);
            labelResult.TabIndex = 1;
            labelResult.Text = "Результат:";
            // 
            // dataGridViewResult_KEA
            // 
            dataGridViewResult_KEA.AllowUserToAddRows = false;
            dataGridViewResult_KEA.AllowUserToDeleteRows = false;
            dataGridViewResult_KEA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_KEA.Location = new Point(13, 19);
            dataGridViewResult_KEA.Margin = new Padding(3, 2, 3, 2);
            dataGridViewResult_KEA.Name = "dataGridViewResult_KEA";
            dataGridViewResult_KEA.ReadOnly = true;
            dataGridViewResult_KEA.RowHeadersVisible = false;
            dataGridViewResult_KEA.Size = new Size(464, 195);
            dataGridViewResult_KEA.TabIndex = 0;
            // 
            // buttonDone_KEA
            // 
            buttonDone_KEA.BackColor = Color.Green;
            buttonDone_KEA.ForeColor = Color.White;
            buttonDone_KEA.Location = new Point(516, 305);
            buttonDone_KEA.Margin = new Padding(3, 2, 3, 2);
            buttonDone_KEA.Name = "buttonDone_KEA";
            buttonDone_KEA.Size = new Size(149, 94);
            buttonDone_KEA.TabIndex = 3;
            buttonDone_KEA.Text = "Выполнить";
            buttonDone_KEA.UseVisualStyleBackColor = false;
            buttonDone_KEA.Click += buttonDone_KEA_Click;
            // 
            // buttonHelp_KEA
            // 
            buttonHelp_KEA.BackColor = Color.DodgerBlue;
            buttonHelp_KEA.ForeColor = Color.White;
            buttonHelp_KEA.Location = new Point(585, 7);
            buttonHelp_KEA.Margin = new Padding(3, 2, 3, 2);
            buttonHelp_KEA.Name = "buttonHelp_KEA";
            buttonHelp_KEA.Size = new Size(79, 38);
            buttonHelp_KEA.TabIndex = 4;
            buttonHelp_KEA.Text = "Справка";
            buttonHelp_KEA.UseVisualStyleBackColor = false;
            buttonHelp_KEA.Click += buttonHelp_KEA_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(686, 410);
            Controls.Add(buttonDone_KEA);
            Controls.Add(groupBoxRes);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxCondition);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Задание 3 | Вариант 28 | Выполнил: Мишагина К. С. | АСОиУБ-26-1";
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxRes.ResumeLayout(false);
            groupBoxRes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KEA).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxCondition;
        private System.Windows.Forms.Label labelTaskText;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.Label labelN1;
        private System.Windows.Forms.TextBox textBoxN1_KEA;
        private System.Windows.Forms.Label labelN2;
        private System.Windows.Forms.TextBox textBoxN2_KEA;
        private System.Windows.Forms.Label labelC;
        private System.Windows.Forms.TextBox textBoxC_KEA;
        private System.Windows.Forms.Label labelK;
        private System.Windows.Forms.TextBox textBoxK_KEA;
        private System.Windows.Forms.Label labelL;
        private System.Windows.Forms.TextBox textBoxL_KEA;
        private System.Windows.Forms.GroupBox groupBoxRes;
        private System.Windows.Forms.DataGridView dataGridViewResult_KEA;
        private System.Windows.Forms.Label labelResult;
        private System.Windows.Forms.TextBox textBoxResult_KEA;
        private System.Windows.Forms.Button buttonDone_KEA;
        private System.Windows.Forms.Button buttonHelp_KEA;
    }
}