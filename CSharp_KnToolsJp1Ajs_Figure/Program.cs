using System;
using System.IO;
using CSharp_KnToolsJp1Ajs_Figure.control;
using CSharp_KnToolsJp1Ajs_Figure.excel;

namespace CSharp_KnToolsJp1Ajs_Figure
{
	class Program
	{
		static void Main()
		{
			// string file = @"G:\02.Kazu-Development\24.CSharp\CSharp_KnToolsJp1Ajs_Figure\CSharp_KnToolsJp1Ajs_Figure\testdata\jp1ajs.txt";
			// foreach (var line in File.ReadLines(file))
			// {
			// 	Console.WriteLine(line);
			// }

			string file = @"G:\02.Kazu-Development\24.CSharp\CSharp_KnToolsJp1Ajs_Figure\CSharp_KnToolsJp1Ajs_Figure\testdata\jp1ajs.txt";

			var unitBlockList = ReadDefFile.ReadFileBuildUnitBlock(file);

			// BuildUnitList.filterNetUnit(unitBlockList);

			SampleUpdateExcel.testExcel();
		}
	}
}
