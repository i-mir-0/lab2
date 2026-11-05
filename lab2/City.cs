using System.Text;

namespace Lab2
{
    // Город: название и список путей к другим городам.
    public class City
    {
        private string title;
        private Road[] roads;
        private int roadsCount;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public Road[] Roads
        {
            get { return roads; }
        }

        public City() : this(string.Empty)
        {
        }

        public City(string title)
        {
            this.title = title;
            this.roads = new Road[4];
            this.roadsCount = 0;
        }

        // Добавляет путь; при необходимости расширяет массив.
        public void AddRoad(City target, int cost)
        {
            if (target == null)
            {
                return;
            }
            if (roadsCount == roads.Length)
            {
                Road[] bigger = new Road[roads.Length * 2];
                for (int i = 0; i < roads.Length; i++)
                {
                    bigger[i] = roads[i];
                }
                roads = bigger;
            }
            roads[roadsCount] = new Road(target, cost);
            roadsCount++;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(title);
            sb.Append(": ");
            for (int i = 0; i < roadsCount; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }
                sb.Append(roads[i].ToString());
            }
            return sb.ToString();
        }
    }
}