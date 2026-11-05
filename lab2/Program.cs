using System;

namespace Lab2
{
    public class Program
    {
        private readonly InputHelper input = new InputHelper();

        public static void Main()
        {
            Program program = new Program();
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("===== ЛАБОРАТОРНАЯ РАБОТА №2 =====");
                Console.WriteLine("1 - Задание 1. Задача 3. Имена");
                Console.WriteLine("2 - Задание 1. Задача 5. Дом");
                Console.WriteLine("3 - Задание 2. Задача 4. Сотрудники и отделы");
                Console.WriteLine("4 - Задание 3. Задача 4. Сотрудники и отделы");
                Console.WriteLine("5 - Задание 4. Задача 5. Создаем Имена");
                Console.WriteLine("6 - Задание 5. Задача 5. Дроби");
                Console.WriteLine("0 - Выход");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1": program.RunTask1_3(); break;
                    case "2": program.RunTask1_5(); break;
                    case "3": program.RunTask2_4(); break;
                    case "4": program.RunTask3_4(); break;
                    case "5": program.RunTask4_5(); break;
                    case "6": program.RunTask5_5(); break;
                    case "0": running = false; break;
                    default: Console.WriteLine("Неверный ввод."); break;
                }
            }
        }

        //   ЗАДАНИЕ 1. ЗАДАЧА 3. ИМЕНА
        private void RunTask1_3()
        {
            Console.WriteLine();
            Console.WriteLine("Задание 1. Задача 3. Имена.");

            Name cleopatra = new Name(null, "Клеопатра", null);
            Name pushkin = new Name("Пушкин", "Александр", "Сергеевич");
            Name mayakovsky = new Name("Маяковский", "Владимир", null);

            Console.WriteLine(cleopatra.ToString());
            Console.WriteLine(pushkin.ToString());
            Console.WriteLine(mayakovsky.ToString());

            Console.WriteLine();
            Console.WriteLine("Введите своё имя ([Фамилия] Имя [Отчество]):");
            string surname = input.ReadOptionalString("Фамилия (Enter — пропустить): ");
            string firstName = input.ReadNonEmptyString("Имя (обязательно): ");
            string patronymic = input.ReadOptionalString("Отчество (Enter — пропустить): ");

            Name user = new Name(surname, firstName, patronymic);
            Console.WriteLine("Ваше имя: " + user.ToString());
        }

        //   ЗАДАНИЕ 1. ЗАДАЧА 5. ДОМ
        private void RunTask1_5()
        {
            Console.WriteLine();
            Console.WriteLine("Задание 1. Задача 5. Дом.");

            House h1 = new House(1);
            House h5 = new House(5);
            House h23 = new House(23);

            Console.WriteLine(h1.ToString());
            Console.WriteLine(h5.ToString());
            Console.WriteLine(h23.ToString());

            Console.WriteLine();
            int floors = input.ReadIntInRange("Введите количество этажей (1..200): ", 1, 200);
            House userHouse = new House(floors);
            Console.WriteLine(userHouse.ToString());
        }

        //   ЗАДАНИЕ 2. ЗАДАЧА 4. СОТРУДНИКИ И ОТДЕЛЫ
        private void RunTask2_4()
        {
            Console.WriteLine();
            Console.WriteLine("Задание 2. Задача 4. Сотрудники и отделы.");

            Department it = new Department("IT");
            Employee petrov = new Employee("Петров", it);
            Employee kozlov = new Employee("Козлов", it);
            Employee sidorov = new Employee("Сидоров", it);
            it.Head = kozlov;

            Console.WriteLine();
            Console.WriteLine("Результат:");
            Console.WriteLine(petrov.ToString());
            Console.WriteLine(kozlov.ToString());
            Console.WriteLine(sidorov.ToString());

            Console.WriteLine();
            Console.WriteLine("Добавьте нового сотрудника:");
            string name = input.ReadNonEmptyString("Имя: ");
            string dept = input.ReadNonEmptyString("Отдел: ");
            Department userDept = new Department(dept);
            Employee user = new Employee(name, userDept);
            Console.WriteLine(user.ToString());
        }

        private void RunTask3_4()
        {
            Console.WriteLine();
            Console.WriteLine("Задание 3. Задача 4. Сотрудники и отделы.");
            Console.WriteLine("Через любого сотрудника можно получить список сотрудников отдела.");

            Department it = new Department("IT");
            Employee petrov = new Employee("Петров", it);
            Employee kozlov = new Employee("Козлов", it);
            Employee sidorov = new Employee("Сидоров", it);
            it.Head = kozlov;

            Console.WriteLine();
            Console.WriteLine("Отдел:");
            Console.WriteLine(it.ToString());

            Console.WriteLine();
            Console.WriteLine("Через Петрова получаем сотрудников его отдела:");
            PrintEmployeesOfDepartment(petrov);

            Console.WriteLine();
            Console.WriteLine("Через Козлова получаем сотрудников его отдела:");
            PrintEmployeesOfDepartment(kozlov);

            Console.WriteLine();
            Console.WriteLine("Через Сидорова получаем сотрудников его отдела:");
            PrintEmployeesOfDepartment(sidorov);

            Console.WriteLine();
            Console.WriteLine("Добавьте сотрудника в отдел IT:");
            string name = input.ReadNonEmptyString("Имя: ");
            Employee extra = new Employee(name, it);
            Console.WriteLine(extra.ToString());

            Console.WriteLine();
            Console.WriteLine("Список сотрудников IT после добавления:");
            PrintEmployeesOfDepartment(extra);
        }

        // Через сотрудника → к его отделу → ко всем сотрудникам отдела.
        private void PrintEmployeesOfDepartment(Employee employee)
        {
            if (employee == null || employee.Department == null)
            {
                Console.WriteLine("  (сотрудник без отдела)");
                return;
            }

            Employee[] all = employee.Department.GetEmployees();
            Console.WriteLine("  Отдел: " + employee.Department.Title);
            Console.WriteLine("  Начальник: " + (employee.Department.Head != null ? employee.Department.Head.Name : "(нет)"));
            Console.WriteLine("  Сотрудников: " + all.Length);
            for (int i = 0; i < all.Length; i++)
            {
                string marker = all[i] == employee ? " <- это он" : string.Empty;
                Console.WriteLine("    " + all[i].Name + marker);
            }
        }

        //   ЗАДАНИЕ 4. ЗАДАЧА 5. СОЗДАЕМ ИМЕНА
        private void RunTask4_5()
        {
            Console.WriteLine();
            Console.WriteLine("Задание 4. Задача 5. Создаем Имена.");

            NameV2 n1 = new NameV2("Клеопатра");
            NameV2 n2 = new NameV2("Александр", "Пушкин", "Сергеевич");
            NameV2 n3 = new NameV2("Владимир", "Маяковский", null);
            NameV2 n4 = new NameV2("Христофор", "Бонифатьевич", null);

            Console.WriteLine(n1.ToString());
            Console.WriteLine(n2.ToString());
            Console.WriteLine(n3.ToString());
            Console.WriteLine(n4.ToString());

            Console.WriteLine();
            Console.WriteLine("Своё имя ([Имя] [Фамилия] [Отчество]):");
            string firstName = input.ReadNonEmptyString("Имя: ");
            string surname = input.ReadOptionalString("Фамилия (Enter — пропустить): ");
            string patronymic = input.ReadOptionalString("Отчество (Enter — пропустить): ");
            NameV2 user = new NameV2(firstName, surname, patronymic);
            Console.WriteLine(user.ToString());
        }

        //   ЗАДАНИЕ 5. ЗАДАЧА 5. ДРОБИ
        private void RunTask5_5()
        {
            Console.WriteLine();
            Console.WriteLine("Задание 5. Задача 5. Дроби.");

            Fraction f1 = new Fraction(1, 3);
            Fraction f2 = new Fraction(2, 3);
            Fraction f3 = new Fraction(3, 4);

            Console.WriteLine("Исходные дроби:");
            Console.WriteLine("  f1 = " + f1.ToString());
            Console.WriteLine("  f2 = " + f2.ToString());
            Console.WriteLine("  f3 = " + f3.ToString());

            Console.WriteLine();
            Console.WriteLine("Операции:");
            Fraction sum = f1.Add(f2);
            Fraction sub = f1.Sub(f2);
            Fraction mul = f1.Mul(f2);
            Fraction div = f1.Div(f2);
            Console.WriteLine(f1 + " + " + f2 + " = " + sum);
            Console.WriteLine(f1 + " - " + f2 + " = " + sub);
            Console.WriteLine(f1 + " * " + f2 + " = " + mul);
            Console.WriteLine(f1 + " / " + f2 + " = " + div);

            Console.WriteLine();
            Console.WriteLine("Операции с целыми числами:");
            Fraction addInt = f1.Add(2);
            Fraction subInt = f1.Sub(2);
            Console.WriteLine(f1 + " + 2 = " + addInt);
            Console.WriteLine(f1 + " - 2 = " + subInt);

            Console.WriteLine();
            Fraction chain = f1.Add(f2).Div(f3).Sub(5);
            Console.WriteLine("f1.Add(f2).Div(f3).Sub(5) = " + chain);

            Console.WriteLine();
            Console.WriteLine("Свои дроби:");
            int n1 = input.ReadIntInRange("Числитель f1 (1..100): ", 1, 100);
            int d1 = input.ReadIntInRange("Знаменатель f1 (1..100): ", 1, 100);
            int n2 = input.ReadIntInRange("Числитель f2 (1..100): ", 1, 100);
            int d2 = input.ReadIntInRange("Знаменатель f2 (1..100): ", 1, 100);
            Fraction uf1 = new Fraction(n1, d1);
            Fraction uf2 = new Fraction(n2, d2);
            Console.WriteLine(uf1 + " + " + uf2 + " = " + uf1.Add(uf2));
            Console.WriteLine(uf1 + " * " + uf2 + " = " + uf1.Mul(uf2));
        }
    }
}