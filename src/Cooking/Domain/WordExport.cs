using System;
using System.IO;
using System.Reflection;
using System.Windows;
using Word = Microsoft.Office.Interop.Word;
using Cooking.Model;

namespace Cooking.Domain
{
    public static class WordExport
    {
        public static void CreateConsent(User user)
        {
            string templatePath = Path.Combine(
                Environment.CurrentDirectory,
                "Templates",
                "ConsentTemplate.docx");

            string docsFolder = Path.Combine(
                Environment.CurrentDirectory,
                "Docs");

            Directory.CreateDirectory(docsFolder);

            string newFileName =
                $"Согласие_{user.LastName}.docx";

            string newFilePath =
                Path.Combine(docsFolder, newFileName);

            File.Copy(templatePath, newFilePath, true);

            Word.Application app = new Word.Application();
            object filename = newFilePath;
            object missing = Type.Missing;

            string[] finds =
            {
                "{{ФИО}}",
                "{{ДОКУМЕНТ}}",
                "{{АДРЕС}}",
                "{{ДЕНЬ}}",
                "{{МЕСЯЦ}}",
                "{{ГОД}}",
                "{{ПОДПИСЬ}}",
                "{{РАСШИФРОВКА}}"
            };

            string[] data =
            {
                $"{user.LastName} {user.FirstName} {user.Patronymic}",
                "Паспорт гражданина РФ",
                user.Address,
                DateTime.Now.Day.ToString(),
                DateTime.Now.ToString("MMMM"),
                DateTime.Now.Year.ToString(),
                user.LastName,
                $"{user.LastName} {user.FirstName} {user.Patronymic}"
            };

            Word.Document doc;

            for (int i = 0; i < finds.Length; i++)
            {
                doc = app.Documents.Open(filename, missing, missing);
                app.Selection.Find.Execute(
                    finds[i],
                    missing, missing, missing, missing,
                    missing, missing, missing, missing,
                    data[i]);

                doc.Save();
                doc.Close();
            }

            app.Quit();

            MessageBox.Show("Договор сохранен");
        }
    }
}
