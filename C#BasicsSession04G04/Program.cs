using System.Text;

namespace C_BasicsSession04G04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region String 
            ////String Declaration
            //string Str01 = "Hello World";//Literal
            //string Str02 = new string('*', 5);//Counstructor
            //string Str03 = string.Empty;//Empty String
            //string Str04 = ""; //Also Empty
            ////---------------------
            ////String Concatination
            //string First = "Hello";
            //string Second = "World";
            ////--------------------
            //string Concat01 = First + "" + Second;//+ Operator
            //string Concat02 = string.Concat(First, " ", Second);//Concat Method
            //string Concat03 = $"{First} {Second}";// string Interpolation
            //string Concat04 = string.Format("{0} {1}", First, Second);
            ////------------------
            ////Verbatim Strings
            ////string Path = "F:\\Route\\Route C45\\Recordings\\G02";
            //string Path = @"F:\Route\Route C45\Recordings\G02";
            #endregion
            #region String Immutability
            #region Example 01
            ////string Original = "Hello";
            ////string Modified = Original.ToUpper();
            ////Console.WriteLine(Original);
            ////Console.WriteLine($"Original Hash Code= {Original.GetHashCode()}");
            ////Console.WriteLine(Modified);
            ////Console.WriteLine($"Modified Hash Code= {Modified.GetHashCode()}");
            ////------------------------------------
            //// String Interning
            //string S1 = "Hello";
            //string S2 = "Hello";
            //string S3 = new string("Hello".ToCharArray());
            ////-------------------------
            //Console.WriteLine($"S1 Hash Code:{S1.GetHashCode()}");
            //Console.WriteLine($"S2 Hash Code:{S2.GetHashCode()}");
            //Console.WriteLine($"S3 Hash Code:{S3.GetHashCode()}");
            ////------------------------
            //Console.WriteLine($"ReferenceEqual(S1,S2):{object.ReferenceEquals(S1,S2)}");
            //Console.WriteLine($"S1.Equals(S2):{S1.Equals(S2)}");
            //Console.WriteLine($"ReferenceEqual(S2,S3):{object.ReferenceEquals(S2, S3)}");
            //Console.WriteLine($"S2.Equals(S3):{S2.Equals(S3)}");
            //Console.WriteLine($"ReferenceEqual(S1,S3):{object.ReferenceEquals(S1, S3)}");
            //Console.WriteLine($"S1.Equals(S3):{S1.Equals(S3)}");

            #endregion
            #region Example 02
            //string Name01 = "Omar";// Same Object
            //string Name02 = Name01;// Same Object
            //Console.WriteLine($"Name01{Name01}");
            //Console.WriteLine($"Name01 Hash Code{Name01.GetHashCode()}");

            //Console.WriteLine($"Name02{Name02}");
            //Console.WriteLine($"Name02 Hash Code{Name02.GetHashCode()}");
            //Name02 = "Ali";
            //Console.WriteLine("After Change");
            //Console.WriteLine($"Name01{Name01}");
            //Console.WriteLine($"Name01 Hash Code{Name01.GetHashCode()}");

            //Console.WriteLine($"Name02{Name02}");
            //Console.WriteLine($"Name02 Hash Code{Name02.GetHashCode()}");
            #endregion
            #endregion
            #region StringBuilder
            #region Example 01
            //StringBuilder Sb = new StringBuilder();
            //Sb.Append("Hello");
            //Sb.Append(' ');
            //Sb.Append("World");
            //string Result = Sb.ToString();
            //Console.WriteLine(Result);
            #endregion
            #region Example 02
            //// String Concatination
            //var Watch01 = System.Diagnostics.Stopwatch.StartNew();
            //string StringResult = "";
            //for(int i =0;i<10000;i++)
            //{
            //    StringResult += "A";
            //}
            //Watch01.Stop();
            ////---------------------
            ////String Builder
            //var Watch02 = System.Diagnostics.Stopwatch.StartNew();
            //StringBuilder StringBuilderResult = new StringBuilder();
            // for(int i =0;i<10000;i++)
            //{
            //    StringBuilderResult.Append("A");

            //}
            //string Final = StringBuilderResult.ToString();
            //Watch02.Stop();
            ////------------------
            //Console.WriteLine("10,000 Concatenations");
            //Console.WriteLine($"String(+):{Watch01.ElapsedMilliseconds}ms");
            //Console.WriteLine($"StringBuilder:{Watch02.ElapsedMilliseconds}ms");

            #endregion
            #region Example 03
            //StringBuilder Name01 = new StringBuilder("Rana");
            //StringBuilder Name02 = Name01;
            //Console.WriteLine($"Name01:{Name01}");
            //Console.WriteLine($"Name02:{Name02}");
            //Name02.Append("Hatem");
            //Console.WriteLine("After Change");
            //Console.WriteLine($"Name01:{Name01}");
            //Console.WriteLine($"Name02:{Name02}");
            #endregion
            #endregion
            #region String Formatting
            //string Name = "Sara"; int Age = 24; double Salary=50000.45;
            //// Name Is Sara , Age=24, Salary = $50000.45
            //// Method:1- (Concatenation)+
            ////string Result01 = "Name" + "Is" + Name + ",Age" + Age + ",Salary= " + Salary;
            ////Console.WriteLine(Result01);

            ////Method:2- String Interpolation
            ////string Result02 = $"Name Is :{Name},Age = {Age},Salary= {Salary}";
            ////Console.WriteLine(Result02);

            ////Method 3:- Composite Formating
            //string Result03 = string.Format("Name Is {0},Age:{1},Salary:{2}", Name, Age, Salary);
            //Console.WriteLine(Result03);
            #endregion
            #region if / else: Best
            #region Example 01
            //int TestScore = 45;
            //if(TestScore>=50)
            //    Console.WriteLine("Pass\n");
            //else
            //    Console.WriteLine("Fail\n");



            #endregion
            #region Example 02
            //int Grade = 75;
            //if(Grade>=90)
            //    Console.WriteLine("A");
            //else if (Grade>=80)
            //    Console.WriteLine("B");
            //else if (Grade>=70)
            //    Console.WriteLine("C");
            // else if (Grade>=60)
            //    Console.WriteLine("D");
            //else
            //    Console.WriteLine("F");


            #endregion
            #region Example 03
            //bool HasLicense = true;
            //int DriverAge = 25;
            //if(HasLicense)
            //{
            //    if(DriverAge>=18)
            //        Console.WriteLine("You Can Drive");
            //    else
            //    {
            //        Console.WriteLine(" Too Young To Drive");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Sorry You Need A License");
            //}
            #endregion
            #endregion
            #region Common Logical Operators in Conditions
            //int PersonAge = 25;
            //bool HasMemberShip = true;
            //// And
            //if(PersonAge>=18 &&HasMemberShip)
            //{
            //    Console.WriteLine("Can Access Members");
            //}

            // Or
            //bool IsWeekend = true;
            //bool IsHoliday = true;
            //if(IsWeekend || IsHoliday)
            //{
            //    Console.WriteLine("No Work Today");
            //}

            // Combined Conditions
            //int Temp = 25;
            //if(Temp>=20 && Temp<=30)
            //{
            //    Console.WriteLine($"Weather Is Good The Temp:{Temp}");
            //}
            #endregion
            #region Switch
            #region Example 01
            //// Jupm Table Will Be Created By Compiler  For Switch Statement
            //int DayNumber = 3;
            //switch (DayNumber)
            //{
            //    case 1:
            //        Console.WriteLine("Sunday");
            //        break;
            //    case 2:
            //        Console.WriteLine("Monday");
            //        break;
            //    case 3:
            //        Console.WriteLine("Teusday");
            //        break;
            //    case 4:
            //        Console.WriteLine("Wednesday");
            //        break;
            //    case 5:
            //        Console.WriteLine("Thrusday");
            //        break;
            //    case 6:
            //    case 7:
            //        Console.WriteLine("Weekend");
            //        break;
            //    default:
            //        Console.WriteLine("Sorry Invalid Day");
            //        break;
            //}
            #endregion
            #region Example 02
            //// Clr Will Use Lineaer Branching (If/Else) No Jump Table
            //string Command = "stop";
            // switch (Command.ToLower())
            //{
            //    case "start":
            //        Console.WriteLine("Starting The System");
            //        break;

            //    case "stop":
            //        Console.WriteLine("Stopping The System");
            //        break;

            //    case "restart":
            //        Console.WriteLine("Restarting The System");
            //        break;
            //    default:
            //        Console.WriteLine("UnKnown Command");
            //        break;
            //}
            #endregion
            #region Example 03
            //int Month = 4;
            //string Season = Month switch
            //{
            //    12 or 1 or 2 => "Winter",
            //    3 or 4 or 5 => "Spring",
            //    6 or 7 or 8 => "Summer",
            //    9 or 10 or 11 => "Autumn",
            //    _ => "Invalid Month"
            //};
            //Console.WriteLine($"Result = {Season}");
            #endregion
            #endregion
            #region Switch Vs If
            //int errorCode = 404;
            //// Jump Table May Be Created By the Compiler For switch Statement
            //// If There Are Fewer Than 3 Cases, No Jump Table Is Generated, It Behave
            //// Like An If Else 
            //// Seeing A jump Table In Il Does Not  Guranate It Will Be  Used At RunTime
            //// The Jit Compiler  My Still Decide To Implement  It Differently  Based On
            //// Optimization

            // switch(errorCode)
            //{
            //    case 400: Console.WriteLine("Bad Request"); break;
            //    case 401: Console.WriteLine("UnAuthorized"); break;
            //    case 403: Console.WriteLine("Forbidden"); break;
            //    case 404: Console.WriteLine("Not Found"); break;
            //    default: Console.WriteLine("UnKnown Error"); break;
            //}
            ////-----------------------
            //if(errorCode==400)
            //{
            //    Console.WriteLine("Bad Request");
            //}
            // else if (errorCode==401)
            //{
            //    Console.WriteLine("UnAuthorized");
            //}
            //else if (errorCode == 403)
            //{
            //    Console.WriteLine("Forbidden");
            //}
            //else if (errorCode == 404)
            //{
            //    Console.WriteLine("Not Found");
            //}
            //else
            //{
            //    Console.WriteLine(" UnKnown Error");
            //}
            #endregion
            #region for Loop
            // Basic For Loop
            //                 // 0 1  2  3
            //int[] Numbers = { 1, 2, 3, 4 };
            //for(int i=1;i<Numbers.Length;i++)
            //{
            //    Console.WriteLine(Numbers[i]);
            //}
            //Console.WriteLine("\n");

            //-----------------------
            //Counting Down
            //for(int i=5;i>=1;i--)
            //{
            //    Console.WriteLine(i+"");
            //}
            //-------------------
            // Nested For Loop
            // for(int i=1;i<=3;i++)
            //{
            //    for(int j=1;j<=3;j++)
            //    {
            //        Console.WriteLine($" i*j:{i*j}");
            //    }
            //}
            #endregion
            #region For-Each
            // Array Iteration
            //int[] Numbers = { 10, 20, 30, 40, 50 };
            //foreach(int n in Numbers)
            //{
            //    Console.WriteLine(n+"");
            //}
            //Console.WriteLine("\n");

            //-----------------
            //string Word = "Hello";
            //foreach( char C in Word)
            //{
            //    Console.WriteLine(C);
            //}
            //Console.WriteLine("\n");
            #endregion
            #region while vs do-while
            #region Do- While
            //bool IsParsed; int Number;
            //do
            //{
            //    Console.WriteLine(" Please Enter An Even Number");
            //    IsParsed = int.TryParse(Console.ReadLine(), out Number);
            //} while (Number % 2 == 1 || !IsParsed);
            //Console.WriteLine($"Number = {Number}");

            #endregion
            #region While
            //Console.WriteLine("Please Enter A Number");
            //bool IsParsed = int.TryParse(Console.ReadLine(), out int Number);
            //if(IsParsed)
            //{
            //    while(Number<=10)
            //    {
            //        // Body
            //        Console.WriteLine(Number);
            //        // Reapet
            //        Number++;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid Number");
            //}
            #endregion
            #endregion
            #region Jump Statements

            #region Example 01
            //int[] searchArray = { 5, 12, 8, 25, 7, 30 };
            //int target = 25;
            //int foundIndex = -1;

            //for (int i = 0; i < searchArray.Length; i++)
            //{
            //	if (searchArray[i] == target)
            //	{
            //		foundIndex = i;
            //		break; // Found it, no need to continue
            //	}
            //} 
            #endregion

            #region Example 02

            //for (int i = 1; i <= 10; i++)
            //{
            //	if (i == 6)
            //		break;
            //	Console.Write(i + " ");
            //}
            //Console.WriteLine("(stopped at 6)\n");

            #endregion

            #region Example 03

            //for (int i = 1; i <= 10; i++)
            //{
            //	if (i % 2 == 0)
            //		continue;
            //	Console.Write(i + " ");
            //}

            //Console.WriteLine("only odd numbers");

            #endregion

            #endregion



        }
    }
}
