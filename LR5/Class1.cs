using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace LR5
{
    public delegate void ErrorHandler(string msg);

    public interface IStudentOperations
    {
        void ShowInformation();
        bool IsExcellentStudent();
        double ComputeAverageScore();
    }

    public interface IAcademicOperations
    {
        bool Scholarship();
        string DetermineAcademicStanding();
    }

    public delegate void StudentOperation(Student stud);

    public class Student : IStudentOperations, IAcademicOperations
    {
        public string Surname { get; set; }
        public string Name { get; set; }
        public int Year { get; set; }
        public string GroupCode { get; set; }
        public Dictionary<string, List<int>> Marks { get; set; } = new Dictionary<string, List<int>>();

        public Student(string surname, string name, int year, string groupCode)
        {
            Surname = surname;
            Name = name;
            Year = year;
            GroupCode = groupCode;
        }

        public void ShowInformation()
        {
            Console.WriteLine($"Студент: {Surname} {Name}, Курс: {Year}, Группа: {GroupCode}");
            Console.WriteLine($"Средний балл: {ComputeAverageScore():F2}");
            Console.WriteLine($"Является отличником: {IsExcellentStudent()}");

            if (Marks.Any())
            {
                Console.WriteLine("Оценки по предметам:");
                foreach (var subjectMarks in Marks)
                {
                    Console.WriteLine($"  {subjectMarks.Key}: {string.Join("; ", subjectMarks.Value)}");
                }
            }
            else
            {
                Console.WriteLine("Оценки отсутствуют");
            }
        }

        public bool IsExcellentStudent()
        {
            return AllMarksAreExcellent;
        }

        public double ComputeAverageScore()
        {
            if (!Marks.Any()) return 0.0;

            int totalScore = 0;
            int marksCount = 0;
            foreach (var subjectMarks in Marks.Values)
            {
                totalScore += subjectMarks.Sum();
                marksCount += subjectMarks.Count;
            }
            return marksCount > 0 ? Math.Round((double)totalScore / marksCount, 2) : 0.0;
        }

        public bool Scholarship()
        {
            return ComputeAverageScore() >= 4.0 && !HasUnsatisfactoryGrades();
        }

        private bool HasUnsatisfactoryGrades()
        {
            foreach (var subjectMarks in Marks.Values)
            {
                foreach (int mark in subjectMarks)
                {
                    if (mark == 2 || mark == 3)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public string DetermineAcademicStanding()
        {
            double avg = ComputeAverageScore();
            if (avg >= 4.5 && !HasUnsatisfactoryGrades()) return "Отличник";
            if (avg >= 4.0) return "Хорошист";
            if (avg >= 3.0) return "Удовлетворительно";
            return "Требуется улучшение";
        }

        public bool AllMarksAreExcellent
        {
            get
            {
                if (!Marks.Any()) return false;

                foreach (var subjectMarks in Marks.Values)
                {
                    foreach (int mark in subjectMarks)
                    {
                        if (mark != 5)
                            return false;
                    }
                }
                return true;
            }
        }
    }

    public class Subj
    {
        public string SubjectName { get; set; }

        public Subj(string subjectName)
        {
            SubjectName = subjectName;
        }
    }

    public class Instit
    {
        public string InstitutionName { get; set; }
        public List<Student> StudentList { get; set; } = new List<Student>();
        public List<Subj> SubjectList { get; set; } = new List<Subj>();

        public Instit(string institutionName)
        {
            InstitutionName = institutionName;
        }

        public int GetExcellentStudentsCount()
        {
            return StudentList.Count(student => student.AllMarksAreExcellent);
        }
    }

    class Program
    {
        private static List<Instit> institutions = new List<Instit>();
        private const string DataFilePath = "C:\\Users\\София\\source\\repos\\LR5\\LR5\\data.txt";
        private const string ResultsFilePath = "C:\\Users\\София\\source\\repos\\LR5\\LR5\\result.txt";

        private static StudentOperation studentOperations;

        public static event ErrorHandler ErrorDetected;
        public static event ErrorHandler WarningIssued;

        static void Main()
        {
            ErrorDetected += ShowError;
            WarningIssued += ShowWarning;

            studentOperations = DisplayStudentData;
            studentOperations += CheckScholarshipEligibility;
            studentOperations += ShowAcademicStanding;
            studentOperations += CalculateAverageMark;

            ReadDataFromFile();

            bool programRunning = true;
            while (programRunning)
            {
                Console.Clear();
                DisplayMenu();
                Console.Write("Введите номер действия: ");
                string userInput = Console.ReadLine();
                Console.WriteLine();

                ProcessUserChoice(userInput, ref programRunning);
                if (!programRunning) break;
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("Меню управления системой");
            Console.WriteLine("1. Создать новый институт");
            Console.WriteLine("2. Зарегистрировать студента");
            Console.WriteLine("3. Добавить учебный предмет");
            Console.WriteLine("4. Внести оценки студента");
            Console.WriteLine("5. Отобразить всех студентов");
            Console.WriteLine("6. Удалить запись студента");
            Console.WriteLine("7. Найти институт-лидер по отличникам");
            Console.WriteLine("8. Протестировать интерфейсы и делегаты");
            Console.WriteLine("9. Проверить обработку исключений");
            Console.WriteLine("0. Завершить работу программы");
        }

        static void ProcessUserChoice(string choice, ref bool running)
        {
            switch (choice)
            {
                case "1":
                    AddNewInstitution();
                    break;
                case "2":
                    RegisterNewStudent();
                    break;
                case "3":
                    AddNewSubject();
                    break;
                case "4":
                    EnterStudentMarks();
                    break;
                case "5":
                    DisplayAllStudents();
                    break;
                case "6":
                    RemoveStudentRecord();
                    break;
                case "7":
                    FindTopInstitutionByExcellentStudents();
                    break;
                case "8":
                    TestDelegatesAndInterfaces();
                    break;
                case "9":
                    TestExceptionHandling();
                    break;
                case "0":
                    WriteDataToFile();
                    running = false;
                    break;
                default:
                    Console.WriteLine("Команда не распознана!");
                    break;
            }
            if (choice != "0") Console.ReadKey();
        }

        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"ОШИБКА: {message}");
            Console.ResetColor();
        }

        static void ShowWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"ВНИМАНИЕ: {message}");
            Console.ResetColor();
        }

        static void TestExceptionHandling()
        {
            Console.WriteLine("ТЕСТИРОВАНИЕ МЕХАНИЗМОВ ОБРАБОТКИ ИСКЛЮЧЕНИЙ");
            Console.WriteLine("1. Деление на нуль");
            Console.WriteLine("2. Индекс вне диапазона");
            Console.WriteLine("3. Некорректное преобразование");
            Console.WriteLine("4. Работа с null-объектом");
            Console.WriteLine("5. Переполнение значения");
            Console.WriteLine("6. Форматная ошибка");
            Console.WriteLine("7. Пользовательское исключение");
            Console.Write("Укажите вариант теста: ");

            string selectedOption = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (selectedOption)
                {
                    case "1":
                        int numerator = 100;
                        int denominator = 0;
                        int quotient = numerator / denominator;
                        break;

                    case "2":
                        int[] numbers = new int[3];
                        int element = numbers[5];
                        break;

                    case "3":
                        object textObject = "текст";
                        int numericValue = (int)textObject;
                        break;

                    case "4":
                        string emptyString = null;
                        int length = emptyString.Length;
                        break;

                    case "5":
                        checked
                        {
                            int maxInt = int.MaxValue;
                            int overflowResult = maxInt + 5;
                        }
                        break;

                    case "6":
                        string notNumber = "не число";
                        int parsedNumber = int.Parse(notNumber);
                        break;

                    case "7":
                        throw new ApplicationException("Тестовое исключение создано пользователем");

                    default:
                        WarningIssued?.Invoke("Выбран несуществующий вариант");
                        return;
                }
            }
            catch (DivideByZeroException)
            {
                ErrorDetected?.Invoke("Операция деления на нуль запрещена");
            }
            catch (IndexOutOfRangeException)
            {
                ErrorDetected?.Invoke("Обращение к несуществующему элементу массива");
            }
            catch (InvalidCastException)
            {
                ErrorDetected?.Invoke("Невозможно выполнить преобразование типа");
            }
            catch (NullReferenceException)
            {
                ErrorDetected?.Invoke("Объект не был инициализирован");
            }
            catch (OverflowException)
            {
                ErrorDetected?.Invoke("Превышен допустимый диапазон значений");
            }
            catch (FormatException)
            {
                ErrorDetected?.Invoke("Данные имеют некорректный формат");
            }
            catch (ApplicationException ex)
            {
                ErrorDetected?.Invoke($"Пользовательское исключение: {ex.Message}");
            }
            catch (Exception generalEx)
            {
                ErrorDetected?.Invoke($"Неизвестная ошибка: {generalEx.Message}");
            }
            finally
            {
                Console.WriteLine("Блок finally выполнен успешно");
                Console.ReadKey();
            }
        }

        static void TestDelegatesAndInterfaces()
        {
            Console.Clear();
            Console.WriteLine("Демонстрация работы интерфейсов и делегатов");

            if (!institutions.Any() || institutions.All(inst => !inst.StudentList.Any()))
            {
                Console.WriteLine("Необходимо добавить институты и студентов!");
                Console.ReadKey();
                return;
            }

            int counter = 1;
            var allStudents = new List<(Instit inst, Student stud, int idx)>();

            Console.WriteLine("Список доступных студентов:");
            for (int i = 0; i < institutions.Count; i++)
            {
                Instit currentInst = institutions[i];
                for (int j = 0; j < currentInst.StudentList.Count; j++)
                {
                    Student currentStud = currentInst.StudentList[j];
                    Console.WriteLine($"{counter}. {currentStud.Surname} {currentStud.Name} - {currentInst.InstitutionName}, курс {currentStud.Year}, группа {currentStud.GroupCode}");
                    allStudents.Add((currentInst, currentStud, j));
                    counter++;
                }
            }

            if (!allStudents.Any())
            {
                Console.WriteLine("Студенты отсутствуют!");
                Console.ReadKey();
                return;
            }

            Console.Write("Укажите номер студента: ");
            int selectedIndex = int.Parse(Console.ReadLine()) - 1;

            if (selectedIndex < 0 || selectedIndex >= allStudents.Count)
            {
                Console.WriteLine("Некорректный номер!");
                Console.ReadKey();
                return;
            }

            var (selectedInst, selectedStud, idx) = allStudents[selectedIndex];

            Console.WriteLine($"\nТестирование для студента: {selectedStud.Surname} {selectedStud.Name}");
            Console.WriteLine($"Институт: {selectedInst.InstitutionName}, Курс: {selectedStud.Year}, Группа: {selectedStud.GroupCode}");
            Console.WriteLine();

            Console.WriteLine("Работа многозадачного делегата:");
            studentOperations(selectedStud);

            Console.WriteLine("\nИспользование интерфейсов:");
            Console.WriteLine("Через IStudentOperations:");
            IStudentOperations studentInterface = selectedStud;
            studentInterface.ShowInformation();

            Console.WriteLine("\nЧерез IAcademicOperations:");
            IAcademicOperations academicInterface = selectedStud;
            Console.WriteLine($"Стипендия доступна: {(academicInterface.Scholarship() ? "Да" : "Нет")}");
            Console.WriteLine($"Учебный статус: {academicInterface.DetermineAcademicStanding()}");

            Console.WriteLine("\nДемонстрация завершена!");
            Console.ReadKey();
        }

        static void DisplayStudentData(Student student)
        {
            Console.WriteLine("1. Информация о студенте:");
            IStudentOperations studentInterface = student;
            studentInterface.ShowInformation();
            Console.WriteLine();
        }

        static void CheckScholarshipEligibility(Student student)
        {
            Console.WriteLine("2. Проверка права на стипендию:");
            IAcademicOperations academicInterface = student;
            Console.WriteLine($"Назначение стипендии: {(academicInterface.Scholarship() ? "Разрешено" : "Отклонено")}");
            Console.WriteLine();
        }

        static void ShowAcademicStanding(Student student)
        {
            Console.WriteLine("3. Определение академического статуса:");
            IAcademicOperations academicInterface = student;
            Console.WriteLine($"Статус успеваемости: {academicInterface.DetermineAcademicStanding()}");
            Console.WriteLine();
        }

        static void CalculateAverageMark(Student student)
        {
            Console.WriteLine("4. Вычисление среднего балла:");
            IStudentOperations studentInterface = student;
            Console.WriteLine($"Средняя оценка: {studentInterface.ComputeAverageScore():F2}");
            Console.WriteLine();
        }

        static void AddNewInstitution()
        {
            Console.Write("Введите название института: ");
            string institutionTitle = Console.ReadLine();
            Instit newInstitution = new Instit(institutionTitle);
            institutions.Add(newInstitution);
            Console.WriteLine("Новый институт добавлен в систему.");
            Console.ReadKey();
        }

        static void RegisterNewStudent()
        {
            if (!institutions.Any())
            {
                Console.WriteLine("Сначала создайте хотя бы один институт!");
                Console.ReadKey();
                return;
            }

            Console.Write("Фамилия студента: ");
            string familyName = Console.ReadLine();
            Console.Write("Имя студента: ");
            string firstName = Console.ReadLine();
            Console.Write("Номер курса: ");
            int studyYear = int.Parse(Console.ReadLine());
            Console.Write("Код группы: ");
            string groupIdentifier = Console.ReadLine();

            Console.WriteLine("Выберите институт для зачисления:");
            for (int i = 0; i < institutions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutions[i].InstitutionName}");
            }

            Console.Write("Номер института: ");
            int instIndex = int.Parse(Console.ReadLine()) - 1;

            Student newStudent = new Student(familyName, firstName, studyYear, groupIdentifier);
            institutions[instIndex].StudentList.Add(newStudent);
            Console.WriteLine("Студент успешно зарегистрирован.");
            Console.ReadKey();
        }

        static void AddNewSubject()
        {
            if (!institutions.Any())
            {
                Console.WriteLine("Необходимо создать институт!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine("Доступные институты:");
            for (int i = 0; i < institutions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {institutions[i].InstitutionName}");
            }

            Console.Write("Укажите номер института: ");
            int instSelection = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Название учебного предмета: ");
            string subjectTitle = Console.ReadLine();

            Subj newSubject = new Subj(subjectTitle);
            institutions[instSelection].SubjectList.Add(newSubject);
            Console.WriteLine("Предмет добавлен в учебный план");
            Console.ReadKey();
        }

        static void EnterStudentMarks()
        {
            if (!institutions.Any())
            {
                Console.WriteLine("Институты отсутствуют!");
                Console.ReadKey();
                return;
            }

            int counter = 1;
            var studentMapping = new List<(Instit inst, Student stud, int pos)>();

            Console.WriteLine("Список студентов для оценки:");
            for (int i = 0; i < institutions.Count; i++)
            {
                Instit currentInst = institutions[i];
                for (int j = 0; j < currentInst.StudentList.Count; j++)
                {
                    Student currentStud = currentInst.StudentList[j];
                    Console.WriteLine($"{counter}. {currentStud.Surname} {currentStud.Name} - {currentInst.InstitutionName}, курс {currentStud.Year}, группа {currentStud.GroupCode}");
                    studentMapping.Add((currentInst, currentStud, j));
                    counter++;
                }
            }

            if (!studentMapping.Any())
            {
                Console.WriteLine("Студенты не найдены!");
                Console.ReadKey();
                return;
            }

            Console.Write("Выберите студента по номеру: ");
            int selectedStudent = int.Parse(Console.ReadLine()) - 1;

            var (institution, student, position) = studentMapping[selectedStudent];

            if (!institution.SubjectList.Any())
            {
                Console.WriteLine("В институте нет учебных предметов!");
                Console.ReadKey();
                return;
            }

            foreach (Subj subject in institution.SubjectList)
            {
                Console.Write($"Введите оценки по предмету '{subject.SubjectName}' (через пробел): ");
                string inputGrades = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(inputGrades))
                {
                    if (!student.Marks.ContainsKey(subject.SubjectName))
                    {
                        student.Marks[subject.SubjectName] = new List<int>();
                    }
                    else
                    {
                        student.Marks[subject.SubjectName].Clear();
                    }

                    string[] gradeArray = inputGrades.Split(' ');
                    foreach (string gradeStr in gradeArray)
                    {
                        if (int.TryParse(gradeStr, out int gradeValue) && gradeValue >= 2 && gradeValue <= 5)
                        {
                            student.Marks[subject.SubjectName].Add(gradeValue);
                        }
                    }
                }
            }
            Console.WriteLine("Оценки успешно внесены!");
            Console.ReadKey();
        }

        static void DisplayAllStudents()
        {
            Console.Clear();
            Console.WriteLine("Реестр всех студентов:");

            int displayCounter = 1;
            foreach (Instit institution in institutions)
            {
                foreach (Student student in institution.StudentList)
                {
                    Console.WriteLine($"{displayCounter}. {student.Surname} {student.Name} - {institution.InstitutionName}, курс {student.Year}, группа {student.GroupCode}");

                    if (student.Marks.Any())
                    {
                        Console.WriteLine("Оценки студента:");
                        foreach (var subjectMarks in student.Marks)
                        {
                            Console.WriteLine($"     {subjectMarks.Key}: {string.Join(", ", subjectMarks.Value)}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Оценки не выставлены");
                    }
                    Console.WriteLine();
                    displayCounter++;
                }
            }

            Console.ReadKey();
        }

        static void RemoveStudentRecord()
        {
            if (!institutions.Any())
            {
                Console.WriteLine("Нет доступных институтов!");
                Console.ReadKey();
                return;
            }

            int counter = 1;
            var studentList = new List<(Instit inst, Student stud, int pos)>();

            Console.WriteLine("Текущий список студентов:");
            for (int i = 0; i < institutions.Count; i++)
            {
                Instit currentInst = institutions[i];
                for (int j = 0; j < currentInst.StudentList.Count; j++)
                {
                    Student currentStud = currentInst.StudentList[j];
                    Console.WriteLine($"{counter}. {currentStud.Surname} {currentStud.Name} - {currentInst.InstitutionName}, курс {currentStud.Year}, группа {currentStud.GroupCode}");
                    studentList.Add((currentInst, currentStud, j));
                    counter++;
                }
            }

            if (!studentList.Any())
            {
                Console.WriteLine("Записи студентов отсутствуют!");
                Console.ReadKey();
                return;
            }

            Console.Write("Введите номер студента для удаления: ");
            int studentToRemove = int.Parse(Console.ReadLine()) - 1;

            var (institution, student, position) = studentList[studentToRemove];
            institution.StudentList.RemoveAt(position);
            Console.WriteLine("Запись студента удалена!");
            Console.ReadKey();
        }

        static void FindTopInstitutionByExcellentStudents()
        {
            if (!institutions.Any())
            {
                Console.WriteLine("Институты не зарегистрированы!");
                Console.ReadKey();
                return;
            }

            Dictionary<string, int> excellentStatistics = new Dictionary<string, int>();

            foreach (Instit institution in institutions)
            {
                int excellentCount = 0;
                foreach (Student student in institution.StudentList)
                {
                    if (student.AllMarksAreExcellent)
                    {
                        excellentCount++;
                    }
                }
                excellentStatistics[institution.InstitutionName] = excellentCount;
            }

            if (!excellentStatistics.Any() || excellentStatistics.All(x => x.Value == 0))
            {
                Console.WriteLine("Студенты-отличники отсутствуют");
                Console.ReadKey();
                return;
            }

            var topInstitution = excellentStatistics.OrderByDescending(x => x.Value).First();

            string resultMessage = $"Лидер по отличникам: {topInstitution.Key}, количество: {topInstitution.Value}";
            Console.WriteLine(resultMessage);

            Console.WriteLine("\nСводная статистика по институтам:");
            Console.WriteLine("┌──────────────────────────┬────────────────┐");
            Console.WriteLine("│ Название института       │ Отличников     │");
            Console.WriteLine("├──────────────────────────┼────────────────┤");

            foreach (var institutionStat in excellentStatistics.OrderByDescending(x => x.Value))
            {
                Console.WriteLine($"│ {institutionStat.Key,-24} │ {institutionStat.Value,14} │");
            }

            Console.WriteLine("└──────────────────────────┴────────────────┘");

            File.WriteAllText(ResultsFilePath, resultMessage);
            Console.WriteLine($"\nРезультат сохранён в файл: {ResultsFilePath}");
            Console.ReadKey();
        }

        static void WriteDataToFile()
        {
            List<string> fileContent = new List<string>();

            foreach (var institution in institutions)
            {
                fileContent.Add("Список институтов:");
                fileContent.Add(institution.InstitutionName);

                fileContent.Add("Учебные предметы:");
                foreach (var subject in institution.SubjectList)
                {
                    fileContent.Add(subject.SubjectName);
                }

                fileContent.Add("Данные студентов:");
                foreach (var student in institution.StudentList)
                {
                    string studentData = $"{student.Surname},{student.Name},{student.GroupCode},{student.Year}";

                    foreach (var subjectMarks in student.Marks)
                    {
                        studentData += $",{subjectMarks.Key}:{string.Join("|", subjectMarks.Value)}";
                    }

                    fileContent.Add(studentData);
                }
                fileContent.Add("Конец института");
            }

            File.WriteAllLines(DataFilePath, fileContent);
            Console.WriteLine($"Данные сохранены в файл: {DataFilePath}");
        }

        static void ReadDataFromFile()
        {
            if (!File.Exists(DataFilePath)) return;

            try
            {
                institutions.Clear();

                string[] fileLines = File.ReadAllLines(DataFilePath);
                Instit currentInstitution = null;
                string currentSection = "";

                foreach (string line in fileLines)
                {
                    if (line == "Список институтов:" || line == "Учебные предметы:" || line == "Данные студентов:")
                    {
                        currentSection = line;
                        continue;
                    }

                    if (line == "Конец института")
                    {
                        currentInstitution = null;
                        continue;
                    }

                    switch (currentSection)
                    {
                        case "Список институтов:":
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                currentInstitution = new Instit(line);
                                institutions.Add(currentInstitution);
                            }
                            break;
                        case "Учебные предметы:":
                            if (!string.IsNullOrWhiteSpace(line) && currentInstitution != null)
                            {
                                currentInstitution.SubjectList.Add(new Subj(line));
                            }
                            break;
                        case "Данные студентов:":
                            if (!string.IsNullOrWhiteSpace(line) && currentInstitution != null)
                            {
                                var studentData = line.Split(',');
                                if (studentData.Length >= 4)
                                {
                                    string surname = studentData[0];
                                    string name = studentData[1];
                                    string group = studentData[2];
                                    int year = int.Parse(studentData[3]);

                                    Student newStudent = new Student(surname, name, year, group);

                                    for (int i = 4; i < studentData.Length; i++)
                                    {
                                        var marksData = studentData[i];
                                        var markParts = marksData.Split(':');
                                        if (markParts.Length == 2)
                                        {
                                            string subject = markParts[0];
                                            var marks = markParts[1].Split('|').Select(int.Parse).ToList();
                                            newStudent.Marks[subject] = marks;
                                        }
                                    }

                                    currentInstitution.StudentList.Add(newStudent);
                                }
                            }
                            break;
                    }
                }
                Console.WriteLine("Данные успешно загружены из файла.");
            }
            catch (Exception ex)
            {
                ErrorDetected?.Invoke($"Ошибка при чтении файла: {ex.Message}");
            }
        }
    }
}