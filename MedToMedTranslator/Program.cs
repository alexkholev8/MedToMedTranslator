using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Data.SqlTypes;
//using System.ComponentModel.DataAnnotations;  // added for test
using System.Text;
using System.IO;    // added for test
using System.Collections;

//using System.Data;      // added for test
//using System.Data.Odbc; // added for test

namespace MedToMedTranslator
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //TEST(); // FOR TEST PURPOSES ONLY
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TransForm());
        }

        static void TEST()  // NEW CONCEPT
        {
            DateTime dtTest = DateTime.Now;
            DateTime dtErro = new DateTime(2032, 1, 25);
            //dtTest = DateTime.Now.AddYears(2).AddMonths(1);
            dtTest = dtTest.AddYears(-120);
            if (dtErro.Year > dtTest.Year)
            {
                int y = dtErro.Year - dtTest.Year;
            }
            else
            {
                int y = dtTest.Year - dtErro.Year;
            }
            // CHECK OF SORTED DICTIONARY : //////////////////////////////
            //SortedDictionary<string, int> testDict = new SortedDictionary<string, int>();
            //testDict.Add("ababa", 1);
            //testDict.Add("galamaga", 2);
            //testDict.Add("תל אביב - יפה", 3);
            //testDict.Add("יהוד מונסון", 4);
            //testDict.Add("ene bene raba", 5);
            //testDict.Add("quinter finter zhaba", 6);
            //testDict.Add("lorem ipsum dolor sit amet", 7);

            //string Key = "תל אביב";
            //int ret = 0, newCode = 0;
            //if (testDict.ContainsKey(Key) && testDict.TryGetValue(Key, out newCode))
            //    ret = newCode;
            //else
            //    ret = testDict.Where(a => a.Key.Contains(Key)).ToDictionary(a => a.Key, a => a.Value).FirstOrDefault().Value;    // added on 01/07/2021
            //testDict.Clear();
            // END CHECK OF SORTED DICTIONARY ////////////////////////////

            // ALGORITM OF RUNTIME SUBFOLDER NUMERATION BY INDEX INCREMENT
            //string nameOfSubfolder = string.Empty;
            //int numOfSubfolder = 0;
            //int[] count = { 1, 4523, 7600, 9999, 10000, 10020, 19999, 20000, 29999, 30000, 79999, 80000 };
            //for (int index = 0; index < count.Length; index++)
            //{
            //    numOfSubfolder = count[index] / 10000;
            //    nameOfSubfolder += string.Format("{0}\t|\t{1}\n", count[index], numOfSubfolder);
            //}
            //MessageBox.Show(nameOfSubfolder.TrimEnd('\n'));

            //string test = string.Format("{0:00000000}", 12);
            //MessageBox.Show(test, "TEST 1");
            //test = test.Substring(test.Length - 3);
            //MessageBox.Show(test, "TEST 2");
            //test = new string('*', 12) + test;
            //MessageBox.Show(test, "TEST 3");

            //EmailAddressAttribute attr = new EmailAddressAttribute();
            //bool isValid = true;
            //string error = null;

            //isValid = attr.IsValid("");
            //error = string.Format(attr.ErrorMessage, "email");
            //isValid = attr.IsValid("ababa@galamaga");
            //error = string.Format(attr.ErrorMessage, "email");
            //isValid = attr.IsValid("ababa@galamaga.com");
            //error = string.Format(attr.ErrorMessage, "email");

            //PhoneAttribute phattr = new PhoneAttribute();
            //isValid = phattr.IsValid("");
            //error = phattr.ErrorMessage;
            //isValid = phattr.IsValid("03-9666059");
            //error = phattr.ErrorMessage;
            //isValid = phattr.IsValid("9666059");
            //error = phattr.ErrorMessage;

            //DateTime date = DateTime.Parse("5020-12-20");
            //string sdate = date.ToShortDateString();
            //date = DateTime.Parse("20-12-3020");
            //sdate = date.ToShortDateString();
            //date = DateTime.Parse("20/12/3020");
            //sdate = date.ToShortDateString();
            //date = DateTime.Parse("3020/12/20");
            //sdate = date.ToShortDateString();
            //sdate = sdate.Replace("/50", "/20").Replace("/40", "/20").Replace("/30", "/20");
            //date = DateTime.Parse(sdate).Date;
            //date = Convert.ToDateTime(sdate).Date;
            //StringBuilder sb = new StringBuilder(date.ToShortDateString());
            //string sdate = sb.Replace("/50", "/20").Replace("/40", "/20").Replace("/30", "/20").ToString();
            //date = DateTime.Parse(sdate).Date;
            //sdate = sdate.Replace("/12/", "/20/");
            //DateTime ddate;
            //ddate = new DateTime();
            //if (!DateTime.TryParse(sdate, out ddate))
            //    MessageBox.Show("ERROR!");
            //else
            //    MessageBox.Show(ddate.ToShortDateString());
            //MessageBox.Show(DateTime.MinValue.ToString(), "TEST");

            //int[] old_code = { 1, 11, 111, 1110, 11110, 111110, 1234567 };
            //for (int item = 0; item < old_code.Length; item++)
            //{
            //    kuku += string.Format("{0:0000000}.tif\n", old_code[item]);
            //}
            //MessageBox.Show(kuku, "TEST");
            //string dir = @"F:\hebetim";
            //string tgtDir = @"F:/hebetim/documents";
            //if (Directory.Exists(dir))
            //{
            //    int old_code = 1;
            //    bool split = false;
            //    List<string> filesList = new List<string>();
            //    string fileNameTemplate = string.Format("{0}.tif", old_code);  // *{0:0000000}.tif
            //    //string fileNameTemplate = string.Format("*{0:0000000}.tif", old_code);

            //    if (split)
            //    {

            //            string dirpath = Path.Combine(dir, "SCANFORM", DocFileTransfer.GetNumeratedSubfolderName(old_code));
            //            if (Directory.Exists(dirpath))
            //            {
            //                string fullpath = Path.Combine(dirpath, fileNameTemplate);
            //                if (File.Exists(fullpath))
            //                    filesList.Add(fullpath);
            //            }
            //    }
            //    else
            //        filesList = Directory.EnumerateFiles(dir, fileNameTemplate, SearchOption.TopDirectoryOnly).ToList();

            //    DocFileTransfer.CreateDirectory(dir, tgtDir, DataLayer.GENERAL_DOC_DIR);

            //    foreach (string file in filesList)
            //    {
            //        FileInfo finfo = new FileInfo(file);
            //        string filename = finfo.Name;
            //        string mark = filename.StartsWith("P") ? filename[0].ToString() : string.Empty;
            //        string tgtFileName = string.Format("{0}{1}.tiff", mark, old_code);
            //        DocFileTransfer.CopyDocumentFile(file, tgtFileName, string.IsNullOrEmpty(mark) ? DataLayer.SCANFORM : DataLayer.PICFORM, old_code);
            //    }

            //}


            /*// =====================================
            if (Directory.Exists(dir))
            {
                string[] DOCMARKS = { "O", "V" };
                string[] LIBMARKS = { "OBL", "REF" };
                List<string> filesList = new List<string>();
                int old_code = 1, counter = 0;
                bool split = true;

                string fileNameTemplate = (old_code.ToString().Length <= 7) ?
                                    string.Format("*{0:0000000}.tif", old_code) :
                                    string.Format("*{0:000000000}.tif", old_code);

                DocFileTransfer.CreateDirectory(dir, tgtDir, DataLayer.GENERAL_DOC_DIR);

                if (split)
                {
                    for (int index = 0; index < DOCMARKS.Length; index++)
                    {
                        string dirpath = Path.Combine(dir, LIBMARKS[index], DocFileTransfer.GetNumeratedSubfolderName(old_code));
                        if (Directory.Exists(dirpath))
                        {
                            string filename = fileNameTemplate.Replace(DataLayer.ASTERISK, DOCMARKS[index]);
                            string fullpath = Path.Combine(dirpath, filename);
                            if (File.Exists(fullpath))
                                filesList.Add(fullpath);
                        }
                    }
                }
                else
                {
                    filesList = Directory.EnumerateFiles(dir, fileNameTemplate, SearchOption.TopDirectoryOnly).ToList();
                }

                foreach (string file in filesList)
                {
                    FileInfo finfo = new FileInfo(file);
                    string filename = finfo.Name;
                    char mark = filename[0];
                    counter++;
                    string tgtFileName = string.Format("{0}{1}_{2}.tiff", mark, old_code, counter);
                    DocFileTransfer.CopyDocumentFile(file, tgtFileName, mark == 'V' ? DataLayer.REFER_DOC : DataLayer.OBLIG_DOC, old_code);
                }

            }
            *///======================================
        }

    }
}
