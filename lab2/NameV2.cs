using System.Text;

namespace Lab2
{
    // Имя (задание 4.5): три перегрузки конструктора.
    public class NameV2
    {
        private string firstName;
        private string surname;
        private string patronymic;

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string Surname
        {
            get { return surname; }
            set { surname = value; }
        }

        public string Patronymic
        {
            get { return patronymic; }
            set { patronymic = value; }
        }

        // Только личное имя
        public NameV2(string firstName) : this(firstName, null, null)
        {
        }

        // Личное имя + фамилия
        public NameV2(string firstName, string surname) : this(firstName, surname, null)
        {
        }

        // Все три параметра
        public NameV2(string firstName, string surname, string patronymic)
        {
            this.firstName = firstName;
            this.surname = surname;
            this.patronymic = patronymic;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            AppendPart(sb, firstName);
            AppendPart(sb, surname);
            AppendPart(sb, patronymic);
            return sb.ToString();
        }

        private void AppendPart(StringBuilder sb, string part)
        {
            if (string.IsNullOrWhiteSpace(part))
            {
                return;
            }
            if (sb.Length > 0)
            {
                sb.Append(' ');
            }
            sb.Append(part.Trim());
        }
    }
}