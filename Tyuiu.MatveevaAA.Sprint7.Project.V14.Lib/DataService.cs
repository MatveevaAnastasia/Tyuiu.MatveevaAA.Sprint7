using System.Runtime.CompilerServices;

namespace Tyuiu.MatveevaAA.Sprint7.Project.V14.Lib
{
    public class DataService
    {
        public string[] Ostanovki(string path)
        {
            string[] res;
            using (StreamReader reader = new StreamReader(path))
            {
                string line = reader.ReadLine();
                res = line.Split(";");
            }
            return res;
        }
        public List<string[]> AllMarshrutInfo(string path)
        {
            List<string[]> ListOfArrays = new List<string[]>();
            using (StreamReader reader = new StreamReader(path))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] marshArray = line.Split(";");
                    ListOfArrays.Add(marshArray);
                }
            }
            return ListOfArrays;
        }
        public string MrshrtOstnvki(string[] Ostanovki, List<string[]> AllMarshrutInfo, int numb)
        {
            string digitOst = AllMarshrutInfo[numb][1];
            string[] strDigits = digitOst.Split(" ");
            int[] digits = new int[strDigits.Length];
            for (int i = 0; i < digits.Length; i++)
            {
                digits[i] = Convert.ToInt32(strDigits[i]);
            }
            string res = "";
            res += Ostanovki[digits[0]];
            for (int i = 1; i < digits.Length; i++)
            {
                res += " -> " + Ostanovki[digits[i]];
            }
            return res;
        }
        public int[] Doubles(string[] Ostanovki, List<string[]> AllMarshrutInfo, int numb)
        {
            string digitOst = AllMarshrutInfo[numb][1];
            string[] strDigits = digitOst.Split(" ");
            int[] digits = new int[strDigits.Length];
            for (int i = 0; i < digits.Length; i++)
            {
                digits[i] = Convert.ToInt32(strDigits[i]);
            }
            return digits;
        }
        public string InfoOneMrshrts(string[] Ostanovki, List<string[]> MarshrutInfo, int numb)
        {
            string res = "";
            res += $"Номер маршрута: {MarshrutInfo[numb][0]}" + "\n";
            res += $"Вид транспорта: {MarshrutInfo[numb][2]}" + "\n";
            res += $"Начальная остановка: {Ostanovki[Doubles(Ostanovki, MarshrutInfo, numb)[0]]}" + "\n";
            int len = Doubles(Ostanovki, MarshrutInfo, numb).Length;
            res += $"Конечная остановка: {Ostanovki[Doubles(Ostanovki, MarshrutInfo, numb)[len-1]]}" + "\n";
            res += $"Маршрут: {MrshrtOstnvki(Ostanovki, MarshrutInfo, numb)}";
            return res;
        }
        public List<int> FindWord(string FindWord)
        {
            FindWord = FindWord.Replace("\n", "");
            List<int> ListFindStr = new List<int>();
            for (int i = 0; i < AllMarshrutInfo(@"C:\Users\антон\source\repos\Tyuiu.MatveevaAA.Sprint7\Маршруты.txt").Count; i++)
            {
                string str = InfoOneMrshrts(Ostanovki(@"C:\Users\антон\source\repos\Tyuiu.MatveevaAA.Sprint7\Остановки.txt"), AllMarshrutInfo(@"C:\Users\антон\source\repos\Tyuiu.MatveevaAA.Sprint7\Маршруты.txt"), i);
                if (str.ToLower().Contains(FindWord.ToLower()))
                {
                    ListFindStr.Add(i);
                }
            }
            return ListFindStr;
        }
    }
}
