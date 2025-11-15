using System;


namespace Method_overLoading
{
    class Matrix
    {
        int a;
        int b;
        int c;
        int d;

        public override string ToString()
        {
            return a + "\t" + b + "\n" + c + "\t" + d;
        }
        public Matrix(int x, int y, int z, int w)
        {
            a = x;
            b = y;
            c = z;
            d = w;
        }

        public static Matrix operator + (Matrix o1, Matrix o2)
        {
            Matrix sum = new Matrix(o1.a + o2.a, o1.b + o2.b, o1.c + o2.c, o1.d + o2.d);
            return sum;
        }
        public static Matrix operator -(Matrix o1, Matrix o2)
        {
            Matrix sub = new Matrix(o1.a - o2.a, o1.b - o2.b, o1.c - o2.c, o1.d - o2.d);
            return sub;
        }
        static void Main(string[] args)
        {
            Matrix m1 = new Matrix(1, 2, 3, 4);
            Matrix m2 = new Matrix(5, 6, 7, 8);
            Matrix m3 = m1 + m2;
            Matrix m4 = m1 - m2;
            Console.WriteLine("Matrix1 \n" + m1);
            Console.WriteLine("Matrix2 \n" + m2);
            Console.WriteLine("Matrix3 \n" + m3);
            Console.WriteLine("Matrix4 \n" + m4);
            Console.ReadKey();
        }
    }
}
