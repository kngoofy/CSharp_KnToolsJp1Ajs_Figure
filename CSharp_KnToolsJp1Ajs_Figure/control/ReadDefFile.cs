// using System;
// using System.ComponentModel;
// using System.IO;
// using System.Linq.Expressions;
using CSharp_KnToolsJp1Ajs_Figure.model;

namespace CSharp_KnToolsJp1Ajs_Figure.control;

public class ReadDefFile
{
    // --------------------------------------------------------------
    // jp1ajs 定義ファイルを読み込んで解析
    // UnitBlockのListに組み立て、リターンする
    // --------------------------------------------------------------
    public static List<UnitBlock> ReadFileBuildUnitBlock(string input)
    {
        // jp1ajs のajsprint 出力ファイル
        string file = input;
        // string file = @"G:\02.Kazu-Development\24.CSharp\CSharp_KnToolsJp1Ajs_Figure\CSharp_KnToolsJp1Ajs_Figure\testdata\jp1ajs.txt";

        // UnitBlockのList
        var unitBlockList = new List<UnitBlock>();
        // Unit解析用UnitBlockのスタック
        var unitBlockStack = new Stack<UnitBlock>();

        // 文字列の分解用セパレータ
        char[] separators = ['=', ',', ';', ':'];

        // ブロックレベルのカウント
        int level = 0;

        // Unit解析Blockを生成 まずrootを初期ベースとして プッシュ
        var unitBlock = new UnitBlock
        {
            UnitName = "root",
            UnitAbsoluteName = ""
        };
        unitBlockStack.Push(unitBlock with { });

        //------------------------------------------------------------------------
        // ファイルの一行を読み込むループ
        //------------------------------------------------------------------------
        foreach (var line in File.ReadLines(file))
        {
            // -------------------------------------------------------------------
            // Unit定義の検出　"unit="を含む行
            // -------------------------------------------------------------------
            if (line.Contains("unit="))
            {
                // unit=Unit名,パーミッション,JP1ユーザ名,リソースグループを分解
                string[] items = line.Split(separators);
                // Unit名をセット
                unitBlock.UnitName = items[1];
                // UnitのAttributeをセット
                unitBlock.PermissionMode = items[2];
                unitBlock.Jp1UserName = items[3];
                unitBlock.Jp1ResourcesGroup = items[4];

                continue;
            }

            // -------------------------------------------------------------------
            // Unit定義の開始 '{'}
            // -------------------------------------------------------------------
            if (line.Contains('{'))
            {
                // Unitの入れ子レベルカウント
                level++;
                unitBlock.level = level;

                // 親Unit名をセット 現在のスタックからユニット名を
                unitBlock.ParentUnitName = unitBlockStack.Peek().UnitName;
                // 絶対Unit名をPushで組み立て　現在のスタックトップから
                unitBlock.UnitAbsoluteName = unitBlockStack.Peek().UnitAbsoluteName + "/" + unitBlock.UnitName;

                // Listの初期化
                unitBlock.ContentLines = [];
                unitBlock.Children = [];

                // ユニットをスタックにプッシュする
                unitBlockStack.Push(unitBlock with { });

                // 子供に追加
                unitBlockStack.ElementAt(1).Children.Add(unitBlockStack.Peek());

                continue;
            }

            // -------------------------------------------------------------------
            // Unit定義の終わり '}'
            // -------------------------------------------------------------------
            if (line.Contains('}'))
            {
                // スタックのトップをポップする前に、リストに追加
                unitBlockList.Add(unitBlockStack.Peek() with { });
                ;
                // トップをポップしてレベルを下げる
                unitBlockStack.Pop();
                ;

                level--;
                continue;
            }

            // -------------------------------------------------------------------
            // Unit定義の種別 "ty="
            // -------------------------------------------------------------------
            if (line.Contains("ty="))
            {
                string[] items = line.Split(separators);
                unitBlock.UnitType = items[1];
                unitBlockStack.Peek().UnitType = items[1];
            }

            // -------------------------------------------------------------------
            // 他の行 Unitのコンテント
            // -------------------------------------------------------------------
            unitBlockStack.Peek().ContentLines.Add(line);

        }

        foreach (var r in unitBlockList)
        {
            // Console.WriteLine(r);
            ;
        }
        return unitBlockList;
    }

}
