string myName = "Путевской Данила Дмитриевич";
int age = 17;
const string course = "Информационные системы и программирование"; // const: специальность фиксируется при поступлении и не меняется
string group = "ИСП-251";
int numberCourse = 2;
int semester = 3;

// double — дробные числа: оценки могут быть с десятыми долями
double grade1 = 4.8;
double grade2 = 5.0;
double grade3 = 4.5;

// порог стипендии
const double avgBall = 4.0;

// Средний балл по трём работам, сумма оценок делится на их количество
double avgGrade = (grade1 + grade2 + grade3) / 3;

// bool - сравнение, True если балл не нижу порога
bool stipend = avgGrade >= avgBall;


Console.WriteLine("========================================");
Console.WriteLine("      ВИЗИТНАЯ КАРТОЧКА СТУДЕНТА");
Console.WriteLine();
Console.WriteLine($"Студент: {myName}");
Console.WriteLine($"Возраст: {age} лет");
Console.WriteLine($"Специальность: {course}");
Console.WriteLine($"Группа: {group}");
Console.WriteLine($"Курс: {numberCourse}");
Console.WriteLine($"Номер семестра: {semester}");
Console.WriteLine($"Оценки: {grade1}, {grade2}, {grade3}");
Console.WriteLine($"Средний балл: {avgGrade:F2}");
Console.WriteLine($"Стипендия положена(>= 4.0): {stipend}");
Console.WriteLine();
Console.WriteLine("========================================");