#region Task 1
//1//int [] array = { 5, 4, 6 };
//Console.WriteLine(ArrayElements(new int[] { 5, 4, 6 }) );
//Arrayelements(array) yazmaq yerine bu sekildede yaza bilerik
static int ArrayElements(int[] array)
{
    int sum = 0;
    foreach (int num in array)
        sum += (num);
    return sum;//array element cemini qaytarir

}

//Console.WriteLine(RemoveSpaces("Baki Kubinka"));//funksiyanin isledilmesi
static string RemoveSpaces(string word)
{
    string newWord = "";
    foreach (char ch in word)//string icersiindeki herfler chardi
    {
        if (ch != ' ')//eger herf bosluq deyilse
            newWord += ch;//newWorda elave et
    }
    return newWord;
}

////static void Test()
//{ 
//    Console.WriteLine("HEllo");
//    return;
//    Console.WriteLine("World");//bu kod ise yaddasda saxlanmir cunki returnden sonra gelir
//}//break olmur cunki loop deyil


//int[] result= AddElementToArray(new int[] { 33, 44 }, 55);//funksiyanin isledilmesi
//foreach(int num in result)
//    Console.WriteLine(num);
static int[] AddElementToArray(int[] array, int num)//[33,44],55
{
    int[] newArray = new int[array.Length + 1];// yeni massiv yaradir
    for (int i = 0; i < array.Length; i++)
        newArray[i] = array[i];//kohne massivi yeni massivin icine kopyalayir
    newArray[newArray.Length - 1] = num;//sonuncu elemente yeni ededi elave edir
    return newArray;
}

//PrintArray(new string[] { "Salam", "Necesen" });//funksiyanin isledilmesi
//static void PrintArray(string [] array)
//{
//    foreach(string name in array)

//} 
#endregion


//1.Ədədlər massivindəki bütün elementləri faktorialına yüksəldin
//(məs: { 5, 4, 6} -> { 120, 24, 720 }) methodda yaz

//int[] numbers = { 5, 4, 6 };
//GetFactorialArray(numbers);//funksiyanin isledilmesi

//foreach (int i in GetFactorialArray(numbers))
//{
//    Console.WriteLine(i);
//}
//static int[] GetFactorialArray(int[] arr)
//{
//    int[] factorialArray = new int[arr.Length];
//    int index = 0;
//    foreach (var num in arr)
//    {
//        int resultFactorial = 1;

//        for (int i = 1; i <= num; i++)
//        {
//            resultFactorial =  resultFactorial * i;
//        }

//        factorialArray[index] = resultFactorial;
//        index++;
//    }   
//    return factorialArray;
//}




//2.Ədədlər massivində massivdə olan ən kiçik ədədi çıxardın
//(məs: { 7, 12, 5, 8} -> { 7, 12, 8})
//int[] numbers = { 7, 12, 5, 8 };
//RemoveSmallestElement(numbers);//ctrl + space duzeldir ctrl +k+d butun hamsin duzeldir
static void RemoveSmallestElement(int[] numbers)
{
    int min = numbers[0];
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] < min)
        {
            min = numbers[i];
        }
    }
    for (int j = 0; j < numbers.Length; j++)
    {
        if (numbers[j] != min)
        {
            Console.WriteLine(numbers[j]);
        }
    }
}



//int[] numbers = { 7, 12, 5, 8};
//foreach (int i in NewMin(numbers))
//{
//    Console.WriteLine(i);// 7 12 8
//}
static int[] NewMin(int[] numbers)//return tipli method
{
    int[] resultNumbers = new int[numbers.Length - 1];// yeni massiv yaradir
    int min = numbers[0];
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] < min)
        {
            min = numbers[i];
        }
    }
    int trueCase = 0;// resultNumbersun indexi
    for (int j = 0; j < numbers.Length; j++)
    {
        if (numbers[j] != min)
        {
            resultNumbers[trueCase] = numbers[j];// resultNumbersun icine elave et
            trueCase++;// indexi artir
        }
    }

    return resultNumbers;
}

