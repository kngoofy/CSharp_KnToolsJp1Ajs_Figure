
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.Office.Core;
using Windows.Networking.NetworkOperators;

namespace CSharp_KnToolsJp1Ajs_Figure.excel;

public class SampleUpdateExcel
{

    public static void testExcel()
    {

        var app = new Excel.Application();
        var book = app.Workbooks.Add();
        var sheet = (Excel.Worksheet)book.ActiveSheet;

        // 図形を2つ作成
        var shape1 = sheet.Shapes.AddShape(
            Microsoft.Office.Core.MsoAutoShapeType.msoShapeRectangle,
            50, 50, 100, 50);

        var shape2 = sheet.Shapes.AddShape(
            Microsoft.Office.Core.MsoAutoShapeType.msoShapeRectangle,
            250, 200, 100, 50);

        // コネクタ（直線）を作成
        var connector = sheet.Shapes.AddConnector(
            Microsoft.Office.Core.MsoConnectorType.msoConnectorStraight,
            0, 0, 0, 0);

        // コネクタを図形に接続
        connector.ConnectorFormat.BeginConnect(shape1, 3); // 1 = 接続ポイント
        connector.ConnectorFormat.EndConnect(shape2, 1);

        // ★ 矢印を付ける（終端）
        connector.Line.EndArrowheadStyle = MsoArrowheadStyle.msoArrowheadTriangle;

        // コネクタの線の太さ・色など
        connector.Line.Weight = 3.0f;
        connector.Line.ForeColor.RGB = System.Drawing.Color.Blue.ToArgb();

        app.Visible = true;

        string path = @"C:\temp\sample.xlsx";
        book.SaveAs(path);

        // 後処理
        book.Close();
        app.Quit();

    }
}

