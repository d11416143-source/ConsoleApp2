using System;

class Program
{
    static void Main()
    {
        // 整數型別
        int a = 10;
        int b = -5;
        uint c = 100u;
        long d = 1234567890L;
        ulong e = 12345678901234567890UL;
        short f = 32767;
        ushort g = 65535;

        // 浮點型別
        float h = 3.14f;
        double i = 2.71828;
        decimal j = 123.456m;

        // 字元型別
        char k = 'A';
        char l = '\n';

        // 字串型別
        string m = "Hello";
        string n = "World";
        string o = m + " " + n;

        // 布林型別
        bool p = true;
        bool q = false;

        // 物件型別
        object r = 123;
        object s = "Test";

        // 陣列型別
        int[] t = { 1, 2, 3, 4, 5 };
        string[] u = { "A", "B", "C" };

        // Nullable 型別
        int? v = null;
        double? w = 3.14;

        // 常數
        const int x = 100;
        const string y = "Constant";

        // 型別轉換
        double z = a; // int 轉 double
        int aa = (int)h; // float 轉 int

        // 變數命名規則
        int studentAge = 20;
        string studentName = "John";

        // 變數作用域
        {
            int innerScope = 99;
            Console.WriteLine(innerScope);
        }

        // 變數初始化
        int bb;
        bb = 50;

        // 輸出各種型別
        Console.WriteLine($"int: {a}, uint: {c}, long: {d}, ulong: {e}, short: {f}, ushort: {g}");
        Console.WriteLine($"float: {h}, double: {i}, decimal: {j}");
        Console.WriteLine($"char: {k}, char(newline): {l}");
        Console.WriteLine($"string: {m}, string: {n}, string(concat): {o}");
        Console.WriteLine($"bool: {p}, bool: {q}");
        Console.WriteLine($"object(int): {r}, object(string): {s}");
        Console.WriteLine($"array(int[]): {string.Join(",", t)}");
        Console.WriteLine($"array(string[]): {string.Join(",", u)}");
        Console.WriteLine($"nullable int: {v}, nullable double: {w}");
        Console.WriteLine($"const int: {x}, const string: {y}");
        Console.WriteLine($"type conversion double: {z}, type conversion int: {aa}");
        Console.WriteLine($"studentAge: {studentAge}, studentName: {studentName}");
        Console.WriteLine($"bb: {bb}");

        // 其他資料型別
        byte cc = 255;
        sbyte dd = -128;
        Console.WriteLine($"byte: {cc}, sbyte: {dd}");

        // 使用 var 自動型別推斷
        var ee = 123;
        var ff = "auto type";
        Console.WriteLine($"var int: {ee}, var string: {ff}");

        // 使用 dynamic 型別
        dynamic gg = "Dynamic type";
        Console.WriteLine($"dynamic: {gg}");

        // 列舉型別
        DayOfWeek hh = DayOfWeek.Friday;
        Console.WriteLine($"enum: {hh}");

        // 結構型別
        DateTime ii = DateTime.Now;
        Console.WriteLine($"struct DateTime: {ii}");

        // 參考型別與值型別
        int jj = 1;
        int kk = jj;
        kk = 2;
        Console.WriteLine($"value type: {jj}, {kk}");

        string ll = "abc";
        string mm = ll;
        mm = "def";
        Console.WriteLine($"reference type: {ll}, {mm}");

        // 變數運算
        int nn = 5 + 3;
        double oo = 10.0 / 3.0;
        Console.WriteLine($"int運算: {nn}, double運算: {oo}");

        // 變數比較
        bool pp = a > b;
        Console.WriteLine($"比較: {pp}");

        // 變數遞增遞減
        int qq = 10;
        qq++;
        qq--;
        Console.WriteLine($"遞增遞減: {qq}");

        // 變數交換
        int rr = 1, ss = 2;
        int temp = rr;
        rr = ss;
        ss = temp;
        Console.WriteLine($"交換: rr={rr}, ss={ss}");

        // 變數預設值
        int uu = default;
        bool vv = default;
        Console.WriteLine($"預設值 int: {uu}, bool: {vv}");

        // 變數範圍
        Console.WriteLine($"int範圍: {int.MinValue} ~ {int.MaxValue}");
        Console.WriteLine($"double範圍: {double.MinValue} ~ {double.MaxValue}");

        // 變數格式化
        double ww = 123.456789;
        Console.WriteLine($"格式化: {ww:F2}");

        // 變數判斷
        if (p)
            Console.WriteLine("p 為 true");
        else
            Console.WriteLine("p 為 false");

        // 變數空值判斷
        if (v == null)
            Console.WriteLine("v 為 null");

        // 變數型別判斷
        Console.WriteLine($"型別: {a.GetType()}");

        // 變數宣告多個
        int xx = 1, yy = 2, zz = 3;
        Console.WriteLine($"{xx}, {yy}, {zz}");

        // 變數命名不可用關鍵字
        // int int = 5; // 錯誤

        // 變數命名區分大小寫
        int StudentID = 1;
        int studentid = 2;
        Console.WriteLine($"{StudentID}, {studentid}");

        // 變數命名不可包含空白
        // int my variable = 5; // 錯誤

        // 變數命名不可以數字開頭
        // int 1abc = 5; // 錯誤

        // 變數命名可用底線
        int _score = 100;
        Console.WriteLine(_score);

        // 變數命名可用Unicode
        int 分數 = 90;
        Console.WriteLine(分數);

        // 變數命名可用@前綴
        int @class = 5;
        Console.WriteLine(@class);

        // 變數命名可用$前綴 (字串插值)
        string name = "Mary";
        Console.WriteLine($"Hello, {name}");

        // 變數命名可用_開頭
        int _id = 123;
        Console.WriteLine(_id);

        // 變數命名可用多個底線
        int __value = 456;
        Console.WriteLine(__value);

        // 變數命名可用大寫
        int MAX_VALUE = 999;
        Console.WriteLine(MAX_VALUE);

        // 變數命名可用小寫
        int min_value = 1;
        Console.WriteLine(min_value);

        // 變數命名可用混合大小寫
        int StudentScore = 88;
        Console.WriteLine(StudentScore);

        // 變數命名可用駝峰式
        int studentScore = 77;
        Console.WriteLine(studentScore);

        // 變數命名可用底線分隔
        int student_score = 66;
        Console.WriteLine(student_score);

        // 變數命名可用Pascal式
        int StudentScorePascal = 55;
        Console.WriteLine(StudentScorePascal);

        // 變數命名可用Snake式
        int student_score_snake = 44;
        Console.WriteLine(student_score_snake);

        // 變數命名可用Kebab式 (不建議)
        // int student-score = 33; // 錯誤

        // 變數命名可用匈牙利式
        int iCount = 22;
        Console.WriteLine(iCount);

        // 變數命名可用縮寫
        int cnt = 11;
        Console.WriteLine(cnt);

        // 變數命名可用全名
        int studentTotalScore = 100;
        Console.WriteLine(studentTotalScore);

        // 變數命名可用簡短
        int shortVar = 5;
        Console.WriteLine(shortVar);

        // 變數命名可用長名
        int studentFinalExamScore = 95;
        Console.WriteLine(studentFinalExamScore);

        // 變數命名可用描述性
        int numberOfStudents = 30;
        Console.WriteLine(numberOfStudents);

        // 變數命名可用動詞
        int getScore = 80;
        Console.WriteLine(getScore);

        // 變數命名可用名詞
        int score = 70;
        Console.WriteLine(score);

        // 變數命名可用形容詞
        int highScore = 100;
        Console.WriteLine(highScore);

        // 變數命名可用副詞
        int veryHighScore = 120;
        Console.WriteLine(veryHighScore);

        // 變數命名可用數字
        int score1 = 60;
        int score2 = 70;
        Console.WriteLine($"{score1}, {score2}");

        // 變數命名可用多語言
        int 分數Chinese = 80;
        Console.WriteLine(分數Chinese);
    }
}
