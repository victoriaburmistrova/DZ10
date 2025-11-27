using BankAccountWithTransactions;
using BankAccountWithTransactionsNew;
using BankEnums;
using FactoryClassForTask1;
using RationalNumberTask;
class Program
{
    //Методы для 12.2
    static int CompareByTitle(Book b1, Book b2)
    {
        return string.Compare(b1.Title, b2.Title);
    }
    static int CompareByAuthor(Book b1, Book b2)
    {
        return string.Compare(b1.Author, b2.Author);
    }
    static int CompareByPublisher(Book b1, Book b2)
    {
        return string.Compare(b1.Publisher, b2.Publisher);
    }
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        //==================================================
        //=================== Упражнение 1 =================
        //==================================================
        Console.WriteLine("Упражнение 11.1");
        BankAccountFactory factory = new BankAccountFactory();
        long accountNumber1 = factory.CreateAccount(); 
        long accountNumber2 = factory.CreateAccount(1000); 
        long accountNumber3 = factory.CreateAccount(BankAccountType.Saving); 
        long accountNumber4 = factory.CreateAccount(BankAccountType.Saving, 5000);
        Console.WriteLine("Созданы следующие счета:");
        factory.PrintAllAccounts();
        // Получаем счет и делаем операции
        BankAccountWithTransactionsClass account1 = factory.GetAccount(accountNumber1);
        if (account1 != null)
        {
            account1.Deposit(200);
            account1.Withdraw(50);
            account1.PrintAllTransactions();
        }
        BankAccountWithTransactionsClass accountNotExist = factory.GetAccount(9999);
        factory.CloseAccount(accountNumber2);
        Console.WriteLine("Счета после закрытия одного из них:");
        factory.PrintAllAccounts();
        //==================================================
        //=================== Домашнее задание 11.1 ========
        //==================================================
        Console.WriteLine("Домашнее задание 11.1");
        Building house1 = Creator.CreateBuild(50, 10, 40, 2); 
        Building house2 = Creator.CreateBuild();        
        house2.SetHeight(30);
        house2.SetFloors(5);
        house2.SetApartments(20);
        house2.SetEntrances(1);
        Building house3 = Creator.CreateBuild(100, 25, 200, 4);
        house1.PrintInfo();
        house2.PrintInfo();
        house3.PrintInfo();
        // Проверяем, что они в реестре
        Creator.PrintRegisteredBuildingsCount(); 
        Console.WriteLine("Сносим здание №2...");
        Creator.RemoveBuild(house2.GetBuildingNumber()); 
        Creator.PrintRegisteredBuildingsCount();
        //==================================================
        //=================== Упражнение 12.1 ==============
        //==================================================
        Console.WriteLine("Упражнение 12.1");
        BankAccountWithTransactionsNewClass myFirstAccount = new BankAccountWithTransactionsNewClass(1000);
        BankAccountWithTransactionsNewClass mySecondAccount = new BankAccountWithTransactionsNewClass(1000);
        BankAccountWithTransactionsNewClass linkToFirstAccount = myFirstAccount;
        Console.WriteLine("--- Тест ToString() ---");
        Console.WriteLine(myFirstAccount);
        Console.WriteLine(mySecondAccount);
        Console.WriteLine("\n--- Тест оператора == ---");
        if (myFirstAccount == mySecondAccount)
        {
            Console.WriteLine("Ошибка: Разные счета равны!");
        }
        else
        {
            Console.WriteLine("Успех: Разные счета НЕ равны (у них разные номера).");
        }
        if (myFirstAccount == linkToFirstAccount)
        {
            Console.WriteLine("Успех: Ссылка на тот же счет равна самому счету.");
        }
        else
        {
            Console.WriteLine("Ошибка: Ссылка не равна оригиналу.");
        }
        // тест оператора !=
        if (myFirstAccount != mySecondAccount)
        {
            Console.WriteLine(" Оператор: != сработал верно: Счета разные.");
        }
        else
        {
            Console.WriteLine("Ошибка: Оператор != не сработал.");
        }
        Console.WriteLine("--- Тест GetHashCode() ---");
        // У первого счета и ссылки на него коды должны совпасть
        Console.WriteLine($"Хеш первого: {myFirstAccount.GetHashCode()}");
        Console.WriteLine($"Хеш ссылки:  {linkToFirstAccount.GetHashCode()}");
        Console.WriteLine($"Хеш второго: {mySecondAccount.GetHashCode()}");
        //==================================================
        //=================== Упражнение 12.2 ===========
        //==================================================
        try
        {
            RationalNumber firstFraction = new RationalNumber(1, 2);
            RationalNumber secondFraction = new RationalNumber(3, 4);
            RationalNumber thirdFraction = new RationalNumber(2, 4);
            Console.WriteLine($"Дробь 1: {firstFraction}");
            Console.WriteLine($"Дробь 2: {secondFraction}");
            Console.WriteLine($"Дробь 3 (создана как 2/4): {thirdFraction}");
            Console.WriteLine("\n--- Сравнение ---");
            Console.WriteLine($"{firstFraction} == {thirdFraction}: {firstFraction == thirdFraction}");
            Console.WriteLine($"{firstFraction} != {secondFraction}: {firstFraction != secondFraction}");
            Console.WriteLine($"{firstFraction} < {secondFraction}: {firstFraction < secondFraction}");
            Console.WriteLine($"{secondFraction} > {firstFraction}: {secondFraction > firstFraction}");
            Console.WriteLine("--- Арифметика ---");
            RationalNumber summationResult = firstFraction + secondFraction;
            Console.WriteLine($"{firstFraction} + {secondFraction} = {summationResult}");
            RationalNumber subtractionResult = secondFraction - firstFraction;
            Console.WriteLine($"{secondFraction} - {firstFraction} = {subtractionResult}");
            RationalNumber multiplicationResult = firstFraction * secondFraction;
            Console.WriteLine($"{firstFraction} * {secondFraction} = {multiplicationResult}");
            RationalNumber divisionResult = firstFraction / secondFraction;
            Console.WriteLine($"{firstFraction} / {secondFraction} = {divisionResult}");
            RationalNumber moduloFirstFraction = new RationalNumber(5, 4);
            RationalNumber moduloSecondFraction = new RationalNumber(1, 2);
            Console.WriteLine($"{moduloFirstFraction} % {moduloSecondFraction} = {moduloFirstFraction % moduloSecondFraction}");
            Console.WriteLine("--- Унарные ---");
            RationalNumber incrementableFraction = new RationalNumber(1, 2);
            incrementableFraction++;
            Console.WriteLine($"1/2 ++ = {incrementableFraction}");
            incrementableFraction--;
            Console.WriteLine($"Вернули обратно -- = {incrementableFraction}");
            Console.WriteLine("--- Преобразование типов ---");
            RationalNumber fractionFromInteger = 5;
            Console.WriteLine($"Из int 5 получили дробь: {fractionFromInteger}");
            float floatValue = (float)secondFraction;
            Console.WriteLine($"{secondFraction} в float: {floatValue}");
            RationalNumber largeFraction = new RationalNumber(9, 4);
            int integerValue = (int)largeFraction;
            Console.WriteLine($"{largeFraction} в int: {integerValue}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        //==================================================
        //=================== Домашнее задание 12.1 ===========
        //==================================================
        Console.WriteLine("Домашнее задание 12.1: Комплексные числа");
        ComplexNumber number1 = new ComplexNumber(1, 2);
        ComplexNumber number2 = new ComplexNumber(3, 4);
        Console.WriteLine($"Число 1: {number1}");
        Console.WriteLine($"Число 2: {number2}");
        Console.WriteLine("--- Арифметика ---");
        ComplexNumber sum = number1 + number2;
        Console.WriteLine($"{number1} + {number2} = {sum}");
        ComplexNumber sub = number1 - number2;
        Console.WriteLine($"{number1} - {number2} = {sub}");
        ComplexNumber mult = number1 * number2;
        Console.WriteLine($"{number1} * {number2} = {mult}");
        Console.WriteLine("--- Сравнение ---");
        ComplexNumber number3 = new ComplexNumber(1, 2);
        Console.WriteLine($"Число 3 (копия первого): {number3}");
        Console.WriteLine($"Число 1 == Число 2: {number1 == number2}");
        Console.WriteLine($"Число 1 == Число 3: {number1 == number3}");
        Console.WriteLine($"Число 1 != Число 2: {number1 != number2}");
        //==================================================
        //=================== Домашнее задание 12.2 ===========
        //==================================================
        Book[] library =
        {
            new Book("Властелин Колец", "Толкин", "George Allen & Unwin"),
            new Book("1984", "Оруэлл", "Secker & Warburg"),
            new Book("Гарри Поттер", "Роулинг", "Bloomsbury"),
            new Book("Мастер и Маргарита", "Булгаков", "YMCA Press")
        };
        BookContainer container = new BookContainer(library);
        Console.WriteLine("--- Исходный список ---");
        container.PrintBooks();
        Console.WriteLine("--- По Названию ---");
        container.SortBooks(CompareByTitle);
        container.PrintBooks();
        Console.WriteLine("--- По Автору ---");
        container.SortBooks(CompareByAuthor);
        container.PrintBooks();
        Console.WriteLine("--- По Издательству ---");
        container.SortBooks(CompareByPublisher);
        container.PrintBooks();


    }
}

