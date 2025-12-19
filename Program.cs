using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course20_FuncDelegateWithLambdaWxprition
{
    internal class Program
    {
        static void ExecuteOperation(int x , int y , Func<int,int,int> Operation)
        {
            int Result = Operation(x,y);
            Console.WriteLine("The result is : {0} ",Result);
        }
        static void Main(string[] args)
        {

             Func<int, int, int> Add = (x, y) => x + y;
             Func<int, int, int> Sub = (x, y) => x - y;

            ExecuteOperation(1,2,Add);
            ExecuteOperation(1, 2, Sub);

            Console.ReadKey();
        }
    }
}
