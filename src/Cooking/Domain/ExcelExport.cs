using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Windows;
using Excel = Microsoft.Office.Interop.Excel;
using System.Reflection;
using Cooking.Model;

namespace Cooking.Domain
{
    public static class ExcelExport
    {
        public static void ExportProducts(List<Product> products)
        {
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;
            Excel.Range oRng;

            oXL = new Excel.Application();
            // oXL.Visible = true;

            oWB = (Excel._Workbook)(oXL.Workbooks.Add(Missing.Value));
            oSheet = (Excel._Worksheet)oWB.ActiveSheet;

            oSheet.Cells[1, 1] = "Номер";
            oSheet.Cells[1, 2] = "Наименование продукта";
            oSheet.Cells[1, 3] = "Жиры";
            oSheet.Cells[1, 4] = "Белки";
            oSheet.Cells[1, 5] = "Углеводы";

            oSheet.get_Range("A1", "E1").Font.Bold = true;
            oSheet.get_Range("A1", "E1").VerticalAlignment =
                Excel.XlVAlign.xlVAlignCenter;
            oSheet.get_Range("A1", "E1").HorizontalAlignment =
                Excel.XlHAlign.xlHAlignCenter;

            int i = 2;

            foreach (var p in products)
            {
                oSheet.Cells[i, 1] = p.ProductId;       
                oSheet.Cells[i, 2] = p.ProductName;
                oSheet.Cells[i, 3] = p.Fats;
                oSheet.Cells[i, 4] = p.Proteins;
                oSheet.Cells[i, 5] = p.Carbohydrates;
                i++;
            }

            oSheet.get_Range("C2", $"E{i}")
                  .NumberFormat = "###,###,###";

            oRng = oSheet.get_Range("A1", "E1");
            oRng.EntireColumn.AutoFit();

            var cells = oSheet.get_Range("A1", $"E{i - 1}");

            cells.Borders[Excel.XlBordersIndex.xlInsideVertical]
                .LineStyle = Excel.XlLineStyle.xlContinuous;

            cells.Borders[Excel.XlBordersIndex.xlInsideHorizontal]
                .LineStyle = Excel.XlLineStyle.xlContinuous;

            cells.Borders[Excel.XlBordersIndex.xlEdgeTop]
                .LineStyle = Excel.XlLineStyle.xlContinuous;

            cells.Borders[Excel.XlBordersIndex.xlEdgeRight]
                .LineStyle = Excel.XlLineStyle.xlContinuous;

            cells.Borders[Excel.XlBordersIndex.xlEdgeLeft]
                .LineStyle = Excel.XlLineStyle.xlContinuous;

            cells.Borders[Excel.XlBordersIndex.xlEdgeBottom]
                .LineStyle = Excel.XlLineStyle.xlContinuous;

            string folder = Path.Combine(
                Environment.CurrentDirectory, "Reports");

            Directory.CreateDirectory(folder);

            string fileName =
                $"ExportProducts_{DateTime.Now:yyyyMMdd}.xlsx";

            string path = Path.Combine(folder, fileName);

            oWB.SaveAs(path);
            oWB.Close();
            oXL.Quit();

            MessageBox.Show("Отчет сохранен");
        }
    }
}
