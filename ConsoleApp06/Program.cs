using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //①・配列を宣言 ：　”aaa”, “bbb”, “ccc”, “ddd”, “abc”
            //・「Contains」を使用し、「”aaa”」が配列の要素に含まれているかを確認し、
            //入っていれば「含んでいます」
            //入っていなければ「含んでいません」をコンソールに出力してください。

            string[] words = { "aaa", "bbb", "ccc", "ddd", "abc" };
            words.Contains("aaa");
            if (words.Length > 0)
            {
                Console.WriteLine("「含んでいます」");
            }
            else
            {
                Console.WriteLine("「含んでいません」");
            }







            //②・string型のList「bird」を作成してください。
            //・「bird」に「crow」「sparrow」「swallow」「pigeon」を追加してください。
            //・「sparrow」を削除してください。
            //・「1」で指定して1番目のデータを削除してください。
            //・リストの項目をすべてforeach文でコンソールに出力してください

            List<string> bird = new List<string>();
            bird.Add("crow");
            bird.Add("sparrow");
            bird.Add("swallow");
            bird.Add("pigeon");
            bird.Remove("sparrow");
            bird.RemoveAt(1);
                foreach (string birds in bird) {
                Console.WriteLine(birds);
            }



        }
    }
}

