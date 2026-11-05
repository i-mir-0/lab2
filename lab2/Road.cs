namespace Lab2
{
    // Путь: куда ведёт и сколько стоит.
    public class Road
    {
        private City target;
        private int cost;

        public City Target
        {
            get { return target; }
            set { target = value; }
        }

        public int Cost
        {
            get { return cost; }
            set { cost = value; }
        }

        public Road() : this(null, 0)
        {
        }

        public Road(City target, int cost)
        {
            this.target = target;
            this.cost = cost;
        }

        public override string ToString()
        {
            string targetName = target != null ? target.Title : "(нет)";
            return targetName + ":" + cost;
        }
    }
}