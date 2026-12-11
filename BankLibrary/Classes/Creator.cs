
using System.Collections;
namespace DZ_10
{
    public class Creator
    {
        private static Hashtable buildings = new Hashtable();
        private Creator()
        {
        }
        public static int CreateBuild()
        {
            Building build = new Building();
            int number = build.GetNum();
            buildings.Add(number, build);
            return number;
        }
        public static int CreateBuild(double height, int floors, int flats, int doors)
        {
            Building build = new Building();
            build.Fill(height, floors, flats, doors);
            int number = build.GetNum();
            buildings.Add(number, build);
            return number;
        }
        public static void DeleteBuild(int number)
        {
            if (buildings.ContainsKey(number))
            {
                buildings.Remove(number);
                Console.WriteLine("Здание удалено");
            }
            else
            {
                Console.WriteLine("Здание не найдено");
            }
        }
    }
}
