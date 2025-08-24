using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Data; // added on 12/09/2021
using System.Data.Odbc; // added on 12/09/2021

namespace MedToMedTranslator
{
    class DocFileTransfer
    {
        private static string targetDirectory { get; set; }
        private static string sourceDirectory { get; set; }

        internal protected static bool IsSourceFileExist(string fileName, string srcDirectory)
        {
            string fullFileName = Path.Combine(srcDirectory, fileName);
            return File.Exists(fullFileName);
        }

        internal protected static bool CreateDirectory(string srcDirectory, string tgtDirectory, string subDirectory = null)
        {
            bool status = true;
            string errorMsg = null;
            sourceDirectory = srcDirectory;
            targetDirectory = string.IsNullOrEmpty(subDirectory) ? tgtDirectory : Path.Combine(tgtDirectory, subDirectory);

            try
            {
                if (!Directory.Exists(targetDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                }
            }
            catch (PathTooLongException ex)
            {
                errorMsg = ex.Message;
            }
            catch (DirectoryNotFoundException ex)
            {
                errorMsg = ex.Message;
            }
            catch (IOException ex)
            {
                errorMsg = ex.Message;
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    status = false;
                    string error = string.Format("Failed to create or open directory {0}:\n{1}", targetDirectory, errorMsg);
                    DataLayer.Update_Error_File(errorMsg);
                    MessageBox.Show(errorMsg, DataLayer.DEST_DIR_CREATION_ERROR);
                }
            }

            return status;
        }

        // overloaded function added on 06/04/2021 : //////
        internal protected static bool CreateDirectory(string tgtDirectory)
        {
            bool status = true;
            string errorMsg = null;

            try
            {
                if (!Directory.Exists(tgtDirectory))
                {
                    Directory.CreateDirectory(targetDirectory);
                }
            }
            catch (PathTooLongException ex)
            {
                errorMsg = ex.Message;
            }
            catch (DirectoryNotFoundException ex)
            {
                errorMsg = ex.Message;
            }
            catch (IOException ex)
            {
                errorMsg = ex.Message;
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    status = false;
                    string error = string.Format("Failed to create or open directory {0}:\n{1}", tgtDirectory, errorMsg);
                    DataLayer.Update_Error_File(errorMsg);
                    MessageBox.Show(errorMsg, DataLayer.DEST_DIR_CREATION_ERROR);
                }
            }

            return status;
        }
        // end overloaded function added on 06/04/2021 ////