//3.Verilmiş N və M ədədləri arasında yerləşən palindrom ədədləri tapan proqram yazın.
//foreach (var num in GetPolindrom())
//{
//    Console.WriteLine(num);
//}
static int[] GetPolindrom()
{
    Console.Write("Enter N: ");
    int n = Convert.ToInt32(Console.ReadLine());

    Console.Write("Enter M: ");
    int m = Convert.ToInt32(Console.ReadLine());

    int[] resultArray = new int[m - n];
    int index = 0;
    Console.WriteLine("Palindrome numbers between " + n + " and " + m + ":");

    for (int i = n; i <= m; i++)
    {
        if (IsPalindrome(i))
        {
            resultArray[index] = i;
            index++;
        }
    }
    //11,0,0,0,0,0,0,0,0
    int resultArrayLength = 0;
    foreach (var item in resultArray)
    {
        if (item != 0)
        {
            resultArrayLength++; //nece eded odenen varsa onun sayi olacaq neticede = 3
        }
    }

    int[] finalResultArray = new int[resultArrayLength];

    for (int i = 0; i < resultArrayLength; i++)
    {
        finalResultArray[i] = resultArray[i];
    }



    return finalResultArray;
}


static bool IsPalindrome(int number)
{
    string str = number.ToString();
    string reversed = "";


    for (int i = str.Length - 1; i >= 0; i--)
    {
        reversed += str[i];
    }


    return str == reversed;
}


//4. Verilmiş stringdə ən çox təkrarlanan simvolu və onun sayını tapan proqram yazın.
//var result = MostRepeatedChar("Hello Pb401 Group");
//Console.WriteLine($"Most repeated char: {result.maxChar}, count: {result.count}");

static (char maxChar, int count) MostRepeatedChar(string word)
{
    int maxCount = 0;
    char maxChar = ' ';
    for (int i = 0; i < word.Length; i++)
    {
        int count = 0;
        for (int j = 0; j < word.Length; j++)
        {
            if (word[j] == word[i])
            {
                count++;
            }
        }
        if (count > maxCount)
        {
            maxCount = count;
            maxChar = word[i];
        }
    }
    return (maxChar, maxCount);
}

//5 .Ucbucaqin duzbucaqli ucbucaq olub olmadigini tapan proqram yazin.
//bool isRightAngled = IsRightAngledTriangle(3, 4, 5);
//Console.WriteLine($"Is right angled triangle: {isRightAngled}");
static bool IsRightAngledTriangle(int a, int b, int c)
{
    int[] sides = new int[] { a, b, c };
    Array.Sort(sides);
    int kat1 = sides[0];
    int kat2 = sides[1];
    int hypotenuse = sides[2];
    return (kat1 * kat1 + kat2 * kat2) == (hypotenuse * hypotenuse);
}

//6.Verilmiş sözün ortadakı simvol(lar)ını qaytaran metod
Console.WriteLine(GetMiddleCharacter("Market")); // "rk"
Console.WriteLine(GetMiddleCharacter("Salam"));  // "l"
static string GetMiddleCharacter(string word)
{
    int length = word.Length;
    if (length % 2 == 0)

    {
        return word.Substring((length / 2) - 1, 2);
    }
    else
    {
        return word.Substring(length / 2, 1);
    }
}

//7. verilmish ededin tek reqem cemi
//Console.WriteLine(SumOfOddDigits(37));  // 3 + 7 = 10
static int SumOfOddDigits(int number)
{
    int sum = 0;
    while (number > 0)
    {
        int digit = number % 10;
        if (digit % 2 != 0)
        {
            sum += digit;
        }
        number /= 10;
    }
    return sum;
}


//8.3 reqemli ededin reqemlerini deyisib en boyuk edded almaq
Console.WriteLine(MaxPermutation(296)); // 962
Console.WriteLine(MaxPermutation(114)); // 411
static int MaxPermutation(int number)
{
    int a = number / 100;
    int b = (number / 10) % 10;
    int c = number % 10;

    int max = number;
    int[] permutations = {
        a * 100 + b * 10 + c,
        a * 100 + c * 10 + b,
        b * 100 + a * 10 + c,
        b * 100 + c * 10 + a,
        c * 100 + a * 10 + b,
        c * 100 + b * 10 + a
    };

    foreach (int perm in permutations)
    {
        if (perm > max)
            max = perm;
    }

    return max;
}


