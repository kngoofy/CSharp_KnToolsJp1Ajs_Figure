using System;

namespace CSharp_KnToolsJp1Ajs_Figure.model;

public class UnitNet
{

    // -------------------
    // プロパティ
    // -------------------
    public string UnitAbsoluteName { get; set; } = "";  // ユニットの絶対パス名（例: /親/子/孫）
    public string UnitName { get; set; } = "";          // ユニット名
    public string ParentUnitName { get; set; } = "";    // 親ユニット名
    public string PermissionMode { get; set; } = "";    // パーミッションモード（例: 0000, 0755など）
    public string Jp1UserName { get; set; } = "";       // JP1ユーザー名（実行権限を持つユーザー）
    public string Jp1ResourcesGroup { get; set; } = ""; // JP1リソースグループ名（アクセス制御用）
    public List<string> ContentLines = [];              // ブロック内のコンテンツ（各行のスライス）
    public List<UnitBlock> Children = [];               // 子供のUnitBlock
    public string UnitType { get; set; } = "";          // Unitの種別
    public int level { get; set; } = 0;                 // Unitのネストレベル

    // -------------------
    // コンストラクタ
    // -------------------
    public UnitNet()
    {
        ;
    }

}
