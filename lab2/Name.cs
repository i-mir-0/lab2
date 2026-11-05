using System.Text;

namespace Lab2
{
    // Имя: фамилия, личное имя, отчество. Любая часть может быть не задана.
    public class Name
    {
        private string surname;
        private string firstName;
        private string patronymic;

        public string Surname
        {
            get { return surname; }
            set { surname = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string Patronymic
        {
            get { return patronymic; }
            set { patronymic = value; }
        }

        public Name() : this(null, null, null)
        {
        }

        public Name(string surname, string firstName, string patronymic)
        {
            this.surname = surname;
            this.firstName = firstName;
            this.patronymic = patronymic;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            AppendPart(sb, surname);
            AppendPart(sb, firstName);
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