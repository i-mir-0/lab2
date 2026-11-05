namespace Lab2
{
    // Дом с количеством этажей. В ToString() согласует окончание слова.
    public class House
    {
        private int floors;

        public int Floors
        {
            get { return floors; }
            set { floors = value; }
        }

        public House() : this(1)
        {
        }

        public House(int floors)
        {
            this.floors = floors;
        }

        public override string ToString()
        {
            return "дом с " + floors + " " + FloorsWord(floors);
        }

        // Правильное окончание: 1 этаж, 2 этажа, 5 этажей.
        private string FloorsWord(int n)
        {
            int abs = n < 0 ? -n : n;
            int lastTwo = abs % 100;
            int lastOne = abs % 10;

            if (lastTwo >= 11 && lastTwo <= 14)
            {
                return "этажами";
            }
            if (lastOne == 1)
            {
                return "этажом";
            }
            if (lastOne >= 2 && lastOne <= 4)
            {
                return "этажами";
            }
            return "этажами";
        }
    }
}