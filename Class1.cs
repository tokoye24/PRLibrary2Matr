
using Microsoft.Win32;
using System.IO;
using System.Net.Http.Headers;
using System.Security.Cryptography.X509Certificates;

namespace LibMatr
{
    public static class FileClass
    {
        /// <summary>
        /// Запись текущей матрицы в файл
        /// </summary>
        /// <param name="matr">Текущая матрица</param>
        public static void Save(int[,] matr)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.DefaultExt = ".txt";
            save.Filter = "Все файлы(*.*) | *.*";
            save.Title = "Сохранение матрицы";
            if (save.ShowDialog() == true)
            {
                StreamWriter savefile = new StreamWriter(save.FileName);
                savefile.WriteLine(matr.GetLength(0));
                savefile.WriteLine(matr.GetLength(1));
                for (int i = 0; i < matr.GetLength(0); i++)
                {
                    for (int j = 0; j < matr.GetLength(1); j++)
                    {
                        savefile.WriteLine(matr[i, j]);
                    }
                }
                savefile.Close();
            }
        }
        /// <summary>
        /// Чтение матрицы из файла
        /// </summary>
        /// <param name="matr">Пустая матрица, заполняемая данными из файла</param>
        public static void Open(ref int[,] matr)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.DefaultExt = ".txt";
            open.Filter = "Все файлы | *.*";
            open.Title = "Чтение матрицы из файла";
            if (open.ShowDialog() == true)
            {
                StreamReader openfile = new StreamReader(open.FileName);
                int lenrow, lencol;
                lenrow = Convert.ToInt32(openfile.ReadLine());
                lencol = Convert.ToInt32(openfile.ReadLine());
                matr = new int [lenrow, lencol];
                for (int i = 0; i < matr.GetLength(0); i++)
                {
                    for (int j = 0;j < matr.GetLength(1); j++)
                    {
                        matr[i,j] = Convert.ToInt32(openfile.ReadLine());
                    }
                }
                openfile.Close();
            }
        }
    }

}
namespace LibMatr_12
{
    public static class CountClass 
    {
        /// <summary>
        /// Функция заполняющая матрицу случайными значенями в случайном диапозоне
        /// </summary>
        /// <param name="matr">Исходная матрица</param>
        /// <param name="Diap">Диапозон значений</param>
        /// <param name="LenRow">Кол-во строк</param>
        /// <param name="LenCol">Кол-во столбцов</param>
        public static void Fill(ref int[,] matr, int Diap, int LenRow, int LenCol)
        {
            Random rand = new Random();
            matr = new int[LenRow, LenCol];
            for (int i = 0; i < LenRow; i++)
            {
                for (int j = 0; j < LenCol; j++)
                {
                    matr[i, j] = rand.Next(0, Diap);
                }
            }
        }
        /// <summary>
        /// Функция, находящая минимальный элемент среди максимальных элементов столбцов
        /// </summary>
        /// <param name="matr">Исходная заполненная матрица</param>
        /// <returns></returns>
        public static int SearchInMatr(int[,] matr)
        {
            int[] mas = new int[matr.GetLength(1)];
            int maxelem = 0;
            for (int j = 0; j < matr.GetLength(1); j++)
            {

                for (int i = 0; i < matr.GetLength(0); i++)
                {
                    if (matr[i, j] > maxelem) maxelem = matr[i, j];
                }
                mas[j] = maxelem;
                maxelem = 0;
            }
            int minelem = 101;
            for (int i = 0; i < mas.Length; i++)
            {
                if (mas[i] < minelem) minelem = mas[i];
            }
            return minelem;
        }
    }
}
