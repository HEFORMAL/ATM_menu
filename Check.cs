using System;
using System.Windows.Forms;

namespace Laba4WindowsForms
{
    class Check
    {
       
        public static int number(string word)
        {
            if (int.TryParse(word, out int number))
            {
                if (number > 0)
                {
                    return number; 
                }
                else if (number == 0)
                {
                    MessageBox.Show("Ошибка: Вы ввели 0, введите положительное число!");
                }
                else
                {
                    MessageBox.Show("Ошибка: Отрицательное число не допускается!");
                }
            }
            else
            {
                MessageBox.Show("Ошибка: Не удалось распознать число, введите цифры!");
            }


            return 0; 
        }
    }
}