        internal protected static bool WriteBinaryFile(int fileNum, byte[] bytData)
        {
            bool status = true;
            string errorMsg = null, subfolder = GetSubfolderNameByFileNumber(fileNum), fileName;
            if (string.IsNullOrEmpty(subfolder))
                return false;

            fileName = Path.Combine(subfolder, string.Format("{0}.doc", fileNum));

            if (bytData != null)
            {
                try
                {
                    using (FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write))
                    {
                        //FileStream fs = new FileStream(fileName, FileMode.OpenOrCreate, FileAccess.Write);
                        BinaryWriter br = new BinaryWriter(fs);
                        br.Write(bytData);
                        //fs.Dispose();
                    }
                }
                catch (PathTooLongException ex)
                {
                    errorMsg = ex.Message;
                }
                catch (DirectoryNotFoundException ex)
                {
                    errorMsg = ex.Message;
                }
                catch (FileNotFoundException ex)
                {
                    errorMsg = ex.Message;
                }
                catch (IOException ex)
                {
                    errorMsg = ex.Message;
                }
                catch (Exception ex)
                {
                    errorMsg = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(errorMsg))
                    {
                        status = false;
                        string error = string.Format("Failed to create or write file {0}:\n{1}", fileName, errorMsg);
                        DataLayer.Update_Error_File(errorMsg);
                        MessageBox.Show(errorMsg, DataLayer.DEST_DIR_CREATION_ERROR);
                    }
                }
            }

            return status;
        }

        internal protected static string GetSubfolderNameByFileNumber(int fileNum, string auxSubfolder = "")    // corrected since 05/08/2020 - additional default parameter added
        {
            string subfolderName = (fileNum / DataLayer.SUBFOLDER_DIVIDER).ToString(),
                fullPath = Path.Combine(targetDirectory, auxSubfolder, subfolderName),  // corrected since 05/08/2020
                errorMsg = null;

            try
            {
                if (!Directory.Exists(fullPath))
                {
                    Directory.CreateDirectory(fullPath);
                }
            }
            catch (PathTooLongException ex)
            {
                errorMsg = ex.Message;
            }
            catch (DirectoryNotFoundException ex)
            {
                errorMsg = ex.Message;
            }
            catch (IOException ex)
            {
                errorMsg = ex.Message;
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    fullPath = null;
                    string error = string.Format("Failed to create or open directory {0}:\n{1}", fullPath, errorMsg);
                    DataLayer.Update_Error_File(errorMsg);
                    MessageBox.Show(errorMsg, DataLayer.DEST_DIR_CREATION_ERROR);
                }
            }

            return fullPath;
        }

        internal protected static bool CopyDocumentFile(int fileNum, string fileName)
        {
            bool status = true;
            string errorMsg = null, tgtFileName, srcFileName,
                subfolder = GetSubfolderNameByFileNumber(fileNum);
            if (string.IsNullOrEmpty(subfolder))
                return false;
            
            srcFileName = Path.Combine(sourceDirectory, fileName);
            tgtFileName = Path.Combine(subfolder, string.Format("{0}{1}", fileNum, Path.GetExtension(srcFileName)));

            try
            {
                File.Copy(srcFileName, tgtFileName, true);
            }
            catch (PathTooLongException ex)
            {
                errorMsg = ex.Message;
            }
            catch (DirectoryNotFoundException ex)
            {
                errorMsg = ex.Message;
            }
            catch (FileNotFoundException ex)
            {
                errorMsg = ex.Message;
            }
            catch (IOException ex)
            {
                errorMsg = ex.Message;
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    status = false;
                    string error = string.Format("Failed to create or write file {0}:\n{1}", tgtFileName, errorMsg);
                    DataLayer.Update_Error_File(errorMsg);
                    MessageBox.Show(errorMsg, DataLayer.DEST_DIR_CREATION_ERROR);
                }
            }

            return status;
        }

        // added since 05/08/2020 : //////////////////
        // overloaded function
        internal protected static bool CopyDocumentFile(string connectionString, string srcFile, string tgtFileName, string subFolder, int fileNum)
        {
            //bool status = true;
            string tgtFile, fullPath = GetSubfolderNameByFileNumber(fileNum, subFolder);
            if (string.IsNullOrEmpty(fullPath))
                return false;

            tgtFile = Path.Combine(fullPath, tgtFileName);
            // ADDED ON 09/09/2021 : ///
            FileInfo finfo = new FileInfo(srcFile);
            string srcFileName = finfo.Name;
            string srcFileDir = finfo.DirectoryName;
            finfo = new FileInfo(tgtFile);
            string tgtFileDir = finfo.DirectoryName;
            string subDir = tgtFileDir.Substring(fullPath.IndexOf(subFolder));
            // END ADDED ON 09/09/2021

            //try
            //{
            //    File.Copy(srcFile, tgtFile, true);
            //}
            //catch (PathTooLongException ex)
            //{
            //    errorMsg = ex.Message;
            //}
            //catch (DirectoryNotFoundException ex)
            //{
            //    errorMsg = ex.Message;
            //}
            //catch (FileNotFoundException ex)
            //{
            //    errorMsg = ex.Message;
            //}
            //catch (IOException ex)
            //{
            //    errorMsg = ex.Message;
            //}
            //catch (Exception ex)
            //{
            //    errorMsg = ex.Message;
            //}
            //finally
            //{
            //    if (!string.IsNullOrEmpty(errorMsg))
            //    {
            //        status = false;
            //        string error = string.Format("Failed to create or write file {0}:\n{1}", tgtFileName, errorMsg);
            //        DataLayer.Update_Error_File(errorMsg);
            //        MessageBox.Show(errorMsg, DataLayer.DEST_DIR_CREATION_ERROR);
            //    }
            //}

            // return status;
            return SaveDataToTemporaryFileTransferTable(connectionString, srcFileName, srcFileDir, tgtFileName, subDir, subFolder, fileNum);
        }

        // overload function added on 06/04/2021 : ////////
        internal protected static bool CopyDocumentFile(string srcFileName, string tgtFileName)
        {
            bool status = true;
            string errorMsg = null;

            try
            {
                File.Copy(srcFileName, tgtFileName, true);
            }
            catch (PathTooLongException ex)
            {
                errorMsg = ex.Message;
            }
            catch (DirectoryNotFoundException ex)
            {
                errorMsg = ex.Message;
            }
            catch (FileNotFoundException ex)
            {
                errorMsg = ex.Message;
            }
            catch (IOException ex)
            {
                errorMsg = ex.Message;
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(errorMsg))
                {
                    status = false;
                    string error = string.Format("Failed to create or write file {0}:\n{1}", tgtFileName, errorMsg);
                    DataLayer.Update_Error_File(errorMsg);
                    MessageBox.Show(errorMsg, DataLayer.DEST_DIR_CREATION_ERROR);
                }
            }

            return status;
        }
        // end overload function added on 06/04/2021 //////

        internal protected static string GetNumeratedSubfolderName(int fileNum)
        {
            return (fileNum / DataLayer.SUBFOLDER_DIVIDER).ToString();
        }

        internal protected static List<string> GetReferenceObligationFileList(int code, string fileNameTemplate, string sourceDirectory)
        {
            if (!Directory.Exists(sourceDirectory))
                return null;

            string[] DOCMARKS = { "O", "V" };
            string[] LIBMARKS = { "OBL", "REF" };
            List<string> filesList = new List<string>();

            if (TransForm.SplitLibrary)
            {
                for (int index = 0; index < DOCMARKS.Length; index++)
                {
                    string dirpath = Path.Combine(sourceDirectory, LIBMARKS[index], GetNumeratedSubfolderName(code));
                    if (Directory.Exists(dirpath))
                    {
                        string filename = fileNameTemplate.Replace(DataLayer.ASTERISK, DOCMARKS[index]);
                        string fullFileName = Path.Combine(dirpath, filename);
                        if (File.Exists(fullFileName))
                            filesList.Add(fullFileName);
                    } 
                }
            }
            else
            {
                filesList = Directory.EnumerateFiles(sourceDirectory, fileNameTemplate, SearchOption.TopDirectoryOnly).ToList();
            }

            return filesList;
        }

        // added on 11/08/2020 : /////////////////////
        internal protected static List<string> GetScannedDocsAndPicturesFileList(int code, string fileNameTemplate, string sourceDirectory, string mark = "")
        {
            if (!Directory.Exists(sourceDirectory))
                return null;

            string auxLibrary = (string.IsNullOrEmpty(mark)) ? DataLayer.SCANFORM : DataLayer.PICFORM;
            List<string> filesList = new List<string>();

            if (TransForm.SplitLibrary)
            {
                string dirpath = Path.Combine(sourceDirectory, auxLibrary, GetNumeratedSubfolderName(code));
                if (Directory.Exists(dirpath))
                {
                    string filename = fileNameTemplate;
                    string fullFileName = Path.Combine(dirpath, filename);
                    if (File.Exists(fullFileName))
                        filesList.Add(fullFileName);
                }
            }
            else
            {
                filesList = Directory.EnumerateFiles(sourceDirectory, fileNameTemplate, SearchOption.TopDirectoryOnly).ToList();
            }

            return filesList;
        }
        // end added on 11/08/2020 ///////////////////
        // end added since 05/08/2020 ////////////////

        // added on 01/10/2020 : /////////////////////
        internal protected static void ClearLogFiles()
        {
            string exception = null, 
                   innerException = string.Empty, 
                   fileName = string.Empty, 
                   errMessage;

            try
            {
                fileName = DataLayer.ERROR_LOG_FILE_NAME;
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                }

                fileName = DataLayer.ERRORS_LOG_FILE_NAME;
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                }

                fileName = DataLayer.PROCESS_LOG_FILE_NAME;
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                }
            }
            catch (FileNotFoundException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ?
                    ex.InnerException.Message : "";
            }
            catch (IOException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ?
                    ex.InnerException.Message : "";
            }
            catch (InvalidOperationException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ?
                    ex.InnerException.Message : "";
            }
            catch (Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ?
                    ex.InnerException.Message : "";
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    errMessage = DataLayer.GetErrorMessage(string.Format("Failed to delete file {0}:\n", fileName), exception, innerException);
                    MessageBox.Show(errMessage, DataLayer.TRANSFER_ERROR);
                }
            }
        }
        // end added on 01/10/2020 ///////////////////

        // ADDED ON 12/09/2021 : ////////////////
        internal protected static bool SaveDataToTemporaryFileTransferTable(string connectionString, string srcFileName, string srcFileDir, string tgtFileName, string tgtFileSubDir, string subFolder, int fileNum, string tableName = DataLayer.TMP_FILE_TRANSFER_TABLE)
        {
            bool status = true;
            string errorMsg, exception = null, innerException = null,
                values = DataLayer.GetParametersSet(tableName);
            string fields = values.Replace(":", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            object param = null;

            try
            {
                using (OdbcConnection conn = GetOpenedOdbcConnection(connectionString))
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        using (OdbcCommand cmdSrc = new OdbcCommand())
                        {
                            cmdSrc.CommandType = CommandType.Text;
                            cmdSrc.Connection = conn;
                            cmdSrc.CommandText = string.Format(DataLayer.INSERT_SOURCE_COMMON_FORMAT, tableName, fields, values);

                            if (cmdSrc.Parameters.Count > 0)
                                cmdSrc.Parameters.Clear();

                            for (int index = 0; index < fields_array.Length; index++)
                            {
                                switch (fields_array[index])
                                {
                                    case "src_file_name":
                                        param = srcFileName as object;
                                        break;
                                    case "src_dir_name":
                                        param = srcFileDir as object;
                                        break;
                                    case "tgt_file_name":
                                        param = tgtFileName as object;
                                        break;
                                    case "tgt_subfolder_name":
                                        param = tgtFileSubDir as object;
                                        break;
                                    case "file_mark":
                                        param = subFolder as object;
                                        break;
                                    case "code":
                                        param = fileNum as object;
                                        break;
                                }
                                cmdSrc.Parameters.AddWithValue(values_array[index], param);
                            }   // end for

                            if (cmdSrc.ExecuteNonQuery() > 0)
                            {
                            }
                            CloseConnection(conn);
                        } // end using by Odbc Command
                    } // end if
                } // end using by Odbc Connection
            } // end try block
            catch (OdbcException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (InvalidOperationException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Insertion data into temporary file transfer table '{0}' ", tableName),
                        exception, innerException);
                    MessageBox.Show(errorMsg, "DATABASE CHECK ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;

        }

        internal protected static OdbcConnection GetOpenedOdbcConnection(string connString)
        {
            OdbcConnection conn = null;
            string exception = null, innerException = null, errorMsg;

            try
            {
                conn = new OdbcConnection(connString);
                if (conn != null)
                {
                    conn.Open();
                }
            }
            catch (OdbcException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    errorMsg = DataLayer.GetErrorMessage("Open Connection to Source Database", exception, innerException);
                    MessageBox.Show(errorMsg, "TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                }
            }

            return conn;
        }

        private static void CloseConnection(OdbcConnection conn)
        {
            if (conn != null)
            {
                if (conn.State == ConnectionState.Open)
                {
                    conn.Close();
                }
                conn.Dispose();
                conn = null;
            }
        }
        // END ADDED ON 12/09/2021 //////////////
    }
}
