
namespace DZ_10
{
    public class Building
    {
        private static int count = 0;
        private int num;
        private double height;
        private int floors;
        private int flats;
        private int doors;
        private static int NextNum()
        {
            count++;
            return count;
        }
        internal Building()
        {
            num = NextNum();
        }
        public void Fill(double h, int f, int fl, int d)
        {
            height = h;
            floors = f;
            flats = fl;
            doors = d;
        }
        public int GetNum()
        {
            return num;
        }
        public double GetHeight()
        {
            return height;
        }
        public int GetFloors()
        {
            return floors;
        }
        public int GetFlats()
        {
            return flats;
        }
        public int GetDoors()
        {
            return doors;
        }
        public double GetFloorHeight()
        {
            return height / floors;
        }
        public int GetFlatsInDoor()
        {
            return flats / doors;
        }
        public int GetFlatsOnFloor()
        {
            return flats / floors;
        }
        public int GetFlatsOnFloorInDoor()
        {
            return flats / (floors * doors);
        }
    }
}
