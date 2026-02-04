using System;
using CSharp_KnToolsJp1Ajs_Figure.model;


namespace CSharp_KnToolsJp1Ajs_Figure.control;

public class BuildUnitList
{
    public static void filterNetUnit(List<UnitBlock> unitBlockList)
    {

        var selectUnit = unitBlockList.Where(n => n.UnitType == "n");

        foreach (var unit in selectUnit)
        {
            Console.WriteLine(unit);
        }
    }
}
