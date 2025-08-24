using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Sql;
using System.Data.SqlClient;
using System.Data.Odbc;
using System.Threading;
using System.Diagnostics;
using System.ComponentModel.DataAnnotations;    // added on 26/05/2020
using System.IO;    // added on 02/07/2020
using System.Reflection;    // added on 15/05/2024

namespace MedToMedTranslator
{

    public partial class TransForm : Form
    {
        private delegate bool DoTable(string input);    // ADDED FOR TEST ONLY!!!
        //getters definition:
        private string SrcDataSource { get; set; }
        private string TgtUserName { get; set; }
        private string TgtPassword { get; set; }
        private string TgtDataSource { get; set; }
        private string TgtIniCatalog { get; set; }
        private string SrcConnectionString { get; set; }
        private string TgtConnectionString { get; set; }
        private string DelReasonList { get; set; }
        private bool NeedUpdateDelReasonsTable { get; set; }
        private int BusinessBranchRecords { get; set; } // added on 03/03/2020
        private bool TransferAnswers { get; set; }      // added on 30/03/2020
        private bool TranferPhonesEmails { get; set; }   // added on 26/05/2020
        // added on 01/04/2020: //
        private int DocDescriptionCode { get; set; }
        private string DocTargetDirectory { get; set; }
        private string DocSourceDirectory { get; set; }
        private string DocExtSourceDirectory { get; set; } // added on 24/01/2022
        // added on 06/04/2021: //
        private string PicTargetDirectory { get; set; }
        private string PicSourceDirectory { get; set; }
        // added on 11/07/2021 : //
        private string ExternalsDirectory { get; set; }
        // added on 17/06/2020: //
        private string CompanyPreset { get; set; }
        // added on 19/05/2020: //
        private string g_acc_org_num { get; set; }
        private string g_acc_wide { get; set; }
        private bool is_acc_prime { get; set; }
        private EmailAddressAttribute emailAttribute { get; set; }
        private PhoneAttribute phoneAttribute { get; set; }
        private List<string> IndexNamesList { get; set; }
        private bool IsAuthenticated { get; set; }    // added on 29/09/2021

        private const string OLD_CODE_COL   = "old_code";   // added on 06/08/2020
        private const string GEN_CODE_COL   = "code";       // added on 06/08/2020
        private const string DOC_EXTENSION  = "doc";        // added on 15/11/2020
        private const string TABLE_LIST_FILE    = "RelevantTablesList.csv"; // added on 02/05/2021
        private const string LAST_UPDATE_COLUMN = "last_update";    // added on 28/10/2021
        private const char DOT = '.';  // added on 15/11/2020
        private const char COMMA = ',';  // added on 02/05/2021
        private const char SEMICOLON = ';';  // added on 02/05/2021
        private const int LB_ERR = -1;       // added on 02/05/2021

        internal protected static bool SplitLibrary { get; set; }   // added on 05/08/2020
        internal protected static bool AddNewUpdateDelete { get; set; }         // added on 18/11/2020
        //internal protected static DateTime? LastTransferDateTime { get; set; }  // added on 23/11/2020
        internal protected static string LastTransferDateTime { get; set; }  // corrected on 27/10/2021
        // added on 01/04/2020: // 

        enum DocSrcTables : int
        {
            answer,
            form_outer_doc
        }
        // end added on 01/04/2020
        // added on 08/06/2020
        enum Companies : int
        {
            hebetim,
            mar,
            drhirsh
        }
        // end added on 08/06/2020
        // added since 05/08/2020 : //////////////////
        enum DocDescrCode : int
        {
            EXTERNAL,
            ANSWER,
            SCANNED,
            PICTURE
        }

        private Dictionary<string, int> DocumentReversalCodesList { get; set; }
        // end added since 05/08/2020 ////////////////

        private Dictionary<int, string> DocumentCodesList { get; set; } // added since 05/04/2020
        // added on 24/11/2020 : ////////////////
        struct LastIndexData
        {
            public string pk_field_name;
            public long last_index;
            public DateTime date_time;

            public LastIndexData(string pk_field, long index, DateTime dt)
            {
                pk_field_name = pk_field;
                last_index = index;
                date_time = dt;
            }
        }

        private Dictionary<string, LastIndexData> LastIndexDataList { get; set; }
        // end added on 24/11/2020
        // added on 15/06/2021 : ////////////////
        struct MedicalSheet
        {
            public int old_code;
            public StringBuilder sbText;
        }
        // end added on 15/06/2021 //////////////

        private Dictionary<int, MedicalSheet> MedicalSheetsList { get; set; }
        private List<int> Cpt4CodesList { get; set; }   // added on 22/06/2021

        public TransForm()
        {
            InitializeComponent();
            // Instantiate the delegate.

            DoTable handler = DoAbaba;

            // Call the delegate.
            handler("ABABA");

            handler = DoGala;
            handler("GALA");

            handler = DoMaga;
            handler("MAGA");

            handler -= DoMaga;
            handler -= DoGala;
            handler -= DoAbaba;

            Delegate [] infoDelegate = (handler == null) ? null : handler.GetInvocationList();

            handler += DoAbaba;
            handler += DoGala;
            handler += DoMaga;
            handler.Invoke("MY DELEGATE TEST");

            infoDelegate = (handler == null) ? null : handler.GetInvocationList();

            int rank = infoDelegate.Rank;
            int total_length = infoDelegate.Length;
            int length_by_rank = infoDelegate.GetLength(rank - 1);
            //MessageBox.Show($"Rank = {rank}, TotalLength = {total_length}, " +
            //    $"LengthByRank = {length_by_rank}, " +
            //    $"{(total_length == length_by_rank).ToString()}", "DELEGATE TEST");

            StringBuilder sb = new StringBuilder();
            foreach (var item in infoDelegate)
            {
                string name = item.Method.Name;
                sb.Append(name + '\n');
            }

            MessageBox.Show(sb.ToString().TrimEnd('\n'), "DELEGATE TEST");

            //txtSrcPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            txtTgtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            TransferAnswers = false;    // added on 30/03/2020
            DocDescriptionCode = 0;     // added on 01/04/2020
            TablesStatus.PreinitAuxiliaryParameters();
            DataLayer.OnInitAuxiliaryParameters();  // moved here
            //OnInitDocDescCodeDropDownList();  // added since 05/04/2020
            if (!chkDefaultData.Checked)    // added on 14/06/2020
                OnInitPresets();            // added on 14/06/2020
            OnInitDocumentReversalCodesList();  // added since 05/08/2020
            // added since 18/11/2020 : /////////////////////////
            AddNewUpdateDelete = DataLayer.GetProcessMode();
            LastTransferDateTime = null;
            if (AddNewUpdateDelete)
                LastTransferDateTime = DataLayer.GetLastTranferDateTimeString();
            btnTransferMode.Visible = !AddNewUpdateDelete;
            btnTransferModeAlt.Visible = AddNewUpdateDelete;
            lblTransferMode.Visible = !AddNewUpdateDelete;
            lblUpdateMode.Visible = AddNewUpdateDelete;
            IsAuthenticated = false; // added on 29/09/2021
        }

        // ADDED FOR TEST ONLY : //
        private bool DoAbaba(string parameter)
        {
            MessageBox.Show($"This is {parameter} in 'DoAbaba()' method", "DELEGATE TEST");
            return true;
        }

        private bool DoGala(string parameter)
        {
            MessageBox.Show($"This is {parameter} in 'DoGala()' method", "DELEGATE TEST");
            return true;
        }

        private bool DoMaga(string parameter)
        {
            MessageBox.Show($"This is {parameter} in 'DoMaga()' method", "DELEGATE TEST");
            return true;
        }

        // END ADDED FOR TEST ONLY

        // added on 14/06/2020 : ////////////////
        private void OnInitPresets()
        {
            string srcServer = null,
                    srcDocDirectory = null,
                    srcExtDocDirectory = null,  // added on 24/01/2022
                    tgtServer = null,
                    tgtDocDirectory = null,
                    tgtCatalog = null,
                    tgtUserId = null,
                    tgtPassword = null,
                    tgtEmployeesPictureDirectory = null, // added on 22/04/2021
                    Company = null,
                    docDescrCode = null;
            bool transferUnpublished = false,
                    transferIncorrect = false;


            if (DataLayer.GetPresets(ref srcServer, ref srcDocDirectory, ref srcExtDocDirectory, ref tgtServer, ref tgtDocDirectory, ref tgtCatalog, ref tgtUserId, ref tgtPassword, ref tgtEmployeesPictureDirectory, ref docDescrCode, ref Company, ref transferUnpublished, ref transferIncorrect))
            {
                chkTransferAnswer.Checked = transferUnpublished;
                chkTransferWrongPhones.Checked = transferIncorrect;

                if (!string.IsNullOrEmpty(srcServer))
                    txtSrcDataSource.Text = srcServer;
                if (!string.IsNullOrEmpty(srcDocDirectory))
                    txtSourceDirectory.Text = srcDocDirectory;
                // added on 24/01/2022 : ////////////////////////////
                if (!string.IsNullOrEmpty(srcExtDocDirectory))
                    txtExtSourceDirectory.Text = srcExtDocDirectory;
                // end added on 24/01/2022 //////////////////////////
                if (!string.IsNullOrEmpty(tgtServer))
                    txtTgtDataSource.Text = tgtServer;
                if (!string.IsNullOrEmpty(tgtDocDirectory))
                    txtDestinationDirectory.Text = tgtDocDirectory;
                if (!string.IsNullOrEmpty(tgtUserId))
                    txtTgtUserID.Text = tgtUserId;
                if (!string.IsNullOrEmpty(tgtPassword))
                    txtTgtPassword.Text = tgtPassword;
                if (!string.IsNullOrEmpty(tgtCatalog))
                    txtTgtCatalog.Text = tgtCatalog;
                // added on 22/04/2021 : ////////
                if (!string.IsNullOrEmpty(tgtEmployeesPictureDirectory))
                    txtEmployeesDestinationDirectory.Text = tgtEmployeesPictureDirectory;
                // end added on 22/04/2021 //////
                if (!string.IsNullOrEmpty(Company))
                    cmbCompany.Text = Company;
                OnInitDocDescCodeDropDownList();
                if (!string.IsNullOrEmpty(docDescrCode))
                    cmbDocumentDescriptionCode.Text = docDescrCode;
                CompanyPreset = Company;    // added on 17/06/2020
            }
        }

        private void OnSavePresets()
        {
            DataLayer.SetPresets(
                txtSrcDataSource.Text,
                txtSourceDirectory.Text,
                txtExtSourceDirectory.Text,
                txtTgtDataSource.Text,
                txtDestinationDirectory.Text,
                txtTgtCatalog.Text,
                txtTgtUserID.Text,
                txtTgtPassword.Text,
                txtEmployeesDestinationDirectory.Text,   // parameter added on 22/04/2021
                cmbDocumentDescriptionCode.Text,
                cmbCompany.Text,
                chkTransferAnswer.Checked,
                chkTransferWrongPhones.Checked);
        }
        // end added on 14/06/2020 //////////////

        private void txtTgtUserID_TextChanged(object sender, EventArgs e)
        {
            lblTgtUserIdError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
        }

        private void txtTgtPassword_TextChanged(object sender, EventArgs e)
        {
            lblTgtPasswordError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
        }

        private void txtTgtDataSource_TextChanged(object sender, EventArgs e)
        {
            lblTgtDataSourceError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
        }

        private void txtTgtCatalog_TextChanged(object sender, EventArgs e)
        {
            lblTgtCatalogError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
            // added since 05/04/2020 : /////////
            //if (!lblTgtCatalogError.Visible)
            //    OnInitDocDescCodeDropDownList();
            // end added on 05/04/2020 //////////
        }

        private void txtSrcDataSource_TextChanged(object sender, EventArgs e)
        {
            lblSrcDataSourceError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text);
        }

        private void chkDefaultData_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked)
            {
                int index = cmbCompany.SelectedIndex; // added on 15/06/2020
                //if (string.IsNullOrEmpty(txtSrcUserID.Text))
                //    txtSrcUserID.Text = USERID_DEFAULT;
                if (string.IsNullOrEmpty(txtTgtUserID.Text))
                    txtTgtUserID.Text = DataLayer.SQLSRV_DB_USERID_DEFAULT[index];      // corrected on 15/06/2020

                //if (string.IsNullOrEmpty(txtSrcPassword.Text))
                //    txtSrcPassword.Text = PASSWD_DEFAULT;
                if (string.IsNullOrEmpty(txtTgtPassword.Text))
                    txtTgtPassword.Text = DataLayer.SQLSRV_DB_PASSWD_DEFAULT[index];    // corrected on 15/06/2020

                if (string.IsNullOrEmpty(txtSrcDataSource.Text))
                    txtSrcDataSource.Text = DataLayer.SYBASE_DB_SOURCE_DEFAULT[index];  // corrected on 15/06/2020
                if (string.IsNullOrEmpty(txtTgtDataSource.Text))
                    txtTgtDataSource.Text = DataLayer.SQLSRV_DB_SOURCE_DEFAULT[index];  // corrected on 15/06/2020

                //if (string.IsNullOrEmpty(txtSrcCatalog.Text))
                //    txtSrcCatalog.Text = SRCCAT_DEFAULT;
                if (string.IsNullOrEmpty(txtTgtCatalog.Text))
                    //txtTgtCatalog.Text = Debugger.IsAttached ? "forasava" : DataLayer.SQLSRV_DB_CATALOG_DEFAULT;  // commented on 01/03/2020
                    txtTgtCatalog.Text = DataLayer.SQLSRV_DB_CATALOG_DEFAULT[index];            // inserted on 01/03/2020; corrected on 15/06/2020

                // added on 01/04/2020:  //
                if (string.IsNullOrEmpty(txtSourceDirectory.Text))
                    txtSourceDirectory.Text = DataLayer.DOCFILES_SOURCE_DIRECTORY[index];       // corrected on 15/06/2020

                if (string.IsNullOrEmpty(txtDestinationDirectory.Text))
                    txtDestinationDirectory.Text = DataLayer.DOCFILES_TARGET_DIRECTORY[index];  // corrected on 15/06/2020
                // end added on 01/04/2020

                // added on 24/01/2022: //
                if (string.IsNullOrEmpty(txtExtSourceDirectory.Text))
                    txtExtSourceDirectory.Text = DataLayer.DOCFILES_SOURCE_DIRECTORY[index];
                // end added on 24/01/2022

                ((CheckBox)sender).Text = "איפוס נתונים";
            }
            else
            {
                //if (!string.IsNullOrEmpty(txtSrcUserID.Text))
                //    txtSrcUserID.Clear();
                if (!string.IsNullOrEmpty(txtTgtUserID.Text))
                    txtTgtUserID.Clear();

                //if (!string.IsNullOrEmpty(txtSrcPassword.Text))
                //    txtSrcPassword.Clear();
                if (!string.IsNullOrEmpty(txtTgtPassword.Text))
                    txtTgtPassword.Clear();

                if (!string.IsNullOrEmpty(txtSrcDataSource.Text))
                    txtSrcDataSource.Clear();
                if (!string.IsNullOrEmpty(txtTgtDataSource.Text))
                    txtTgtDataSource.Clear();

                //if (!string.IsNullOrEmpty(txtSrcCatalog.Text))
                //    txtSrcCatalog.Clear();
                if (!string.IsNullOrEmpty(txtTgtCatalog.Text))
                    txtTgtCatalog.Clear();

                // added on 01/04/2020:  //
                if (!string.IsNullOrEmpty(txtSourceDirectory.Text))
                    txtSourceDirectory.Clear();

                if (!string.IsNullOrEmpty(txtDestinationDirectory.Text))
                    txtDestinationDirectory.Clear();
                // end added on 01/04/2020 

                // added on 24/01/2022: ////
                if (!string.IsNullOrEmpty(txtExtSourceDirectory.Text))
                    txtExtSourceDirectory.Clear();
                // end addedon 24/01/2022 //

                ((CheckBox)sender).Text = "ברירת מחדל";
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            //txtSrcPassword.UseSystemPasswordChar = !((CheckBox)sender).Checked;
            txtTgtPassword.UseSystemPasswordChar = !((CheckBox)sender).Checked;
        }

        private void btnTransfer_Click(object sender, EventArgs e)
        {
            SrcDataSource = txtSrcDataSource.Text.Trim();
            TgtUserName = txtTgtUserID.Text.Trim();
            TgtPassword = txtTgtPassword.Text.Trim();
            TgtDataSource = txtTgtDataSource.Text.Trim();
            TgtIniCatalog = txtTgtCatalog.Text.Trim();
            DelReasonList = null;
            NeedUpdateDelReasonsTable = false;
            // added on 01/04/2020 : ////////////
            if (DocDescriptionCode <= 0 && !optTransferRecords.Checked) // second condition added on 04/08/2020 
                return;
            // end added on 01/04/2020 //////////

            DocTargetDirectory      = txtDestinationDirectory.Text.Trim();
            DocSourceDirectory      = txtSourceDirectory.Text.Trim();
            DocExtSourceDirectory   = txtExtSourceDirectory.Text.Trim();  // added on 24/01/2022
            PicTargetDirectory      = txtEmployeesDestinationDirectory.Text.Trim();  // added on 06/04/2021
            if (!CheckDocumentDirectories())
                return;
            // end added on 01/04/2020

            if (!CheckConnStrInputParameters())
                return;

            SrcConnectionString = string.Format(DataLayer.SOURCE_CONNECTION_STRING_FORMAT, SrcDataSource);
            TgtConnectionString = string.Format(DataLayer.TARGET_CONNECTION_STRING_FORMAT, TgtDataSource, TgtIniCatalog, TgtUserName, TgtPassword);
            is_acc_prime = false;   // initialization added on 20/05/2020
            SplitLibrary = chkSplitLibrary.Checked; // added on 12/08/2020
            PicSourceDirectory = GetEmployeesPictureSourceDirectory();  // added on 06/04/2021 

            // CORRECTIONS SINCE 23/11/2020 : ////////
            if (Debugger.IsAttached)
            {
                bool status = (!AddNewUpdateDelete) ? DoDataTransfer() : DoDataUpdate();
            }
            else
            {
                Thread thread = (!AddNewUpdateDelete) ? new Thread(DataTransfer) : new Thread(DataUpdate);
                thread.Start();
            }
            // END CORRECTIONS SINCE 23/11/2020 //////
        }

        private bool CheckConnStrInputParameters()
        {
            if (string.IsNullOrEmpty(TgtUserName) || string.IsNullOrEmpty(TgtPassword) ||
                string.IsNullOrEmpty(TgtDataSource) || string.IsNullOrEmpty(TgtIniCatalog) ||
                string.IsNullOrEmpty(SrcDataSource) || (DocDescriptionCode <= 0 && !optTransferRecords.Checked))    // last parameter added on 01/04/2020, corrected on 04/08/2020
            {
                MessageBox.Show("One or several parameters of Connection string are not defined", "DATA ERROR");
                return false;
            }

            return true;
        }

        // added on 01/04/2020: //
        private bool CheckDocumentDirectories()
        {
            if (!optTransferRecords.Checked)    // condition added on 03/08/2020
            {
                if (string.IsNullOrEmpty(DocTargetDirectory) || string.IsNullOrEmpty(DocSourceDirectory))
                {
                    MessageBox.Show("One or several document directories are not defined", "DATA ERROR");
                    return false;
                }
                // added on 06/04/2021 : ////////////////////////////////////////////////
                if (string.IsNullOrEmpty(PicTargetDirectory))
                {
                    MessageBox.Show("Picture directory is not defined", "DATA ERROR");
                    return false;
                }
                // end added on 06/04/2021 //////////////////////////////////////////////
            }

            return true;
        }
        // end added on 01/04/2020

        private void DataTransfer()
        {
            DoDataTransfer();
        }

        private bool DoDataTransfer()
        {
            // Open databases
            txtStatus.Text = "Establishing and opening connection to Databases...";
            emailAttribute = new EmailAddressAttribute();   // added on 26/05/2020
            phoneAttribute = new PhoneAttribute();          // added on 07/06/2020
            UpdateStatusMonitor();
            BusinessBranchRecords = 0;  // added on 03/03/2020
            DocFileTransfer.ClearLogFiles();  // added on 01/10/2020

            //OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            //if (sourceConnection == null || sourceConnection.State != ConnectionState.Open)
            //    return false;
            //SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
            //if (targetConnection == null || targetConnection.State != ConnectionState.Open)
            //    return false;
            //SqlTransaction transaction = targetConnection.BeginTransaction(IsolationLevel.Serializable);    // BEGIN TRANSACTIONS IN TARGET DB
            //if (transaction != null)
            //    transaction.InitializeLifetimeService();
            using (OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString))
            {
                txtSrcCatalog.Text = sourceConnection.DataSource;
                GetDebitsGlobalData(sourceConnection);  // added on 19/05/2020
            }
            // added on 05/10/2020 : ////////////////////////////////
            if (string.IsNullOrEmpty(TgtConnectionString))
                TgtConnectionString = GetTargetSqlConnectionString();
            // end added on 05/10/2020 //////////////////////////////
            OnSavePresets();    // added on 14/06/2020
            CheckSaveDocumentFilesDirectories(); // added on 12/09/2021
            UpdateStatusMonitor();
            // added on 02/05/2021 for checkup purposes : ///////
            if (chkCheckTables.Checked)
            {
                if (!CheckTablesPresence())
                    return false;
            }
            // START TEMPORARY COMMENTED FOR TZVIKA : ///////////////
            /**/
            CheckColumnExsistance("Debits", "acc_prime");

            IndexNamesList = new List<string>();
            #region _DELREASONS_TABLE_CHECK
            if (!CheckDelReasonsTable())
            {
                string errorMsg = string.Format(DataLayer.TABLE_CHECK_UPDATE_ERROR_MESSAGE, "delreason");
                MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                DataLayer.Update_Error_File(errorMsg);
            }
            #endregion _DELREASONS_TABLE_CHECK

            if (!TablesStatus.Cities_Updated)
            {
                if (UpdateCitiesRecordset())
                    TablesStatus.Cities_Updated = true;
            }

            if (!TablesStatus.FormTypes_Copied) // condition added on 29/09/2020
            {
                if (InitFormTypesMatchTable())
                    TablesStatus.FormTypes_Copied = true;
            }

            if (optTransferAllData.Checked || optTransferRecords.Checked)   // condition added on 03/08/2020
            {
                DataLayer.MarkTransferProcessFinish();  // MOVED HERE ON 09/01/2022 (WRITING LOG FILE THAT MARKS THE FINISH OF TRANSFERING PROCESS)
                // -- CUSTOMERS TABLES BLOCK COPYING -- //
                #region _CUSTOMERS_TABLES_BLOCK_COPYING
                if (!TablesStatus.Insurers_Copied)
                {
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Insurers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();
                    DataLayer.SetTime("Insurers");

                    if (CopyInsurersTable())
                        TablesStatus.Insurers_Copied = true;
                    DataLayer.SetTime("Insurers", 1);
                }

                if (!TablesStatus.InsurerDistricts_Copied)
                {
                    DataLayer.SetTime("InsurerDistricts");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "InsurerDistricts", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyDistrictsTable())
                        TablesStatus.InsurerDistricts_Copied = true;
                    DataLayer.SetTime("InsurerDistricts", 1);
                }

                if (!TablesStatus.InsurerBranches_Copied)
                {
                    DataLayer.SetTime("InsurerBranches");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "InsurerBranches", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyBranchesTable())
                        TablesStatus.InsurerBranches_Copied = true;
                    DataLayer.SetTime("InsurerBranches", 1);
                }

                if (!TablesStatus.Statuses_Copied)
                {
                    DataLayer.SetTime("Statuses");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Statuses", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyStatusesTable())
                        TablesStatus.Statuses_Copied = true;
                    DataLayer.SetTime("Statuses", 1);
                }

                if (!TablesStatus.Employees_Copied)
                {
                    DataLayer.SetTime("Employees");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Employees", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyEmployeesTable())
                        TablesStatus.Employees_Copied = true;
                    DataLayer.SetTime("Employees", 1);
                }

                // added on 16/12/2019 :
                if (!TablesStatus.EmployeesOccupation_Copied)
                {
                    DataLayer.SetTime("Occupation_of_employees");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Occupation_of_employees", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyEmployeesOccupationTable())
                        TablesStatus.EmployeesOccupation_Copied = true;
                    DataLayer.SetTime("Occupation_of_employees", 1);
                }
                // end added on 16/12/2019

                if (!TablesStatus.Customers_Copied)
                {
                    DataLayer.SetTime("Customers");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Customers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyCustomersTable())   // (sourceConnection, targetConnection, transaction)
                        TablesStatus.Customers_Copied = true;
                    DataLayer.SetTime("Customers", 1);
                }

                // added on 14/06/2021 : //////////////////
                if (!TablesStatus.MedicalSheets_Copied)
                {
                    DataLayer.SetTime("MedicalSheets");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "MedicalSheets", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyMedicalSheetsTable())   // (sourceConnection, targetConnection, transaction)
                        TablesStatus.MedicalSheets_Copied = true;
                    DataLayer.SetTime("MedicalSheets", 1);
                }
                // end added on 14/06/2021 ////////////////

                // added on 26/05/2021 : ////////
                if (!TablesStatus.SecurityQuestions_Copied)
                {
                    DataLayer.SetTime("SecurityQuestions");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "SecurityQuestions", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopySecurityQuestionsTable())   // (sourceConnection, targetConnection, transaction)
                        TablesStatus.SecurityQuestions_Copied = true;
                    DataLayer.SetTime("SecurityQuestions", 1);
                }

                if (!TablesStatus.CustSecurityAnswers_Copied)
                {
                    DataLayer.SetTime("CustSecurityAnswers");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "CustSecurityAnswers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyCustSecurityAnswersTable())   // (sourceConnection, targetConnection, transaction)
                        TablesStatus.CustSecurityAnswers_Copied = true;
                    DataLayer.SetTime("CustSecurityAnswers", 1);
                }
                // end added on 26/01/2021 ////// 
                #endregion _CUSTOMERS_TABLES_BLOCK_COPYING

                // -- DIARYS TABLES BLOCK COPYING --//
                #region _DIARYS_TABLES_BLOCK_COPYING
                //if (!TablesStatus.FormTypes_Copied) // optional
                //{
                //    DataLayer.SetTime("FormTypes");
                //    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "FormTypes", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CopyFormTypesTable(sourceConnection, targetConnection, transaction))
                //        TablesStatus.FormTypes_Copied = true;
                //    DataLayer.SetTime("FormTypes", 1);
                //}

                if (!TablesStatus.Departments_Copied)
                {
                    DataLayer.SetTime("Departments");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Departments", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyDepartmentsTable()) // (sourceConnection, targetConnection, transaction)
                        TablesStatus.Departments_Copied = true;
                    DataLayer.SetTime("Departments", 1);
                }

                if (!TablesStatus.Specializations_Copied)
                {
                    DataLayer.SetTime("Specializations");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Specializations", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopySpecializationsTable()) // (sourceConnection, targetConnection, transaction)
                        TablesStatus.Specializations_Copied = true;
                    DataLayer.SetTime("Specializations", 1);
                }

                if (!TablesStatus.Rooms_Copied)
                {
                    DataLayer.SetTime("Rooms");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Rooms", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyRoomsTable())   // (sourceConnection, targetConnection, transaction)
                        TablesStatus.Rooms_Copied = true;
                    DataLayer.SetTime("Rooms", 1);
                }

                if (!TablesStatus.Diarys_Copied)
                {
                    DataLayer.SetTime("Diarys");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Diarys", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyDiarysTable())  // ()
                        TablesStatus.Diarys_Copied = true;
                    DataLayer.SetTime("Diarys", 1);
                }
                #endregion _DIARYS_TABLES_BLOCK_COPYING

                // -- VISITS TABLES BLOCK COPYING -- //
                #region _VISITS_AUXILIARY_TABLES_BLOCK_COPYING
                if (!TablesStatus.Clinics_Copied)
                {
                    DataLayer.SetTime("Clinics");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Clinics", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyClinicsTable()) // (sourceConnection, targetConnection, transaction)
                        TablesStatus.Clinics_Copied = true;
                    DataLayer.SetTime("Clinics", 1);
                }

                if (!TablesStatus.TurnSurgs_Copied)
                {
                    DataLayer.SetTime("TurnSurgs");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "TurnSurgs", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyTurnSurgsTable())
                        TablesStatus.TurnSurgs_Copied = true;
                    DataLayer.SetTime("TurnSurgs", 1);
                }

                if (!TablesStatus.ReasonVisits_Copied)
                {
                    DataLayer.SetTime("ReasonVisits");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "ReasonVisits", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyReasonVisitsTable())
                        TablesStatus.ReasonVisits_Copied = true;
                    DataLayer.SetTime("ReasonVisits", 1);
                }

                if (!TablesStatus.ArriveSources_Copied)
                {
                    DataLayer.SetTime("ArriveSources");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "ArriveSources", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyArriveSourcesTable())
                        TablesStatus.ArriveSources_Copied = true;
                    DataLayer.SetTime("ArriveSources", 1);
                }

                if (!TablesStatus.Targets_Copied)
                {
                    DataLayer.SetTime("Targets");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Targets", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyTargetsTable())
                        TablesStatus.Targets_Copied = true;
                    DataLayer.SetTime("Targets", 1);
                }

                if (!TablesStatus.CustVerification_Copied)
                {
                    DataLayer.SetTime("CustVerifications");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "CustVerifications", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyCustVerificationsTable())
                        TablesStatus.CustVerification_Copied = true;
                    DataLayer.SetTime("CustVerifications", 1);
                }
                #endregion _VISITS_AUXILIARY_TABLES_BLOCK_COPYING

                #region _DEBITS_AUXILIARY_TABLES_BLOCK_COPYING
                if (!TablesStatus.CommonTables_Copied)
                {
                    DataLayer.SetTime("CommonSimpleTables");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "CommonSimpleTables", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyCommonSimpleTablesTable())
                        TablesStatus.CommonTables_Copied = true;
                    DataLayer.SetTime("CommonSimpleTables", 1);
                }
                // MOVED TO HERE:
                if (!TablesStatus.Scopes_Copied)
                {
                    DataLayer.SetTime("Scopes");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Scopes", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyScopesTable())
                        TablesStatus.Scopes_Copied = true;
                    DataLayer.SetTime("Scopes", 1);
                }

                if (!TablesStatus.Groups_Copied)
                {
                    DataLayer.SetTime("Groups");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Groups", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyGroupsTable())
                        TablesStatus.Groups_Copied = true;
                    DataLayer.SetTime("Groups", 1);
                }
                // END MOVED TO HERE
                if (!TablesStatus.Opers_Copied)
                {
                    DataLayer.SetTime("Opers");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Opers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyOpersTable())
                        TablesStatus.Opers_Copied = true;
                    DataLayer.SetTime("Opers", 1);
                }

                if (!TablesStatus.PriceGroups_Copied)
                {
                    DataLayer.SetTime("PriceGroups");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "PriceGroups", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyPriceGroupsTable())
                        TablesStatus.PriceGroups_Copied = true;
                    DataLayer.SetTime("PriceGroups", 1);
                }
                #endregion _DEBITS_AUXILIARY_TABLES_BLOCK_COPYING

                #region _VISITS_AND_DEBITS_TABLES_BLOCK_COPYING
                if (!TablesStatus.BusinessBranchGroupes_Copied)
                {
                    DataLayer.SetTime("BusinessBranchGroups");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "BusinessBranchGroups", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyBusinessBranchGroupesTable())
                        TablesStatus.BusinessBranchGroupes_Copied = true;
                    DataLayer.SetTime("BusinessBranchGroups", 1);
                }
                if (!TablesStatus.BusinessBranches_Copied)
                {
                    DataLayer.SetTime("BusinessBranches");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "BusinessBranches", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyBusinessBranchesTable())
                        TablesStatus.BusinessBranches_Copied = true;
                    DataLayer.SetTime("BusinessBranches", 1);
                }

                // ADDED ON 28/01/2021 : ////////
                if (!TablesStatus.DefaultDistrictForBusinessBranches_Copied)
                {
                    DataLayer.SetTime("DefaultDistrictForBusinessBranches");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "DefaultDistrictForBusinessBranches", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyDefaultDistrictForBusinessBranches())
                        TablesStatus.DefaultDistrictForBusinessBranches_Copied = true;
                    DataLayer.SetTime("DefaultDistrictForBusinessBranches", 1);
                }
                // END ADDED ON 28/01/2021 //////

                if (!TablesStatus.Visits_Copied)
                {
                    DataLayer.SetTime("Visits");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Visits", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyVisitsTable())
                        TablesStatus.Visits_Copied = true;
                    DataLayer.SetTime("Visits", 1);
                }

                if (!TablesStatus.Debits_Copied)
                {
                    DataLayer.SetTime("Debits");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Debits", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyDebitsTable())
                        TablesStatus.Debits_Copied = true;
                    if (DataLayer.DebitCodes.Count > 0)
                    {   // condition extended on 24/05/2021
                        UpdateVisitsTable();
                        UpdateDebitsTable();    // function added on 24/05/2021
                    }

                    DataLayer.SetTime("Debits", 1);
                }
                #endregion _VISITS_AND_DEBITS_TABLES_BLOCK_COPYING

                #region _TIMETABLE_TABLES_BLOCK_COPYING
                if (!TablesStatus.Timetable_Copied)
                {
                    DataLayer.SetTime("TimeTable");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "TimeTable", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyTimetableTable())
                        TablesStatus.Timetable_Copied = true;
                    DataLayer.SetTime("TimeTable", 1);
                }

                // added on 17/12/2019 : //
                if (!TablesStatus.TimetabRem_Copied)
                {
                    DataLayer.SetTime("TimeTabRems");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "TimeTabRems", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyTimetabRemTable())
                        TablesStatus.TimetabRem_Copied = true;
                    DataLayer.SetTime("TimeTabRems", 1);
                }
                // end added on 17/12/2019 //

                if (!TablesStatus.DelReasons_Copied)
                {
                    DataLayer.SetTime("DelReasons");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "DelReasons", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyDelReasonsTable())
                        TablesStatus.DelReasons_Copied = true;
                    DataLayer.SetTime("DelReasons", 1);
                }

                if (!TablesStatus.DelAppointments_Copied)
                {
                    DataLayer.SetTime("DelAppointments");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "DelAppointments", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyDelAppointmentsTable())
                        TablesStatus.DelAppointments_Copied = true;
                    DataLayer.SetTime("DelAppointments", 1);
                }
                #endregion _TIMETABLE_TABLES_BLOCK_COPYING

                #region _PRICELIST_TABLES_BLOCK_COPYING
                if (!TablesStatus.MainPriceList_Copied)
                {
                    DataLayer.SetTime("MainPriceLists");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "MainPriceLists", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyMainPriceListsTable())
                        TablesStatus.MainPriceList_Copied = true;
                    DataLayer.SetTime("MainPriceLists", 1);
                }

                if (!TablesStatus.FreeOpers_Copied)
                {
                    DataLayer.SetTime("FreeOpers");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "FreeOpers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyFreeOpersTable())
                        TablesStatus.FreeOpers_Copied = true;
                    DataLayer.SetTime("FreeOpers", 1);
                }

                if (!TablesStatus.SelfPaymentForDebit_Copied)
                {
                    DataLayer.SetTime("SelfPaymentsForDebit");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "SelfPaymentsForDebit", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopySelfPaymentForDebitTable())
                        TablesStatus.SelfPaymentForDebit_Copied = true;
                    DataLayer.SetTime("SelfPaymentsForDebit", 1);
                }

                if (!TablesStatus.ConvCodes_Copied)
                {
                    DataLayer.SetTime("ConvCodes");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "ConvCodes", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyConvCodesTable())
                        TablesStatus.ConvCodes_Copied = true;
                    DataLayer.SetTime("ConvCodes", 1);
                }
                #endregion _PRICELIST_TABLES_BLOCK_COPYING

                #region _ADDITIONAL_TABLES_BLOCK_COPYING
                // added on 21/01/2021 : ////////
                if (!TablesStatus.SurgPay_Copied)
                {
                    DataLayer.SetTime("SurgPay");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "SurgPay", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopySurgPayTable())
                        TablesStatus.SurgPay_Copied = true;
                    DataLayer.SetTime("SurgPay", 1);
                }

                if (!TablesStatus.QuantitiesPriceList_Copied)
                {
                    DataLayer.SetTime("QuantitiesPriceList");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "QuantitiesPriceList", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyQuantitiesPriceListTable())
                        TablesStatus.QuantitiesPriceList_Copied = true;
                    DataLayer.SetTime("QuantitiesPriceList", 1);
                }
                // end added on 21/01/2021 //////

                // added on 17/06/2021 : ////////
                if (!TablesStatus.Cpt4Codes_Copied)
                {
                    DataLayer.SetTime("Cpt4Codes");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "Cpt4Codes", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyCpt4CodesTable())
                        TablesStatus.Cpt4Codes_Copied = true;
                    DataLayer.SetTime("Cpt4Codes", 1);
                }

                if (!TablesStatus.TableItems_Copied)
                {
                    DataLayer.SetTime("TableItems");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "TableItems", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyTableItemsTable())
                        TablesStatus.TableItems_Copied = true;
                    DataLayer.SetTime("TableItems", 1);
                }
                // end added on 17/06/2021 //////
                // added on 20/09/2021 : ////////
                if (!TablesStatus.EmployeeOpers_Copied)
                {
                    DataLayer.SetTime("EmployeeOpers");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "TableItems", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyEmployeeOpersTable())
                        TablesStatus.EmployeeOpers_Copied = true;
                    DataLayer.SetTime("EmployeeOpers", 1);
                }
                // end added on 20/09/2021 //////
                // added on 19/10/2021 : ////////
                if (!TablesStatus.SimpleTableListMammography_Copied)
                {
                    DataLayer.SetTime("SimpleTableListMammography");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "SimpleTableListMammography", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopySimpleTableListMammography())
                        TablesStatus.SimpleTableListMammography_Copied = true;
                    DataLayer.SetTime("SimpleTableListMammography", 1);
                }
                // end added on 19/10/2021 //////
                // added on 10/04/2022 //////////
                if (!TablesStatus.DiaryRemarks_Copied)
                {
                    DataLayer.SetTime("DiaryRemarks");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "DiaryRemarks_Copied", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyDiaryRemarks())
                        TablesStatus.DiaryRemarks_Copied = true;
                    DataLayer.SetTime("DiaryRemarks", 1);
                }

                if (!TablesStatus.ManageLineRems_Copied)
                {
                    DataLayer.SetTime("ManageLineRems");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "ManageLineRems", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyManageLineRems())
                        TablesStatus.ManageLineRems_Copied = true;
                    DataLayer.SetTime("ManageLineRems", 1);
                }
                // end added on 10/04/2022 //////

                #endregion _ADDITIONAL_TABLES_BLOCK_COPYING

                #region _CUSTOMERS_AND VISITS_TABLES_CORRECTION
                // added on 26/05/2020
                // CUSTOMERS AND VISITS TABLES UPDATE PART: //////////////////
                //if (!TablesStatus.CustomersTable_Corrected)
                //{
                //    DataLayer.SetTime("Customers", 2);
                //    txtStatus.Text = string.Format("Updating table \"{0}\" data ... {1} {2} {3}", "Customers", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectCustomersTable())
                //        TablesStatus.CustomersTable_Corrected = true;
                //    DataLayer.SetTime("Customers", 3);
                //}

                if (!TablesStatus.VisitsTable_Corrected)
                {
                    DataLayer.SetTime("Visits", 2);
                    txtStatus.Text = string.Format("Updating table \"{0}\" data ... {1} {2} {3}", "Visits", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CorrectVisitsTable())
                        TablesStatus.VisitsTable_Corrected = true;
                    DataLayer.SetTime("Visits", 3);
                }

                //if (!TablesStatus.BusinessBranches_Corrected) // condition commented on 09/08/2021
                //{
                //    DataLayer.SetTime("BusinessBranches", 2);
                //    txtStatus.Text = string.Format("Updating table \"{0}\" data ... {1} {2} {3}", "BusinessBranches", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectBusinessBranchesTable())
                //        TablesStatus.BusinessBranches_Corrected = true;
                //    DataLayer.SetTime("BusinessBranches", 3);
                //}

                // condition added on 08-09/07-08/2020 : /////////
                //if (!TablesStatus.Diarys_Corrected)
                //{
                //    DataLayer.SetTime("Diarys", 2);
                //    txtStatus.Text = string.Format("Updating table \"{0}\" data ... {1} {2} {3}", "Diarys", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectDiarysTable())
                //        TablesStatus.Diarys_Corrected = true;
                //    DataLayer.SetTime("Diarys", 3);
                //}

                //if (!TablesStatus.Insurers_Corrected)
                //{
                //    DataLayer.SetTime("Diarys", 2);
                //    txtStatus.Text = string.Format("Updating table \"{0}\" data ... {1} {2} {3}", "Insurers", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectInsurersTable())
                //        TablesStatus.Insurers_Corrected = true;
                //    DataLayer.SetTime("Insurers", 3);
                //}

                //if (!TablesStatus.TimeTable_Corrected)
                //{
                //    DataLayer.SetTime("TimeTable", 2);
                //    txtStatus.Text = string.Format("Updating table \"{0}\" data ... {1} {2} {3}", "TimeTable", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectTimeTable())
                //        TablesStatus.TimeTable_Corrected = true;
                //    DataLayer.SetTime("TimeTable", 3);
                //}
                // end condition added on 08-09/07-08/2020 ////////////////////
                // condition added on 28/12/2020: /////////////////////////////
                //if (!TablesStatus.Employees_Corrected)
                //{
                //    DataLayer.SetTime("Employees", 2);
                //    txtStatus.Text = string.Format("Updating table \"{0}\" data ... {1} {2} {3}", "Employees", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectEmployeesTable())
                //        TablesStatus.Employees_Corrected = true;
                //    DataLayer.SetTime("Employees", 3);
                //}
                // end condition added on 28/12/2020 //////////////////////////
                // END OF CUSTOMERS AND VISITS TABLES UPDATE PART /////////////
                #endregion _CUSTOMERS_AND_VISITS_TABLES_CORRECTION
            } // end condition if by total copying or records only copying, added on 03/08/2020
            
             /**/
             // END TEMPORARY COMMENTED FOR TZVIKA //////////////////

            if (optTransferAllData.Checked || optTransferFiles.Checked) // condition added on 03/08/2020
            {
                #region _DOCUMENTS_STORES_TABLE_BLOCK_COPYING
                // ADDED ON 25/01/2022 FOR TZVIKA ONLY : //
                //IndexNamesList = new List<string>();
                //if (!CheckIndexExists("Customers", "ind"))
                //{
                //    if (!AddTemporaryIndex("Customers", OLD_CODE_COL))
                //        MessageBox.Show("Failed to add temporary index to 'Customers' table", "Document Files Transfering");
                //}
                //if (!CheckIndexExists("Visits", "Visits"))
                //{
                //    if (!AddTemporaryIndex("Visits", OLD_CODE_COL, "Visits"))
                //        MessageBox.Show("Failed to add temporary index to 'Visits' table", "Document Files Transfering");
                //}
                //if (!CheckIndexExists("Debits", "Debits"))
                //{
                //    if (!AddTemporaryIndex("Debits", OLD_CODE_COL, "Debits"))
                //        MessageBox.Show("Failed to add temporary index to 'Debits' table", "Document Files Transfering");
                //}
                //DataLayer.MarkTransferProcessFinish();
                // END ADDED ON 25/01/2022 FOR TZVIKA ONLY //
                //DataLayer.CREATE_TEMPORARY_INDEX
                // added on 01/04/2020: //
                if (!TablesStatus.DocumentsStores_Copied)
                {
                    DataLayer.SetTime("DocumentsStatus");
                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "DocumentsStatus", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyDocumentsStoresTable(/*sourceConnection, targetConnection, transaction*/))
                        TablesStatus.DocumentsStores_Copied = true;
                    DataLayer.SetTime("DocumentsStatus", 1);
                }
                // end added on 01/04/2020

                // ADDED ON 12/09/2021 : /////////////
                bool exist = false;
                if (CheckFileTransferTemporaryTable(ref exist) && !exist)
                    CreateFileTranserTemporaryTable();
                // END ADDED ON 12/09/2021 ///////////

                // added on 05/08/2020 : /////////////
                if (!TablesStatus.Doc_ReferObl_Copied)
                {
                    DataLayer.SetTime("ReferenceStatus");
                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "ReferenceStatus", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyReferenceOrObligation(/*sourceConnection, targetConnection, transaction*/))
                        TablesStatus.Doc_ReferObl_Copied = true;
                    DataLayer.SetTime("ReferenceStatus", 1);
                }

                if (!TablesStatus.Doc_ScanPict_Copied)
                {
                    DataLayer.SetTime("ScanPictureStatus");
                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "ScanPictureStatus", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CopyScannedDocOrPicture(/*sourceConnection, targetConnection, transaction,*/ "scan_form") &&
                        CopyScannedDocOrPicture(/*sourceConnection, targetConnection, transaction,*/ "picture_form", "P"))
                        TablesStatus.Doc_ScanPict_Copied = true;
                    DataLayer.SetTime("ScanPictureStatus", 1);
                }
                // end added on 05/08/2020 ///////////
                // added on 06/04/2021 : /////////////
                if (!TablesStatus.Employees_Pictures_Copied)
                {
                    DataLayer.SetTime("EmployeePictureStatus");
                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "EmployeePictureStatus", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();
                    if (CopyEmployeesPictures())
                        TablesStatus.Employees_Pictures_Copied = true;
                    DataLayer.SetTime("EmployeePictureStatus", 1);
                }
                // end added on 06/04/2021 ///////////
                #endregion _DOCUMENT_STORES_TABLE_BLOCK_COPYING
            } // end condition if by total copying or files only copying, added on 03/08/2020

            // added on 06/08/2020 : ////////////
            if (IndexNamesList != null && IndexNamesList.Count > 0)
                RemoveTemporaryIndex(/*targetConnection, transaction*/);
            // end added on 06/08/2020 //////////

            //if (transaction != null)
            //{
            //    if (transaction.Connection != null &&
            //        transaction.Connection.State == ConnectionState.Open)
            //        transaction.Commit();
            //    transaction.Dispose();
            //}
            //CloseConnection(targetConnection);
            //CloseConnection(sourceConnection);
            //DataLayer.MarkTransferProcessFinish();  // ADDED on 18/11/2020; COMMENTED ON 09/01/2022 (WRITING LOG FILE THAT MARKS THE FINISH OF TRANSFERING PROCESS)
            txtStatus.Text = DataLayer.PROCESS_FINISHED_MESSAGE;    // added on 28/11/2019
            UpdateStatusMonitor();  // added on 04/01/2022

            return true;
        }

        private void UpdateStatusMonitor()
        {
            txtStatus.Refresh();
            txtStatus.Invalidate();
            Refresh();
            Invalidate();
            Application.DoEvents();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // function changed since o5/04/2020 : //
        private SqlConnection GetOpenedSqlConnection(string connString = null)
        {
            SqlConnection conn = null;
            string exception = null, innerException = null, errorMsg;
            // added on 05/04/2020 : ////////////
            if (string.IsNullOrEmpty(connString))
            {
                connString = GetTargetSqlConnectionString();
                if (string.IsNullOrEmpty(connString))
                    return conn;
            }
            // end added on 05/04/2020 //////////

            try
            {
                conn = new SqlConnection(connString);
                if (conn != null)
                {
                    conn.Open();
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage("Open Sql Connection to Target Database", TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    CloseConnection(conn);
                }
            }

            return conn;
        }

        private OdbcConnection GetOpenedOdbcConnection(string connString, bool alterConnection = false)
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
                    errorMsg = DataLayer.GetErrorMessage("Open Connection to Source Database", SrcDataSource, exception, innerException);
                    if (!alterConnection)   // CONDITION ADDED ON DEMAND OF SHAHAR ON 31/08/2021
                        MessageBox.Show(errorMsg, "TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    CloseConnection(conn);
                }
            }

            return conn;
        }

        private void CloseConnection(SqlConnection conn)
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

        private void CloseConnection(OdbcConnection conn)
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

        // 1
        private bool Copy_Table(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction,*/ string sourceTableName, string targetTableName, string primaryKeyName, params string[] added_fields)
        {
            // added on 13/08/2020 : ////////////
            bool needIndex = false, colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            // end added on 13/08/2020 //////////
            string errorMsg, exception = null, innerException = null, alter_field = null,
                default_value = string.Empty, tgtCommandText,   // added on 20/05/2021
                values = DataLayer.GetParametersSet(targetTableName);
            // added on 13/08/2020 : ////////////
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            // end added on 13/08/2020 : ////////
            string fields = values.Replace("@", "");
            // added on 27/12/2021 : /////////////////
            if (sourceTableName == "t_common_table")
                fields = fields.Replace(OLD_CODE_COL, primaryKeyName);
            // end added on 27/12/2021 ///////////////
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            // added on 13/08/2020 : ////////////
            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists)
                {
                    fields_array[fields_array.Length - 1] = string.IsNullOrEmpty(primaryKeyName) ? DataLayer.GetPrimaryKeyColNameByTable(targetTableName) : primaryKeyName;
                    needIndex = true;
                }
            }
            // end added on 13/08/2020 //////////
            // added on 27/12/2021 : /////////////////
            if (sourceTableName == "t_common_table")
                fields = fields.Replace(primaryKeyName, OLD_CODE_COL);
            // end added on 27/12/2021 ///////////////

            int rows = 0, records = 0, old_code = 0, new_value = 0, new_code;
            uint Qty = 0; // added on 26/01/2021
            bool status = true, skip = false;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            //using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                //cmdSrc.CommandText = string.Format(DataLayer.SELECT_SOURCE_COMMON_FORMAT, sourceTableName);   // commented on 25/11/2020
                cmdSrc.CommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName,
                    string.IsNullOrEmpty(primaryKeyName) ? string.Empty : DataLayer.ORDER_BY,   // corrected on 25/11/2020 & 05/01/2021
                    string.IsNullOrEmpty(primaryKeyName) ? string.Empty : primaryKeyName);      // corrected on 25/11/2020 & 05/01/2021

                if ( (sourceTableName == "timetabrem" ||  sourceTableName == "diaryremark") && added_fields != null && !string.IsNullOrEmpty(added_fields[0]))
                    cmdSrc.CommandText += string.Format(" ORDER BY {0}", added_fields[0]);
                //cmdSrc.CommandText += added_fields[0];    //test
                // added on 11/01/2021 : /////////////////////////////////////////// 
                else if (sourceTableName == "turn_surg")
                    cmdSrc.CommandText += string.Format(" ORDER BY {0}", "surgcode");
                // added on 26/05/2021 : ///////////////////////////////////////////
                else if (sourceTableName == "t_security_questions")
                    cmdSrc.CommandText += string.Format(" ORDER BY {0}", fields_array[0]);
                else if (sourceTableName == "cust_security_answers")
                    cmdSrc.CommandText += string.Format(" ORDER BY {0}, {1}", fields_array[0], fields_array[1]);
                // end added ////////////////////////////////////////////////////////

                //cmdTgt.CommandType = CommandType.Text;
                //cmdTgt.Connection = targetConnection;
                //cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                ////cmdTgt.Transaction = transaction;  // moved here on 13/08/2020
                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            // added on 03/03/2020 : /////////////////////
                            if (targetTableName.ToLower() == "businessbranches")
                                BusinessBranchRecords = records;
                            // end added on 03/03/2020 ///////////////////
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                                tgtCommandText = cmdTgt.CommandText;    // added on 20/05/2021
                                //cmdTgt.Transaction = transaction;  // moved here on 13/08/2020

                                while (reader.Read())
                                {
                                    // added on 03/11/2019 to avoid primary key duplications error in the proper tables
                                    if (targetTableName.ToLower() == "clinics" && reader["clinic_code"] != DBNull.Value)
                                    {
                                        int primary_key_code = Convert.ToInt32(reader["clinic_code"]);
                                        if (IsPrimaryKeyDuplication(/*targetConnection, transaction,*/ txtTgtCatalog.Text, targetTableName, "clinic_code", primary_key_code))
                                            continue;
                                    }
                                    if (targetTableName.ToLower() == "businessbranches" && reader["branch_code"] != DBNull.Value)
                                    {
                                        if (cmdTgt.CommandText != tgtCommandText)
                                            cmdTgt.CommandText = tgtCommandText;
                                        int primary_key_code = Convert.ToInt32(reader["branch_code"]);
                                        if (IsPrimaryKeyDuplication(/*targetConnection, transaction,*/ txtTgtCatalog.Text, targetTableName, "branch_code", primary_key_code))
                                        {
                                            if (primary_key_code == 1)
                                                //UpdateTargetRecord(txtTgtCatalog.Text, targetTableName, "branch_code", primary_key_code);
                                                cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, targetTableName, DataLayer.TAB_BUSINESSBRANCH_UPD_FIELDS);
                                            else
                                                continue;
                                        }
                                    }
                                    if (targetTableName.ToLower() == "turnsurgs" && reader["licence"] != DBNull.Value)
                                    {
                                        string primary_key_code = reader["licence"].ToString().Trim();
                                        if (DataLayer.LicensesList.Contains(primary_key_code))
                                        {
                                            DataLayer.Update_Error_File(string.Format(DataLayer.PKEY_DUPLICATION_ERROR_MSG_FRMT, "licence",
                                                "surgname", (reader["surgname"] == DBNull.Value) ? "" : reader["surgname"].ToString(),
                                                "id_num", (reader["id_num"] == DBNull.Value) ? "NULL" : reader["id_num"].ToString(),
                                                "licence", reader["licence"].ToString(), targetTableName));
                                            continue;
                                        }
                                        else
                                            DataLayer.LicensesList.Add(primary_key_code);
                                        if (IsPrimaryKeyDuplication(/*targetConnection, transaction,*/ txtTgtCatalog.Text, targetTableName, "licence", primary_key_code))
                                            continue;
                                    }
                                    // ADDED ON 22/06/2021 : ////////////////////////////////////////////////////
                                    if (targetTableName.ToLower() == "cpt4codes" &&
                                        reader["cpt4_code"] != DBNull.Value &&
                                        reader["cpt4_code"] != null)
                                    {
                                        if (Cpt4CodesList.Contains(Convert.ToInt32(reader["cpt4_code"])))
                                            continue;
                                    }
                                    // end added ////////////////////////////////////////////////////////////////
                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;   // added on 18/12/2019

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {   // added on 13/08/2020 : /////////////
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;
                                        // params array of foreign key and special fields checkup block: /////////////
                                        if (added_fields.Length == 1 && fields_array[index] == added_fields[0])
                                        {
                                            switch (added_fields[0])
                                            {
                                                case "default_district_code":
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value /*null*/);
                                                    break;
                                                case "insur_code":
                                                case "district_code":
                                                case "agent_code":
                                                case "branch_group_code":
                                                case "scope_code":
                                                case "oper_grouprepnum":
                                                case "demographic_code":
                                                case "dline":
                                                case "diaryremark_diarynum":    // added on 10/04/2022
                                                    // corrected on 07/10/2019 and on 18/12/2019 : ////
                                                    //cmdTgt.Parameters.AddWithValue(values_array[index],
                                                    //(reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                    //    DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) as object :
                                                    //    DBNull.Value as object);
                                                    if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                                    {
                                                        // corrected on 28/02/2022 : //////////////
                                                        if (targetTableName.ToLower() == "timetabrems" && fields_array[index] == "dline" && values_array[index].Contains(OLD_CODE_COL))
                                                            new_value = Convert.ToInt32(reader[fields_array[index]]);
                                                        else
                                                            // end corrected on 28/02/2022 ////////////
                                                            new_value = DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]);
                                                        if (new_value > 0)
                                                        {
                                                            // condition added on 29/05/2022 : ///////////////////////////////////////////////////////////
                                                            if (targetTableName.ToLower() == "timetabrems" && fields_array[index] == "dline" &&
                                                                IsPrimaryKeyDuplication(TgtIniCatalog, targetTableName, fields_array[index], new_value))
                                                            {
                                                                errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName,
                                                                    "Primary Key Duplication Error:",
                                                                    string.Format("dline {0} already exists in the table", new_value));
                                                                DataLayer.Update_Error_File(errorMsg);
                                                                skip = true;
                                                                break;
                                                            }
                                                            else
                                                                // end condition added on 29/05/2022 /////////////////////////////////////////////////////
                                                                cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                        }
                                                        else
                                                        {
                                                            skip = true;
                                                            break;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    }
                                                    // end corrected on 07/10/2019 and on 18/12/2019 //
                                                    break;
                                                // 
                                                case "city_code": // case corrected significantly on 09/06/2021
                                                    int param = (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                        DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) :
                                                        0;
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], (param > 0) ? param as object : DBNull.Value as object);
                                                    break;
                                                default:
                                                    cmdTgt.Parameters.AddWithValue(values_array[index],
                                                    (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                     DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) as object :
                                                     DataLayer.DEFAULT_FKEY_VALUE as object);
                                                    break;
                                            }
                                        } // end of params array of foreign key and special fields checkup block /////
                                        else if (added_fields.Length > 1 && fields_array[index] == added_fields[1])
                                        {
                                            switch (added_fields[1])
                                            {
                                                case "city_code":   // case corrected significantly on 09/06/2021
                                                    int param = (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                        DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) :
                                                        0;
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], (param > 0) ? param as object : DBNull.Value as object);
                                                    break;
                                            }
                                        }
                                        // condition added on 10/04/2022 : ////
                                        else if (string.IsNullOrWhiteSpace(fields_array[index]) && targetTableName.ToLower() == "diaryremarks")
                                        {
                                            var param = reader[fields_array[1]];
                                            cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                        }
                                        // end condition added on 10/04/2022 //
                                        else
                                        {
                                            if (targetTableName.ToLower() == "clinics" && fields_array[index] == "city_code")
                                                continue;
                                            var param = (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field)) ?
                                                    DataLayer.GetAlterFieldValue(reader[alter_field], targetTableName, fields_array[index]) /*reader[alter_field]*/ :   // corrected on 24/06/2021
                                                    ((DataLayer.IsSpecialFieldType2(targetTableName, fields_array[index], ref default_value)) ?
                                                    default_value as object :
                                                    reader[fields_array[index]]);
                                            //if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            if (param != DBNull.Value && param != null)
                                            {
                                                string typeName = param.GetType().Name; // reader[fields_array[index]].GetType().Name - added on 25/02/2020
                                                string alt_fieldValue = null;   // added on 09/08/2021
                                                // condition added on 05/11/2019:   //
                                                if (targetTableName.ToLower() == "opers" && fields_array[index] == "timepermit")
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], (int)Convert.ToDateTime(param.ToString()).TimeOfDay.TotalMinutes as object);
                                                // end condition added on 05/11/2019
                                                // condition added on 19/05/2020 :  //
                                                else if (targetTableName.ToLower() == "insurers" && fields_array[index] == "selfpay")
                                                {
                                                    param = (param.ToString() == "1" ? "y" : "n");
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                }
                                                // end condition added on 19/05/2020
                                                // condition added on 09/06/2020 : //
                                                else if (targetTableName.ToLower() == "turnsurgs" && fields_array[index] == "licence")
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param.ToString().Trim() as object);
                                                }
                                                // end condition added on 09/06/2020 ////
                                                // condition added on 09/08/2021 : //////
                                                else if (DataLayer.IsWrongNullableFieldValue(targetTableName, fields_array[index], param.ToString().Trim(), out alt_fieldValue))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], string.IsNullOrEmpty(alt_fieldValue) ? DBNull.Value as object : alt_fieldValue as object);
                                                // end condition added on 09/08/2021 ////
                                                // condition added on 25/02/2020 :  /////
                                                else if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[fields_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], (targetTableName.ToLower() == "visits" && fields_array[index] == "visit_date") ? reader["date_actual"] : DateTime.Now);   // corrected on 11/12/2019
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                // end condition added on 25/02/2020    
                                                else
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                // condition added on 07/10/2019://
                                                if (targetTableName.ToLower() == "clinics" && fields_array[index] == "city")
                                                    cmdTgt.Parameters.AddWithValue("@city_code", DataLayer.GetCityCode(param.ToString()) as object);
                                                // end condition added on 07/10/2019
                                            }
                                            else // if NULL
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], /*reader[fields_array[index]]*/param.GetType().Name) as object);
                                                    if (targetTableName.ToLower() == "clinics" && fields_array[index] == "city")
                                                        cmdTgt.Parameters.AddWithValue("@city_code", DBNull.Value as object);
                                                }
                                            }
                                        }
                                    } // end for

                                    // added on 18/12/2019 : //
                                    if (skip)
                                        continue;
                                    // end added on 18/12/2019

                                    //cmdTgt.Transaction = transaction; //commented here on 13/08/2020
                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++; // added here
                                        Qty++;    // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, targetTableName, rows, "rows from", records);
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                //SqlConnection auxTargetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection; //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                //cmdAux.Transaction = transaction;
                                                old_code = Convert.ToInt32(reader[primaryKeyName]);
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                }
                                                //CloseConnection(auxTargetConnection);
                                            }
                                        }
                                    }
                                }   // end loop by reader.Read()
                            }
                            CloseConnection(targetConnection);
                        } // end condition block if reader.HasRows()
                        reader.Close();
                    }
                    // condition added on 13/08/2020 : ////
                    // COMMENTED ON 06/09/2020 FOR THE CASE OF DR.HIRSH/GALIT
                    if (needIndex && colExists)
                        Dummy();
                    //  AddTemporaryIndex(cmdTgt, targetTableName);
                    // END COMMENTED ON 06/09/2020
                    // end condition added on 13/08/2020 //
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //if (transaction != null)
                        //{
                        //    if (transaction.Connection != null && transaction.Connection.State == ConnectionState.Open)
                        //        transaction.Rollback();
                        //    transaction.Dispose();
                        //}
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }

                    // PART ADDED FOR TEST PURPOSES ONLY : ///////////////
                    int count = 0;
                    count = DataLayer.InsurerCodes.Count;
                    count = DataLayer.DistrictCodes.Count;
                    count = DataLayer.BranchCodes.Count;
                    count = DataLayer.StatusCodes.Count;
                    count = DataLayer.EmployeeCodes.Count;

                    count = DataLayer.DepartmentCodes.Count;
                    count = DataLayer.SpecializationCodes.Count;
                    count = DataLayer.RoomCodes.Count;

                    count = DataLayer.ReasonVisitCodes.Count;
                    count = DataLayer.ArriveSourceCodes.Count;
                    count = DataLayer.TargetCodes.Count;
                    count = DataLayer.CustVerificatCodes.Count;
                    count = DataLayer.DelReasonCodes.Count;

                    count = DataLayer.CommonTableCodes.Count;
                    count = DataLayer.OperCodes.Count;
                    count = DataLayer.PriceGroupsCodes.Count;
                    count = DataLayer.BusinessBranchGroupsCodes.Count;
                    count = DataLayer.ScopeCodes.Count;
                    
                    // END PART ADDED FOR TEST PURPOSES ONLY /////////////
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);  // added on 26/01/2021

            return status;
        }

        // 2
        private bool Copy_Table(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction,*/ string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText, List<string> fkeysList)
        {
            // added on 06/08/2020 : ////////////
            bool needIndex = false, colExists = CheckColumnExsistance(/*targetConnection, transaction, */targetTableName, OLD_CODE_COL);
            // end added on 06/087/2020 //////////
            string errorMsg, exception = null, innerException = null, typeName = string.Empty, // added on 19/01/2021
                alter_field = null, default_value = string.Empty, alter_value = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName);
            // added on 06/08/2020 : ////////////
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            // end added on 08/08/2020 : ////////
            // added on 26/05/2021 : ////////////
            if (targetTableName.ToLower() == "debits" && !is_acc_prime)
                values = values.Replace(string.Format(",@{0}", "acc_prime"), "");
            // end added on 26/05/2021 //////////
            string fields = values.Replace("@", "");

            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            // added on 06/08/2020 : ////////////
            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists && !string.IsNullOrEmpty(primaryKeyName))
                {
                    fields_array[fields_array.Length - 1] = primaryKeyName;
                    needIndex = true;
                }
            }
            // end added on 06/08/2020 //////////
            // added on 28/01/2021 : ////////////
            if (targetTableName.ToLower() == "defaultdistrictforbusinessbranches")
            {
                fields_array.SetValue("business_branch_code", 0);
            }
            // end added on 28/01/2021 //////////

            int rows = 0, records = 0, old_code = 0, new_value = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021
            bool status = true, skip = false;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            using (OdbcCommand cmdSrc = new OdbcCommand())
            //using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText ?? string.Format(DataLayer.SELECT_SOURCE_COMMON_FORMAT, sourceTableName);
                //cmdSrc.CommandTimeout = 1000;
                //cmdTgt.CommandType = CommandType.Text;
                //cmdTgt.Connection = targetConnection;
                //cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                //cmdTgt.Transaction = transaction;  // moved here on 13/08/2020
                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                                //cmdTgt.CommandTimeout = 1000;
                                while (reader.Read())
                                {
                                    if (!string.IsNullOrEmpty(primaryKeyName) &&  // added on 28/01/2021
                                        IsSkipCondition(targetTableName, primaryKeyName, reader))
                                        continue;
                                    // added on 13/10/2019 to avoid records duplications in the "customers" table
                                    if (targetTableName.ToLower() == "customers" && reader["first_name"] != DBNull.Value && reader["last_name"] != DBNull.Value &&
                                        reader["id_num"] != DBNull.Value && reader["id_num"].ToString().Trim().Length != 0 && reader["pasport"] != DBNull.Value &&
                                        reader["pasport"].ToString().Trim().Length != 0)
                                    {
                                        if (!CheckCustomersDataRowDuplication(/*targetConnection, transaction,*/ txtTgtCatalog.Text,
                                            reader["first_name"].ToString(), reader["last_name"].ToString(),
                                            reader["id_num"].ToString(), reader["pasport"].ToString()))
                                        {
                                            DataLayer.SkippedCustomersList.Add(Convert.ToInt32(reader[primaryKeyName]));
                                            continue;
                                        }
                                    }

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;   // added on 18/12/2019

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {   // added on 06/08/2020 : /////////////     
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;
                                        // condition added on 20/05/2020 : /////////
                                        if (targetTableName.ToLower() == "debits" &&
                                            fields_array[index] == "acc_prime" &&
                                            !is_acc_prime)
                                            continue;
                                        // condition added on 10/04/2022 : ////////////////
                                        if (targetTableName.ToLower() == "managelinerems" && (fields_array[index] == "TimeTable_dline" || fields_array[index] == OLD_CODE_COL))
                                        {
                                            // condition added on 10/05/2022 : ////////////////////
                                            if (fields_array[index] == "TimeTable_dline")
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            else
                                            // end condition added on 10/05/2022 //////////////////
                                                cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[0]] as object);
                                            cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[0]] as object);
                                            continue;
                                        }
                                        // end condition added on 10/04/2022 //////////////
                                        string validated = null;    // added on 26/05/2020
                                        // end condition added on 20/05/2020 ///////
                                        if (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field))
                                            typeName = reader[alter_field].GetType().Name;
                                        else
                                            // end condition added on 22/03/2021 ////////
                                            typeName = (fields_array[index] == "acc_prime") ? "String" : reader[fields_array[index]].GetType().Name;  // added on 19/01/2021; corrected on 26/04/2021

                                        if (fkeysList.Contains(fields_array[index]))
                                        {
                                            // corrected on 18/12/2019 : //////////
                                            //cmdTgt.Parameters.AddWithValue(values_array[index],
                                            //    (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                            //        DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) as object :
                                            //        DBNull.Value as object);
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                new_value = DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]);
                                                if (new_value > 0)
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                }
                                                else
                                                {
                                                    // condition added on 09/06/2021 :
                                                    if (fields_array[index] == "city_code")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    // condition added on 12/04/2022 : ////////
                                                    else if (targetTableName.ToLower() == "timetable" && fields_array[index] != "diarynum")
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                        DataLayer.Update_Error_File(DataLayer.GetErrorMessage(TgtDataSource, targetTableName, primaryKeyName, reader[primaryKeyName].ToString(), fields_array[index], reader[fields_array[index]].ToString()));
                                                        continue;
                                                    }
                                                    // end condition added on 12/04/2022
                                                    else // end condition added on 09/06/2021
                                                    {
                                                        skip = true;
                                                        break;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                            // end corrected on 18/12/2019 ////////
                                        }
                                        // added on 20/05/2020 : /////////////
                                        else if (targetTableName.ToLower() == "debits" && fields_array[index] == "acc_prime")   // if corrected to else if on 26/05/2020
                                        {
                                            string param = GetAccPrimeForDebit(int.Parse(reader["line_code"].ToString()), (reader["acc_add"].ToString() ?? string.Empty).Trim());
                                            cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                        }
                                        // end added on 20/05/2020 ///////////
                                        else if ((targetTableName.ToLower() == "customers" || targetTableName.ToLower() == "debits") && DataLayer.IsSpecialFieldType(targetTableName, fields_array[index], reader[fields_array[index]].ToString(), ref alter_value))
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index], alter_value as object);
                                        }
                                        else if (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field))
                                        {
                                            if (reader[alter_field] != DBNull.Value && reader[alter_field] != null)
                                                cmdTgt.Parameters.AddWithValue(values_array[index], reader[alter_field] as object);
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                        else if (DataLayer.IsSpecialFieldType2(targetTableName, fields_array[index], ref default_value))
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index], default_value as object);
                                        }
                                        else
                                        {
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                //string typeName = reader[fields_array[index]].GetType().Name;
                                                string alt_fieldValue = null;   // added on 09/08/2021
                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[fields_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                    {
                                                        // condition added on 23/05/2021 : ////////
                                                        if (targetTableName.ToLower() == "visits" && fields_array[index] == "placement_date")
                                                        {
                                                            DateTime placement_date = DateTime.Parse(reader[fields_array[index]].ToString()).Date;
                                                            TimeSpan placement_time = TimeSpan.Parse(reader["placement_time"].ToString());
                                                            DateTime combinedDT = placement_date.Add(placement_time);
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], combinedDT as object);
                                                        }
                                                        else
                                                            // end condition added on 23/05/2021 ////// 
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                    }
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                        {
                                                            // condition added on 15/06/2020 : ////////
                                                            if (targetTableName.ToLower() == "timetable" && fields_array[index] == "ddate")
                                                            {
                                                                skip = true;
                                                                break;
                                                            }
                                                            // added on 25/04/2022 : //////////////////////////////////
                                                            else if (targetTableName.ToLower() == "visits" && (
                                                                fields_array[index] == "visit_date" ||
                                                                fields_array[index] == "date_actual"))
                                                            {
                                                                object corrected_date = DataLayer.GetCorrectedDate(reader[fields_array[index]].ToString());
                                                                if (corrected_date != null)
                                                                {
                                                                    cmdTgt.Parameters.AddWithValue(values_array[index], corrected_date/* as object*/);
                                                                }
                                                                else
                                                                {
                                                                    skip = true;
                                                                    break;
                                                                }
                                                            }
                                                            // end added on 25/04/2022 ////////////////////////////////
                                                            else if (targetTableName.ToLower() == "delappointments" && fields_array[index] == "ddate")
                                                            {
                                                                StringBuilder sb = new StringBuilder(reader[fields_array[index]].ToString());
                                                                string sdate = sb.Replace("/50", "/20").Replace("/40", "/20").Replace("/30", "/20").ToString();
                                                                //DateTime ddate = DateTime.Parse(sdate).Date;
                                                                //DateTime ddate = Convert.ToDateTime(sdate).Date;
                                                                DateTime ddate = new DateTime();
                                                                if (!DateTime.TryParse(sdate, out ddate))
                                                                {
                                                                    skip = true;
                                                                    break;
                                                                }
                                                                else
                                                                    cmdTgt.Parameters.AddWithValue(values_array[index], ddate as object);
                                                            }
                                                            else
                                                                // end condition added on 15/06/2020 //////
                                                                cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now as object);  // corrected on 13/01/2022
                                                        }
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                // condition added on 20/09/2021 : ////////////////
                                                else if (typeName == "TimeSpan")
                                                {
                                                    if (targetTableName.ToLower() == "employeeopers" && fields_array[index] == "timepermit")
                                                    {
                                                        //DateTime time = Convert.ToDateTime(reader[fields_array[index]]);
                                                        TimeSpan time = TimeSpan.Parse(reader[fields_array[index]].ToString());
                                                        int param = Convert.ToInt32(time.TotalMinutes);
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    }
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                }
                                                // end condition added on 20/09/2021 //////////////
                                                // added here on 09/08/2021 : ////// 
                                                else if (DataLayer.IsWrongNullableFieldValue(targetTableName, fields_array[index], reader[fields_array[index]].ToString().Trim(), out alt_fieldValue))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], string.IsNullOrEmpty(alt_fieldValue) ? DBNull.Value as object : alt_fieldValue as object);
                                                // added here on 26/05/2020 : //////
                                                else if (targetTableName.ToLower() == "customers" && typeName == "String" &&
                                                    IsCustomersSpecialFields(targetTableName, fields_array[index], reader[fields_array[index]].ToString().Trim(), ref validated))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], string.IsNullOrEmpty(validated) ? DBNull.Value as object : validated as object);
                                                // end added on 26/05/2020 ////////
                                                // added on 09/06/2020 : /////////////
                                                else if (targetTableName.ToLower() == "visits" && fields_array[index] == "licence")
                                                {
                                                    string param = reader[fields_array[index]].ToString().Trim();
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                }
                                                // end added on 09/06/2020 ///////////
                                                // added here on 08/07/2020 : /////
                                                else if (targetTableName.ToLower() == "diarys" && fields_array[index] == "form_code")
                                                {
                                                    if (reader[fields_array[index]].ToString().Trim() == string.Empty ||
                                                        reader[fields_array[index]].ToString().Trim() == "0")   // condition added on 22/09/2020
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    // condition added on 29/09/2020 : ////////////////
                                                    else
                                                    {
                                                        int old_form_code = Convert.ToInt32(reader[fields_array[index]].ToString().Trim());
                                                        int new_form_code = GetNewFormCodeByOldOne(old_form_code);
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], (new_form_code > 0) ? new_form_code as object : DBNull.Value as object);
                                                    }
                                                    // end condition added on 29/09/2020/////////////// 
                                                }
                                                // end added on 08/07/2020 ////////
                                                else
                                                {
                                                    // added on 01/03/2020 : //////////////////////////
                                                    if (fields_array[index] == "branch_code" && targetTableName.ToLower() == "visits" && BusinessBranchRecords == 0)  // txtTgtCatalog.Text == "hebetim" // corrected on 03/03/2020 
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    // added  on 03/03/2020: //////////////////////////
                                                    else if (fields_array[index] == "isRemoted" && targetTableName.ToLower() == "diarys" &&
                                                        reader[fields_array[index]].ToString() != "y" && reader[fields_array[index]].ToString() != "n")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], "n" as object);
                                                    // end added on 03/03/2020 ////////////////////////
                                                    else
                                                        // end added on 01/03/2020 ////////////////////////
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                }
                                            }
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                {
                                                    if (DataLayer.IsNullableForeignKeyValue(targetTableName, fields_array[index]) ||
                                                        DataLayer.IsNullableSpecialFieldValue(targetTableName, fields_array[index]))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    else
                                                    {   // additions and corrections since 13/06/2021 : /////
                                                        string defaultValue = DataLayer.GetDefaultValue(targetTableName, fields_array[index], typeName);
                                                        //cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], typeName) as object); // corrected on 19/01/2021
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], defaultValue == null? DBNull.Value as object : defaultValue as object); // changeded on 13/06/2021
                                                        // end additions and corrections since 13/06/2021 ///
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    // added on 18/12/2019 : //
                                    if (skip)
                                        continue;
                                    // end added on 18/12/2019

                                    //cmdTgt.Transaction = transaction; // commented here on 13/08/2020
                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++; // added here
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, targetTableName, rows, "rows from", records);
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                //SqlConnection auxTargetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                //cmdAux.Transaction = transaction;
                                                old_code = Convert.ToInt32(reader[primaryKeyName]);
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                    // added on 30/08/2022 : //////////////////////
                                                    if (targetTableName.ToLower() == "visits" && new_code > 0)
                                                    {
                                                        if (reader["firstdebit"] != DBNull.Value && reader["firstdebit"] != null)
                                                        {
                                                            int firstdebit = Convert.ToInt32(reader["firstdebit"]);
                                                            DataLayer.FirstDebitInfo.Add(new_code, firstdebit);
                                                        }
                                                    }
                                                    // end added on 30/08/2022 ////////////////////
                                                }
                                                //CloseConnection(auxTargetConnection);
                                            }
                                        }
                                    }
                                }   // loop by reader.Read()
                                CloseConnection(targetConnection);
                            } // SQL INSERT
                            reader.Close();
                        }   // condition block if reader
                    }
                    // added on 01/07/2020 : ////
                    // COMMENTED ON 06/09/2020 FOR THE CASE OF DR.HIRSH/GALIT
                    if (needIndex && colExists)
                        Dummy();
                    //  AddTemporaryIndex(cmdTgt, targetTableName);
                    // end added on 01/07/2020 //
                    // END COMMENTED ON 06/09/2020
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //if (transaction != null)
                        //{
                        //    if (transaction.Connection != null && transaction.Connection.State == ConnectionState.Open)
                        //        transaction.Rollback();
                        //    transaction.Dispose();
                        //}
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }

                    // PART ADDED FOR TEST PURPOSES ONLY : /////
                    int count = DataLayer.CustomerCodes.Count;
                    count = DataLayer.DiaryCodes.Count;
                    count = DataLayer.VisitCodes.Count;
                    count = DataLayer.DebitCodes.Count;
                    count = DataLayer.TimetableCodes.Count;
                    count = DataLayer.DelAppointmentCodes.Count;
                    count = DataLayer.FirstDebitInfo.Count; // added on 30/08/2022

                    count = DataLayer.SkippedCustomersList.Count;
                    count = DataLayer.SkippedVisitsList.Count;
                    count = DataLayer.SkippedDebitsList.Count;
                    count = DataLayer.SkippedTimetableList.Count;
                    // END PART ADDED FOR TEST PURPOSES ONLY ///
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }

        // 3
        private bool Copy_Table(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction,*/ string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText, List<string> fkeysList, Dictionary<string, string> fieldsMatch)
        {
            // added on 13/08/2020 : ////////////
            bool needIndex = false, colExists = CheckColumnExsistance(/*targetConnection, transaction,*/ targetTableName, OLD_CODE_COL);
            // end added on 13/08/2020 //////////
            string errorMsg, exception = null, innerException = null,
                default_value = string.Empty, alter_field = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName);
            // added on 13/08/2020 : ////////////
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            // end added on 13/08/2020 : ////////
            string fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            // added on 13/08/2020 : ////////////
            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists)
                {
                    fields_array[fields_array.Length - 1] = primaryKeyName;
                    needIndex = true;
                }
            }
            // end added on 13/08/2020 //////////

            int rows = 0, records = 0, old_code = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021
            bool status = true;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            //using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText ?? string.Format(DataLayer.SELECT_SOURCE_COMMON_FORMAT, sourceTableName);

                //cmdTgt.CommandType = CommandType.Text;
                //cmdTgt.Connection = targetConnection;
                //cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                //cmdTgt.Transaction = transaction;   // moved here on 13/08/2020
                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {   // added on 13/08/2020 : /////////////     
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;
                                        var param = (fieldsMatch.Count > 0 && fieldsMatch.ContainsKey(fields_array[index]) && fieldsMatch.TryGetValue(fields_array[index], out alter_field)) ?
                                                reader[alter_field] : reader[fields_array[index]] as object;
                                        if (fkeysList.Contains(fields_array[index]))
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index],
                                                (param != DBNull.Value && param != null) ?
                                                 DataLayer.GetNewCode(Convert.ToInt32(param), targetTableName, fields_array[index]) as object :
                                                 /*DataLayer.DEFAULT_FKEY_VALUE*/ DBNull.Value as object);
                                        }
                                        else
                                        {
                                            if (param != DBNull.Value && param != null)
                                            {
                                                string typeName = param.GetType().Name;

                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(param.ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now);
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                else
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                }
                                            }
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], param.GetType().Name) as object);
                                            }
                                        }
                                    }
                                    //cmdTgt.Transaction = transaction; // commented here on 13/08/2020
                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++; // added here
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, targetTableName, rows, "rows from", records);
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                //SqlConnection auxTargetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                //cmdAux.Transaction = transaction;
                                                old_code = Convert.ToInt32(reader[primaryKeyName]);
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                }
                                                //CloseConnection(auxTargetConnection);
                                            }
                                        }
                                    }
                                }   // end loop by reader.Read()
                                CloseConnection(targetConnection);
                            }
                            reader.Close();
                        } // end condition block if reader
                    }
                    // added on 13/08/2020 : ////
                    // COMMENTED ON 06/09/2020 FOR THE CASE OF DR.HIRSH/GALIT
                    if (needIndex && colExists)
                        Dummy();
                    //AddTemporaryIndex(cmdTgt, targetTableName);
                    // end added on 13/08/2020 //
                    // END COMMENTED ON 06/09/2020
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //if (transaction != null)
                        //{
                        //    if (transaction.Connection != null && transaction.Connection.State == ConnectionState.Open)
                        //        transaction.Rollback();
                        //    transaction.Dispose();
                        //}
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }

        // 4
        private bool Copy_Table(/*SqlConnection targetConnection, SqlTransaction transaction,*/ string targetTableName, string primaryKeyName)
        {
            string errorMsg, exception = null, innerException = null,
                values = DataLayer.GetParametersSet(targetTableName),
                fields = values.Replace("@", "");
            string[] delReasonArray = DelReasonList.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            int rows = 0, records = delReasonArray.Length, old_code = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021
            bool status = true; //need_convert = false;
            if (records <= 0)
                return status;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                //cmdTgt.Transaction = transaction;   // moved here on 13/08/2020
                try
                {
                    foreach (string item in delReasonArray)
                    {
                        if (int.TryParse(item, out old_code))
                        {
                            if (cmdTgt.Parameters.Count > 0)
                                cmdTgt.Parameters.Clear();

                            cmdTgt.Parameters.AddWithValue("reason", GetDefaultDelReasonDescription(old_code) as object);
                            cmdTgt.Parameters.AddWithValue(OLD_CODE_COL, old_code as object);   // added on 13/08/2020

                            //cmdTgt.Transaction = transaction; // commneted here on 13/08/2020
                            if (cmdTgt.ExecuteNonQuery() > 0)
                            {
                                rows++;
                                Qty++;  // added on 26/01/2021
                                if (!string.IsNullOrEmpty(primaryKeyName))
                                {
                                    using (SqlCommand cmdAux = new SqlCommand())
                                    {
                                        //SqlConnection auxTargetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                        cmdAux.CommandType = CommandType.Text;
                                        cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                        cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                        //cmdAux.Transaction = transaction;
                                        new_code = 0;
                                        if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                        {
                                            DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                        }
                                        //CloseConnection(auxTargetConnection);
                                    }
                                }
                            }
                        }
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //if (transaction != null)
                        //{
                        //    if (transaction.Connection != null && transaction.Connection.State == ConnectionState.Open)
                        //        transaction.Rollback();
                        //    transaction.Dispose();
                        //}
                        status = false;
                    }
                    CloseConnection(targetConnection);

                    // PART ADDED FOR TEST PURPOSES ONLY : ///////////////
                    int count = DataLayer.DelReasonCodes.Count;
                    // END PART ADDED FOR TEST PURPOSES ONLY /////////////
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }

        // overloaded function added on 21/01/2021 : ////////////////
        // 5
        private bool Copy_Table(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText, List<string> auxiliarList, params string[] added_fields)
        {
            bool needIndex = false, colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            string errorMsg, exception = null, innerException = null, typeName = string.Empty,
                default_value = string.Empty, alter_value = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName);   // alter_field = null, 
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            string fields = values.Replace("@", "");
            // string[] fields_array = fields.Split(',');    // commented on 22/04/2021
            // corrected on 22/04/2021 : /////////////
            string[] fields_array = (targetTableName.ToLower() == "surgpay") ?
                fields.Replace("aun", "oun").Split(',') :
                fields.Split(',');
            // end corrected on 22/04/2021 ///////////
            string[] values_array = values.Split(',');

            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists)
                {
                    fields_array[fields_array.Length - 1] = primaryKeyName;
                    needIndex = true;
                }
            }

            int rows = 0, records = 0, aux_code = 0, old_code = 0, new_value = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021
            bool status = true, skip = false;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText ?? string.Format(DataLayer.SELECT_SOURCE_COMMON_FORMAT, sourceTableName);

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                                // correction added on 22/04/2021 : //////
                                if (targetTableName.ToLower() == "surgpay")
                                {
                                    int index = cmdTgt.CommandText.IndexOf("percent");
                                    if (index >= 0)
                                    {
                                        cmdTgt.CommandText = cmdTgt.CommandText.Insert(index, "[").Insert(index + "percent".Length + 1, "]");
                                    }
                                }
                                // end correction added on 22/04/2021 ////

                                while (reader.Read())
                                {
                                    if (IsSkipCondition(targetTableName, primaryKeyName, reader))
                                        continue;

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;

                                        typeName = reader[fields_array[index]].GetType().Name;  // added on 19/01/2021

                                        if (auxiliarList.Contains(fields_array[index]))
                                        {
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                aux_code = Convert.ToInt32(reader[fields_array[index]]);
                                                new_value = (aux_code == 0) ?
                                                    aux_code :
                                                    DataLayer.GetNewCode(aux_code, targetTableName, fields_array[index]);
                                                cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                        else if (added_fields.Length == 1 && fields_array[index] == added_fields[0])
                                        {
                                            switch (added_fields[0])
                                            {
                                                case "surg_code":
                                                    if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                                    {
                                                        new_value = DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]);
                                                        if (new_value > 0)
                                                        {
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                        }
                                                        else
                                                        {
                                                            skip = true;
                                                            break;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    }
                                                    break;
                                            }
                                        } // end of params array of foreign key and special fields checkup block /////
                                        else
                                        {
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[fields_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                        {
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now as object);
                                                        }
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                else
                                                {
                                                    // ADDITIONS AND CORRECTIONS SINCE 07/07/2021 : /////////////////////////////////////////////////
                                                    var param = reader[fields_array[index]];
                                                    if (targetTableName.ToLower() == "surgpay" && fields_array[index] == "level")
                                                        param = DataLayer.GetNewLevel(param.ToString());
                                                    //cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);   // commented on 07/07/2021
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    // END ADDITIONS AND CORRECTIONS SINCE 07/07/2021 
                                                }
                                            }
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                // condition added on 08/07/2021 : ///////////////////////////////////////////////////////////// 
                                                else if (targetTableName.ToLower() == "surgpay" && fields_array[index] == "date_actual")
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now as object);
                                                // end condition added on 08/07/2021 ///////////////////////////////////////////////////////////
                                                else
                                                {
                                                    if (DataLayer.IsNullableForeignKeyValue(targetTableName, fields_array[index]) ||
                                                        DataLayer.IsNullableSpecialFieldValue(targetTableName, fields_array[index]))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], typeName) as object);   // corrected on 19/01/2021
                                                }
                                            }
                                        }
                                    }

                                    if (skip)
                                        continue;

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, targetTableName, rows, "rows from", records);
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                old_code = Convert.ToInt32(reader[primaryKeyName]);
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                }
                                            }
                                        }
                                    }
                                }   // loop by reader.Read()
                                CloseConnection(targetConnection);
                            } // SQL INSERT
                            reader.Close();
                        }   // condition block if reader
                    }
                    if (needIndex && colExists)
                        Dummy();
                    //  AddTemporaryIndex(cmdTgt, targetTableName);
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }

                    // PART ADDED FOR TEST PURPOSES ONLY : /////
                    int count = DataLayer.SurgPayCodes.Count;
                    // END PART ADDED FOR TEST PURPOSES ONLY ///
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }
        // end of overloaded function added on 21/01/2021 ///////////

        // function added on 14/06/2021 : /////////////////////////////////////////////////////////
        private bool CopyMedicalSheetsTable(string sourceTableName, string targetTableName, string primaryKeyName, string foreignKeyName, string commandText = "")
        {
            string errorMsg, exception = null, innerException = null, text_per_line = null;     
            StringBuilder sb = new StringBuilder();
            MedicalSheetsList = new Dictionary<int, MedicalSheet>();

            int records = 0, cust_num = 0, line_num, old_code = 0, rows = 0;
            bool status = true;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType  = CommandType.Text;
                cmdSrc.Connection   = sourceConnection;
                cmdSrc.CommandText  = string.IsNullOrEmpty(commandText) ?
                    string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, 
                    sourceTableName, DataLayer.ORDER_BY, "unique_line, cust_num, line_num") :
                    commandText;
                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            while (reader.Read())
                            {
                                rows++;
                                old_code = Convert.ToInt32(reader["unique_line"]);
                                cust_num = Convert.ToInt32(reader["cust_num"]);
                                line_num = Convert.ToInt32(reader["line_num"]);
                                text_per_line = reader["text_l"].ToString();
                                if (!MedicalSheetsList.ContainsKey(cust_num))
                                {
                                    MedicalSheet medicalSheet = new MedicalSheet();
                                    medicalSheet.old_code = old_code;
                                    medicalSheet.sbText = new StringBuilder();
                                    if (!string.IsNullOrEmpty(text_per_line) && text_per_line.Trim().Length > 0)
                                        medicalSheet.sbText.Append(text_per_line).Append("; ");
                                    MedicalSheetsList.Add(cust_num, medicalSheet);
                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(text_per_line) && text_per_line.Trim().Length > 0)
                                        MedicalSheetsList[cust_num].sbText.Append(text_per_line).Append("; ");
                                }
                            }   // end loop by reader.Read()
                        } // end if by Reader
                        reader.Close();
                    } // end using by Reader

                    if (MedicalSheetsList.Count > 0)
                        status = InsertToMedicalSheetsTable(targetTableName, primaryKeyName, foreignKeyName);

                } // end try block
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            } // end using by ODBC Command

            return status;
        }

        private bool InsertToMedicalSheetsTable(string targetTableName, string primaryKeyName, string foreignKeyName)
        {
            bool status = true, colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            string values = DataLayer.GetParametersSet(targetTableName);
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            string fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            int cust_num = 0, new_cust_num = 0, old_code = 0;
            string full_text, error;


            using (SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString))
            {
                using (SqlCommand cmdTgt = new SqlCommand())
                {
                    cmdTgt.CommandType = CommandType.Text;
                    cmdTgt.Connection = targetConnection;
                    cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                    foreach (KeyValuePair<int, MedicalSheet> medicalSheet in MedicalSheetsList)
                    {
                        cust_num    = medicalSheet.Key;
                        old_code    = medicalSheet.Value.old_code;
                        full_text   = medicalSheet.Value.sbText.ToString().TrimEnd().TrimEnd(SEMICOLON);
                        if (cust_num > 0)
                        {
                            new_cust_num = DataLayer.GetNewCode(cust_num, targetTableName, foreignKeyName);
                            if (new_cust_num > 0)
                            {
                                status &= InsertToMedicalSheetsTable(cmdTgt, fields_array, values_array, new_cust_num, old_code, full_text, targetTableName, primaryKeyName, foreignKeyName, colExists);
                            }
                            else
                            {
                                error = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, 
                                    string.Format("FK parameter cust_num = {0} does not exists in Customesr table.", new_cust_num), "");
                                DataLayer.Update_Error_File(error);
                            }

                        }
                    }
                }
                targetConnection.Close();
            }

            return status;
        }

        private bool InsertToMedicalSheetsTable(SqlCommand cmdTgt, string [] fields_array, string [] values_array, int cust_num, int old_code, string full_text, string targetTableName, string primaryKeyName, string foreignKeyName, bool colExists)
        {
            bool status = true;
            string errorMsg, exception = null, innerException = null;
            var param = new object();

            try
            {
                if (cmdTgt.Parameters.Count > 0)
                    cmdTgt.Parameters.Clear();

                for (int index = 0; index < fields_array.Length; index++)
                {
                    if (fields_array[index].Contains(OLD_CODE_COL) && !colExists)
                        continue;
                    // params array of foreign key and special fields checkup block: /////////////
                    if (!string.IsNullOrEmpty(foreignKeyName) && fields_array[index] == foreignKeyName)
                    {
                        cmdTgt.Parameters.AddWithValue(values_array[index], cust_num as object);
                    } // end of params array of foreign key and special fields checkup block /////
                    else if (fields_array[index] == OLD_CODE_COL)
                    {
                        if (colExists && old_code > 0)
                            cmdTgt.Parameters.AddWithValue(values_array[index], old_code as object);
                    }
                    else
                    {
                        switch (fields_array[index])
                        {
                            case "active":
                                param = 'y';
                                break;
                            case "empl_code":
                                param = (DataLayer.EmployeeCodes == null ||
                                    DataLayer.EmployeeCodes.Values.Count == 0) ?
                                    1 :
                                    DataLayer.EmployeeCodes.Values.FirstOrDefault();
                                break;
                            case "starttime":
                            case "stoptime":
                                param = DateTime.Now;
                                break;
                            case "text_sheet":
                                param = full_text;
                                break;
                        }
                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                    }
                } // end for

                if (cmdTgt.ExecuteNonQuery() > 0)
                {
                    status = true;
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException);
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }
        // end function added on 14/06/2021 ///////////////////////////////////////////////////////
        #region _BLOCK_OF_CUSROMERS_TABLES_COPYING
        private bool CopyInsurersTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "Tinsur";
            string targetTableName  = "Insurers";
            string primaryKeyName   = "insur_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, "default_district_code");
        }

        private bool CopyDistrictsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "tdistrict";
            string targetTableName  = "InsurerDistricts";
            string primaryKeyName   = "district_code";
            string foreignKeyName   = "insur_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }

        private bool CopyBranchesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "tbranch";
            string targetTableName  = "InsurerBranches";
            string primaryKeyName   = "branch_code";
            string foreignKeyName1  = "district_code";
            string foreignKeyname2  = "city_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName1, foreignKeyname2);
        }

        private bool CopyStatusesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "t_status";
            string targetTableName  = "Statuses";
            string primaryKeyName   = "status_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyEmployeesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "demographic";
            string targetTableName  = "Employees";
            string primaryKeyName   = "code";
            string foreignKeyName   = "city_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }

        // added on 16/12/2019 :
        private bool CopyEmployeesOccupationTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "functions_of_employees";
            string targetTableName = "Occupation_of_employees";
            string primaryKeyName = "";
            string foreignKeyName = "demographic_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }
        // end added on 16/12/2019

        private bool CopyCustomersTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "cust";
            string targetTableName = "Customers";
            string primaryKeyName = "cust_num";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);      // COMMENTED TEMPORARY FOR TEST
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_CHECKUP_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);   // ADDED FOR TEST PURPOSES ONLY!!!
            List<string> foreignKeys = new List<string>() {
                "branch_code",
                "insur_code",
                "district_code",
                "status_code",
                "adviser_code",
                "city_code" // added on 09/06/2021
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }

        private bool CheckCustomersDataRowDuplication(/*SqlConnection connection, SqlTransaction transaction,*/ string tgtIniCatalog, params string[] values)
        {
            bool ret = true;
            int cust_code = -1;
            string exception = null, innerException = null, errorMsg;
            SqlConnection connection = GetOpenedSqlConnection(TgtConnectionString);

            try
            {
                if (connection.State == ConnectionState.Open)
                {
                    using (SqlCommand cmdAux = new SqlCommand())
                    {
                        if (cmdAux.Parameters.Count > 0)
                            cmdAux.Parameters.Clear();

                        cmdAux.CommandType = CommandType.Text;
                        cmdAux.Connection = connection;
                        //cmdAux.Transaction = transaction;
                        cmdAux.CommandText = string.Format(DataLayer.SELECT_AUXILIARY_CUSTOM_QRY_FORMAT, tgtIniCatalog);
                        cmdAux.Parameters.AddWithValue("@first_name", values[0] ?? string.Empty);
                        cmdAux.Parameters.AddWithValue("@last_name", values[1] ?? string.Empty);
                        cmdAux.Parameters.AddWithValue("@id_num", values[2] ?? string.Empty);
                        cmdAux.Parameters.AddWithValue("@pasport", values[3] ?? string.Empty);

                        var column = cmdAux.ExecuteScalar();
                        if (column != null)
                        {
                            if (int.TryParse(column.ToString(), out cust_code) && cust_code > 0)
                            {
                                DataLayer.Update_Error_File(string.Format("Record with first_name = {0} and last_name = {1} and id_num = {2} and passport = {3} already exists in the table {4}.dbo.Customers",
                                    values[0], values[1], values[2], values[3], tgtIniCatalog));
                                ret = false;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(tgtIniCatalog, "Customers", exception, innerException);
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                }
                CloseConnection(connection);
            }

            return ret;
        }

        // added on 14/06/2021 : ////////////////
        private bool CopyMedicalSheetsTable()
        {
            string sourceTableName  = "cust_sheet";
            string targetTableName  = "MedicalSheets";
            string primaryKeyName   = "";
            string foreignKeyName   = "cust_num";

            return CopyMedicalSheetsTable(sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }
        // end added on 14/06/2021 //////////////

        // added on 26/05/2021 : ////////////////
        private bool CopySecurityQuestionsTable()
        {
            string sourceTableName  = "t_security_questions";
            string targetTableName  = "SecurityQuestions";
            string primaryKeyName   = "";
            //string foreignKeyName   = "";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyCustSecurityAnswersTable()
        {
            string sourceTableName  = "cust_security_answers";
            string targetTableName  = "CustSecurityAnswers";
            string primaryKeyName   = "";
            string foreignKeyName   = "cust_num";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }
        // end added on 26/01/2021 //////////////
        #endregion _BLOCK_OF_CUSROMERS_TABLES_COPYING

        #region _BLOCK_OF_DIARYS_TABLES_COPYING
        private bool CopyFormTypesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "Forms";
            string targetTableName = "FormTypes";
            string primaryKeyName = ""; // "form_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyDepartmentsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "departments";
            string targetTableName = "Departments";
            string primaryKeyName = "dep_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopySpecializationsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "specialization";
            string targetTableName = "Specializations";
            string primaryKeyName = "speccode";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyRoomsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "rooms";
            string targetTableName = "Rooms";
            string primaryKeyName = "roomcode";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyDiarysTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "diarys";
            string targetTableName = "Diarys";
            string primaryKeyName = "diarynum";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            List<string> foreignKeys = new List<string>() {
                "dep_code",
                "roomcode",
                "speccode",
                "surg_code",
                "insur_code_add"
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }

        #endregion _BLOCK_OF_DIARYS_TABLES_COPYING

        #region _BLOCK_OF_VISITS_AUXILIARY_TABLES_COPYING
        private bool CopyClinicsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "t_clinic";
            string targetTableName = "Clinics";
            string primaryKeyName = ""; //"clinic_code"; - corrected on 03/11/2019 
            string foreignKeyName = "insur_code";

            DataLayer.MinClinicCode = GetPrimaryKeyMinValue(/*sourceConnection,*/ sourceTableName, "clinic_code");

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }

        private bool CopyTurnSurgsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "turn_surg";
            string targetTableName  = "TurnSurgs";
            string primaryKeyName   = ""; //"licence";
            string foreignKeyName   = "agent_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }

        private bool CopyReasonVisitsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "t_ReasonVisit";
            string targetTableName  = "ReasonVisits";
            string primaryKeyName   = "reason_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyArriveSourcesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "t_arrsource";
            string targetTableName  = "ArriveSources";
            string primaryKeyName   = "source_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyTargetsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "target";
            string targetTableName  = "Targets";
            string primaryKeyName   = "targetcode";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyCustVerificationsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "t_cust_verification";
            string targetTableName  = "CustVerifications";
            string primaryKeyName   = "verification_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool IsPrimaryKeyDuplication(/*SqlConnection connection, SqlTransaction transaction,*/ string tgtIniCatalog, string targetTableName, string pk_field_name, int primary_key_code)
        {
            bool ret = false;
            int key_code = -1;
            string exception = null, innerException = null, errorMsg,
                paramName = "@" + pk_field_name;

            SqlConnection connection = GetOpenedSqlConnection(TgtConnectionString);

            try
            {
                if (connection.State == ConnectionState.Open)
                {
                    using (SqlCommand cmdAux = new SqlCommand())
                    {
                        if (cmdAux.Parameters.Count > 0)
                            cmdAux.Parameters.Clear();

                        cmdAux.CommandType = CommandType.Text;
                        cmdAux.Connection = connection;
                        //cmdAux.Transaction = transaction;
                        cmdAux.CommandText = string.Format(DataLayer.SELECT_AUXILIARY_KEYDUP_QRY_FORMAT, pk_field_name, tgtIniCatalog, targetTableName, pk_field_name, pk_field_name);
                        cmdAux.Parameters.AddWithValue(paramName, primary_key_code);

                        var column = cmdAux.ExecuteScalar();
                        if (column != null && int.TryParse(column.ToString(), out key_code) && key_code > 0)
                        {
                            ret = true;
                        }
                    }
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(tgtIniCatalog, targetTableName, exception, innerException);
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                }
                CloseConnection(connection);
            }

            return ret;
        }

        private bool IsPrimaryKeyDuplication(/*SqlConnection connection, SqlTransaction transaction, */string tgtIniCatalog, string targetTableName, string pk_field_name, string primary_key_code)
        {
            bool ret = false;
            string exception = null, innerException = null, paramName = "@" + pk_field_name, errorMsg;
            SqlConnection connection = GetOpenedSqlConnection(TgtConnectionString);

            try
            {
                if (connection.State == ConnectionState.Open)
                {
                    using (SqlCommand cmdAux = new SqlCommand())
                    {
                        if (cmdAux.Parameters.Count > 0)
                            cmdAux.Parameters.Clear();

                        cmdAux.CommandType = CommandType.Text;
                        cmdAux.Connection = connection;
                        //cmdAux.Transaction = transaction;
                        cmdAux.CommandText = string.Format(DataLayer.SELECT_AUXILIARY_KEYDUP_QRY_FORMAT, pk_field_name, tgtIniCatalog, targetTableName, pk_field_name, pk_field_name);
                        cmdAux.Parameters.AddWithValue(paramName, primary_key_code);

                        var column = cmdAux.ExecuteScalar();
                        if (column != null && !string.IsNullOrEmpty(column.ToString()) && column.ToString() == primary_key_code)
                        {
                            ret = true;
                        }
                    }
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(tgtIniCatalog, targetTableName, exception, innerException);
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                }
                CloseConnection(connection);
            }

            return ret;
        }
        #endregion _BLOCK_OF_VISIT_AUXILIARY_TABLES_COPYING

        #region _BLOCK_OF_DEBITS_AUXILIARY_TABLES_COPYING
        private bool CopyCommonSimpleTablesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "t_common_table";
            string targetTableName = "CommonSimpleTables";
            string primaryKeyName = "prime_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyOpersTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "toper";
            string targetTableName = "Opers";
            string primaryKeyName = "oper_code";
            string foreignKeyName = "oper_grouprepnum";   // added on 24/11/2019

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }

        private bool CopyPriceGroupsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "t_price_groups";
            string targetTableName = "PriceGroups";
            string primaryKeyName = "group_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }
        #endregion _BLOCK_OF_DEBITS_AUXILIARY_TABLES_COPYING

        #region _BLOCK_OF_VISITS_AND_DEBITS_TABLES_COPYING
        private bool CopyVisitsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            bool status = false;    // added on 07/10/2020
            string sourceTableName = "visits";
            string targetTableName = "Visits";
            string primaryKeyName = "code";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);      // COMMENTED TEMPORARY FOR TEST 
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_CHECKUP_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);   // ADDED FOR TEST PURPOSES ONLY!!!
            List<string> foreignKeys = new List<string>() {
                "adviser_code",
                "agent_code",
                "clerc2_code",
                "clerk_code",
                //"clinic_code",    - removed on 03/11/2019
                "cust_num",
                "dep_code",
                "fsurg_code",
                "ftech_code",
                //"licence",        - removed on 07/11/2019
                "prime_adviser_code",
                "reasonvisit_code",
                "room_code",
                "source_code",
                "target_code",
                "verification_code"
                //,"firstdebit" // field added on 05/02/2020; removed on 04/03/2020
            };

            if (!CheckIndexExists(targetTableName)) // condition added on 07/10/2020
                status = AddTemporaryIndex(/*targetConnection, transaction,*/ targetTableName, "firstdebit"); // condition added here on 14/06/2020

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }

        private bool CopyDebitsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "debit";
            string targetTableName = "Debits";
            string primaryKeyName = "line_code";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            //string srcCommandText   = string.Format(DataLayer.SELECT_SOURCE_CHECKUP_FORMAT1, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);    // ADDED FOR TEST PURPOSES ONLY!!!

            List<string> foreignKeys = new List<string>()
            {
                "code",
                "branch_code",
                "discount_reason_code",
                "district_code",
                "insur_code",
                "oper_code",
                "price_group_code"
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }

        private bool UpdateVisitsTable(/*SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            bool status = true;
            int rows = 0, records = DataLayer.FirstDebitInfo.Count;  // corrected on 30/08/2022
            int new_visit_code = 0, old_firstdebit = 0, new_firstdebit = 0; // added on 30/08/2022
            if (records == 0)
                return status;

            string exception = null, errorMsg = null;
            DataLayer.SetTime("Visits update according to Debits", 2); // added on 11/06/2020
            SqlConnection targetConnection = GetOpenedSqlConnection();

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                cmdTgt.CommandText = string.Format(DataLayer.UPDATE_VISITS_1DBT_FORMAT, TgtIniCatalog);
                //cmdTgt.Transaction = transaction;  // moved here

                try
                {
                    //records = DataLayer.DebitCodes.Count; // commented on 30/08/2022
                    // condition added on 04/08/2020 : ////
                    if (AddNewUpdateDelete || DataLayer.DebitCodes.Count == 0)
                        UpdateDebitCodesDict();
                    // end condition added on 04/08/2022 //

                    //foreach (KeyValuePair<int, int> items_pair in DataLayer.DebitCodes)   // commented on 30/08/2022
                    foreach (KeyValuePair<int, int> items_pair in DataLayer.FirstDebitInfo)     // inserted on 30/08/2022
                    {
                        // added on 30/08/2022 : //////////
                        new_visit_code = items_pair.Key;
                        old_firstdebit = items_pair.Value;
                        new_firstdebit = DataLayer.GetNewCode(old_firstdebit, "Debits", "line_code");
                        if (new_firstdebit > 0)
                        {
                        // end added on 30 /08/2022 ///////
                            if (cmdTgt.Parameters.Count > 0)
                                cmdTgt.Parameters.Clear();

                            cmdTgt.Parameters.AddWithValue("@new_firstdebit", new_firstdebit as object);    // corrected on 30/08/2022
                            cmdTgt.Parameters.AddWithValue("@old_firstdebit", old_firstdebit as object);    // corrected on 30/08/2022
                            cmdTgt.Parameters.AddWithValue("@code", new_visit_code as object);              // added on 30/08/2022

                            if (cmdTgt.ExecuteNonQuery() > 0)
                            {
                                rows++;
                                if (rows % 100 == 0)
                                {
                                    txtStatus.Text = string.Format(DataLayer.UPDATE_PROCESS_STAGE, "Visits", rows, "records processed", ""); // corrected on 28/08/2022
                                    UpdateStatusMonitor();
                                }
                            }
                        } // added on 30/08/2022 for new if condition
                    } // end foreach by dictionary pairs module

                    // condition added on 30/08/2022 : ////
                    if (!AddNewUpdateDelete)
                    {
                        // added on 14/06/2020 : ////
                        if (CheckIndexExists("Visits")) // condition added on 07/10/2020
                        {
                            cmdTgt.CommandText = string.Format(DataLayer.DELETE_TEMPORARY_INDEX, TgtIniCatalog, "Visits");
                            cmdTgt.ExecuteNonQuery();
                        }
                        // end added on 14/06/2020 //
                    }
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = DataLayer.GetErrorMessage("Update failed", "visits", exception, "");
                        MessageBox.Show(errorMsg, "TRANSFER ERROR");
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(targetConnection);
                }
            }

            DataLayer.SetTime("Visits update according to Debits", 3); // added on 11/06/2020

            return status;
        }

        // added on 30/08/2022 : //////////////////////////
        /// <summary>
        /// convert to NULL in table 'Visits' those valued of firstdebit that have been deleted from table 'Debits'
        /// </summary>
        /// <returns>bool</returns>
        private bool PostUpdateVisitsTable()
        {
            bool status = true;
            int rows = 0, new_firstdebit = 0, records = DataLayer.DeletedDebits.Count;
            if (records == 0)
                return status;

            string exception = null, errorMsg = null;
            DataLayer.SetTime("Visits update according to deleted Debits", 2);
            SqlConnection targetConnection = GetOpenedSqlConnection();

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                cmdTgt.CommandText = string.Format(DataLayer.POST_UPDATE_VISITS_1DBT_FORMAT, TgtIniCatalog);
                //cmdTgt.Transaction = transaction;  // moved here

                try
                {
                    foreach (int old_firstdebit in DataLayer.DeletedDebits)
                    {
                        new_firstdebit = DataLayer.GetNewCode(old_firstdebit, "Debits", "line_code");
                        if (new_firstdebit > 0)
                        {
                            if (cmdTgt.Parameters.Count > 0)
                                cmdTgt.Parameters.Clear();

                            cmdTgt.Parameters.AddWithValue("@new_firstdebit", new_firstdebit as object);

                            if (cmdTgt.ExecuteNonQuery() > 0)
                            {
                                rows++;
                                if (rows % 100 == 0)
                                {
                                    txtStatus.Text = string.Format(DataLayer.UPDATE_PROCESS_STAGE, "Visits", rows, "records processed", "");
                                    UpdateStatusMonitor();
                                }
                            }
                        } // end if condition
                    } // end foreach by dictionary pairs module

                    if (CheckIndexExists("Visits"))
                    {
                        cmdTgt.CommandText = string.Format(DataLayer.DELETE_TEMPORARY_INDEX, TgtIniCatalog, "Visits");
                        cmdTgt.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = DataLayer.GetErrorMessage("Update failed", "visits", exception, "");
                        MessageBox.Show(errorMsg, "TRANSFER ERROR");
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(targetConnection);
                }
            }

            DataLayer.SetTime("Visits update according to deleted Debits", 3);

            return status;
        }
        // end added on 30/08/2022 ////////////////////////
        #endregion _BLOCK_OF_VISITS_AND_DEBITS_TABLES_COPYING

        #region _BLOCK_OF_TIMETABLE_TABLES_COPYING
        private bool CopyTimetableTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "timetable";
            string targetTableName = "TimeTable";
            string primaryKeyName = "dline";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_CHECKUP_FORMAT1, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);  // ADDED FOR TEST PURPOSES ONLY!!!

            List<string> foreignKeys = new List<string>()
            {
                "diarynum", // added on 28/11/2019
                "cust_num",
                "insur_code",
                "surg_code",
                "tech_code",
                "visit_code"//,
                //"Visits_code"
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }

        // added on 17/12/2017 : //
        private bool CopyTimetabRemTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "timetabrem";
            string targetTableName = "TimeTabRems";
            string primaryKeyName = "";
            string foreignKeyName = "dline";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }
        // end added on 17/12/2019 //

        private bool CopyDelReasonsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "delreason";
            string targetTableName = "DelReasons";
            string primaryKeyName = "code";

            //return Copy_Table(sourceConnection, targetConnection, transaction, sourceTableName, targetTableName, primaryKeyName);
            return (NeedUpdateDelReasonsTable && !string.IsNullOrEmpty(DelReasonList)) ?
                (Copy_Table(/*targetConnection, transaction,*/ targetTableName, primaryKeyName)) :
                (Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName));
        }

        private bool CopyDelAppointmentsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "deltimetable";
            string targetTableName = "DelAppointments";
            string primaryKeyName = "newdline";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);

            List<string> foreignKeys = new List<string>()
            {
                "cust_num",
                "diarynum",
                "reason_code",
                "staff_code",
                "visit_code"
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }
        #endregion _BLOCK_OF_TIMETABLE_TABLES_COPYING

        #region _BLOCK_OF_PRICELIST_TABLES_COPYING
        private bool CopyBusinessBranchGroupesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "t_business_branch_groupes";
            string targetTableName = "BusinessBranchGroups";
            string primaryKeyName = "branch_group_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }
        private bool CopyBusinessBranchesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "t_business_branch";
            string targetTableName = "BusinessBranches";
            string primaryKeyName = ""; // "branch_code";
            string foreignKeyName = "branch_group_code";

            DataLayer.MinBusinessBranchCode = GetPrimaryKeyMinValue(/*sourceConnection,*/ sourceTableName, "branch_code");

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }

        private bool CopyMainPriceListsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "price_list";
            string targetTableName = "MainPriceLists";
            string primaryKeyName = "";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, "dateactual");
            List<string> foreignKeys = new List<string>()
            {
                //"business_branch_code",
                "district_code",
                "insur_code",
                "oper_code",
                "price_group_code"//,
                //"surg_code"
            };

            Dictionary<string, string> fieldsMatch = new Dictionary<string, string>()
            {
                { "business_branch_code", "branch_code" },
                { "price", "cost" },
                { "date_actual", "dateactual" },
                { "change_date", "datechange" },
                { "price_group_code", "price_groupe_code"}
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys, fieldsMatch);
        }

        private bool CopyFreeOpersTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "discount_oper_list";
            string targetTableName = "FreeOpers";
            string primaryKeyName = "line_code";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            List<string> foreignKeys = new List<string>()
            {
                //"business_branch_code",
                //"discount_business_branch_code",
                "discount_oper_code",
                "insur_code",
                "oper_code"
            };

            Dictionary<string, string> fieldsMatch = new Dictionary<string, string>()
            {
                { "business_branch_code",  "branch_code" },
                { "discount_business_branch_code", "discount_branch_code" }
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys, fieldsMatch);
        }

        private bool CopyScopesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "t_scope";
            string targetTableName = "Scopes";
            string primaryKeyName = "scope_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyGroupsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "groups";
            string targetTableName = "Groups";
            string primaryKeyName = "groups_num";
            string foreignKeyName = "scope_code";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }
        private bool CopySelfPaymentForDebitTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "self_pay_for_debit";
            string targetTableName = "SelfPaymentsForDebit";
            string primaryKeyName = "line_code";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            List<string> foreignKeys = new List<string>()
            {
                "district_code",
                "group_code",
                "insur_code",
                "new_district_code",
                "new_insur_code",
                "new_oper_code",
                "oper_code",
                "price_group_code",
                "surg_code"
            };

            Dictionary<string, string> fieldsMatch = new Dictionary<string, string>()
            {
                { "price", "cost" },
                { "date_actual", "price_date" }
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys, fieldsMatch);
        }

        private bool CopyConvCodesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "conv_codes";
            string targetTableName = "ConvCodes";
            string primaryKeyName = "";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, "insur_code, oper_code");
            List<string> foreignKeys = new List<string>()
            {
                "insur_code",
                "oper_code"
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }
        #endregion _BLOCK_OF_PRICELIST_TABLES_COPYING

        #region _BLOCK_OF_ADDITIONAL_TABLES_COPYING
        // added on 21/01/2021 : ////////////////
        private bool CopySurgPayTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "t_surgpay";
            string targetTableName = "SurgPay";
            string primaryKeyName = "keycode";
            string foreignKeyName = "surg_code";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            List<string> auxiliarKeys = new List<string>()
            {
                "district_code",
                "groups_num",
                "insur_code",
                "oper_user_code1",
                "oper_user_code2"
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, auxiliarKeys, foreignKeyName);
        }

        private bool CopyQuantitiesPriceListTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName = "t_quan_pricelist";
            string targetTableName = "QuantitiesPriceList";
            string primaryKeyName = "line_code";
            string foreignKeyName = "keycode";
            //string srcCommandText   = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }
        // end added on 21/01/2021 //////////////

        // added on 28/01/2021 : ////////////////
        private bool CopyDefaultDistrictForBusinessBranches(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "default_district_of_branch";
            string targetTableName  = "DefaultDistrictForBusinessBranches";
            string primaryKeyName   = "";
            string selectedFieldSet = "business_branch_code, district_code";
            string srcCommandText   = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, selectedFieldSet, sourceTableName, DataLayer.ORDER_BY, selectedFieldSet);

            List<string> foreignKeys = new List<string>()
            {
                //"business_branch_code",
                "district_code"
            };

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }
        // end added on 28/01/2021 //////////////

        // added on 17/06/2021 : ////////////////
        private bool CopyCpt4CodesTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "t_cpt4";
            string targetTableName  = "Cpt4Codes";
            string primaryKeyName   = "";
            //string foreignKeyName   = "";
            CheckCpt4CodesTable();

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
        }

        private bool CopyTableItemsTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "t_completion_types";
            string targetTableName  = "TableItems";
            string primaryKeyName   = "formItemCode";

            return OnCopyTableItemsTable(sourceTableName, targetTableName, primaryKeyName);
        }
        // end added on 17/06/2021 //////////////
        // added on 20/09/2021 : ////////////////
        private bool CopyEmployeeOpersTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "t_worker_oper";
            string targetTableName  = "EmployeeOpers";
            string primaryKeyName   = "";

            List<string> foreignKeys = new List<string>()
            {
                "worker_code",
                "oper_code"
            };

            string selectedFieldSet = "worker_code, oper_code";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, selectedFieldSet);

            return Copy_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }
        // end added on 20/09/2021 //////////////
        // added on 19/10/2021 : ////////////////
        private bool CopySimpleTableListMammography()
        {
            bool status = true;
            int size = DataLayer.MAMMOGRAPHY_SIMPLE_TABLE_SET.Length - 1;
            if (size > 0)
            {
                for (int index = 0; index < size; index++)
                {
                    string tableName    = DataLayer.MAMMOGRAPHY_SIMPLE_TABLE_SET[index];
                    string tableNameAdd = (index == size - 1) ? DataLayer.MAMMOGRAPHY_SIMPLE_TABLE_SET[size] : string.Empty;
                    string commandText  = DataLayer.GetMammographySqlQuery(tableName, DataLayer.MAMMOGRAPHY_TABLES_LIST_SET[index], tableNameAdd); 
                    status &= OnCopySimpleTableListMammography(tableName, commandText);
                }                
            }

            return status;
        }

        private bool OnCopySimpleTableListMammography(string sourceTableName, string sourceCommandText, string targetTableName = "SimpleTableListMammography")
        {
            bool status = true, skip = false;
            string errorMsg, exception = null, innerException = null,
                values = DataLayer.GetParametersSet(targetTableName);
            string fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');

            int rows = 0, records = 0;
            uint Qty = 0;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType  = CommandType.Text;
                cmdSrc.Connection   = sourceConnection;
                cmdSrc.CommandText  = sourceCommandText;

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType  = CommandType.Text;
                                cmdTgt.Connection   = targetConnection;
                                cmdTgt.CommandText  = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        switch (fields_array[index])
                                        {
                                            case "active":
                                                cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]].ToString() as object);
                                                break;
                                            case "table_code":
                                                cmdTgt.Parameters.AddWithValue(values_array[index], 
                                                    GetTableCodeForMammography(reader["table_name"].ToString(), reader["tab_text"].ToString()) as object);
                                                break;
                                            case "table_value":
                                                cmdTgt.Parameters.AddWithValue(values_array[index],
                                                    GetTableValueForMammography(reader["table_name"].ToString(), reader["tab_text"].ToString()) as object);
                                                break;
                                        }
                                    } // end for

                                    if (skip)
                                        continue;

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        Qty++;
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, targetTableName, rows, 
                                                (records <= 0) ? "" : "rows from", (records <= 0) ? "" : records.ToString()).TrimEnd();
                                            UpdateStatusMonitor();
                                        }

                                    }
                                }   // end loop by reader.Read()
                            }
                            CloseConnection(targetConnection);
                        } // end condition block if reader.HasRows()
                        reader.Close();
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);

            return status;
        }

        private int GetTableCodeForMammography(string srcTableName, string srcTableText)
        {
            int tableCode = 0;
            // DEFINITIOINS TO BE ADDED HERE
            tableCode = 1;  // ADDED FOR TEST ONLY!!!

            return tableCode;
        }

        private string GetTableValueForMammography(string srcTableName, string srcTableText)
        {
            string tableValue = "";
            // DEFINITIONS TO BE ADDED HERE

            return tableValue;
        }
        // end added on 19/10/2021 //////////////

        // added on 10/04/2022 : ////////////////
        private bool CopyDiaryRemarks(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "diaryremark";
            string targetTableName  = "DiaryRemarks";
            string primaryKeyName   = "";
            string foreignKeyName   = "diaryremark_diarynum";

            return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
        }

        private bool CopyManageLineRems(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            string sourceTableName  = "managelinerem";
            string targetTableName  = "ManageLineRems";
            string primaryKeyName   = "";
            string srcCommandText   = "";

            List<string> foreignKeys = new List<string>()
            {
                "dline",
                "diary_num"
            };

            srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, foreignKeys[0]);

            return Copy_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }
        // end added on 10/04/2022 //////////////
        #endregion _BLOCK_OF_ADDITIONAL_TABLES_COPYING

        #region _DOCUMENT_FILES_TRANSITION
        private bool CopyDocumentsStoresTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            // condition moved here on 04/11/2020 : //
            ExternalsDirectory = string.IsNullOrEmpty(DocExtSourceDirectory) ? GetExternalDocumentsDirectory() : DocExtSourceDirectory; // added on 11/07/2021; corrected on 24/01/2022
            if (!DocFileTransfer.CreateDirectory(/*DocSourceDirectory*/ExternalsDirectory, DocTargetDirectory, DataLayer.GENERAL_DOC_DIR))  // corrected on 11/07/2021
                return false;
            // end condition moved here on 04/11/2020

            string[] sourceTableName = { "answer", "form_outer_doc" };
            string[] sourcePrimaryKey = { "answer_code", "form_num" };

            string targetTableName = "DocumentsStores";
            string primaryKeyName = "document_code";
            string outer_answer = null;    // added on 20/04/2021
            DateTime from_date = new DateTime();     // added on 20/04/2021
            List<string> foreignKeys = new List<string>()
            {
                "visit_code",
                "cust_num"
            };

            if (TransferAnswers)
            {
                // code with condition added on 20/04/2021 : //////////////////////////////////////
                GetAnswerFlagAndDateParameters(ref outer_answer, ref from_date);
                if (outer_answer == "y")
                    CopyTo_DocumentsStoresTableByDate(sourceTableName[(int)DocSrcTables.answer], targetTableName, sourcePrimaryKey[(int)DocSrcTables.answer], primaryKeyName, foreignKeys, from_date);
                else
                    // end code with condition added on 20/04/2021 ////////////////////////////////
                    CopyTo_DocumentsStoresTable(/*sourceConnection, targetConnection, transaction,*/ sourceTableName[(int)DocSrcTables.answer], targetTableName, sourcePrimaryKey[(int)DocSrcTables.answer], primaryKeyName, foreignKeys);
            }

            return CopyTo_DocumentsStoresTable(/*sourceConnection, targetConnection, transaction,*/ sourceTableName[(int)DocSrcTables.form_outer_doc], targetTableName, sourcePrimaryKey[(int)DocSrcTables.form_outer_doc], primaryKeyName, foreignKeys);
        }

        // added on 05/08/2020 : //////////////////////////////////////////////////////////////////
        private bool CopyReferenceOrObligation(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction,*/ string sourceTableName = "visits", string targetTableName = "VisitsImages")
        {
            //if (!Directory.Exists(DocSourceDirectory) || !Directory.Exists(DocTargetDirectory))
            //    return false;
            //// condition added here on 04/11/2020 : //
            //if (!DocFileTransfer.CreateDirectory(DocSourceDirectory, DocTargetDirectory/*, DataLayer.GENERAL_DOC_DIR*/))    // corrected on 11/07/2021
            //    return false;
            // end condition added here on 04/11/2020

            bool status = true, skip = false, // added on 20/10/2020
                 colExists = CheckColumnExsistance(/*targetConnection, transaction,*/ sourceTableName, OLD_CODE_COL);
            string values = DataLayer.GetParametersSet(targetTableName),
                   fields = values.Replace("@", ""), errorMsg, exception = null, innerException = null,
                   target_exception = null, target_innerException = null, docErrorMessage;  // added on 20/10/2020
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            const string TIF = "tif";
            int rows = 0, records = 0, old_code = 0, new_code = 0,
                counter = 0;    // corrected on 19/10/2020
            uint Qty = 0;   // added on 26/01/2021 
            // GetInitialCounter(/*targetConnection, transaction,*/ targetTableName, fields_array[1]);  // commented on 19/10/2020
            object value = null;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            //using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, "code, oblignum", sourceTableName, "", "");

                //cmdTgt.CommandType = CommandType.Text;
                //cmdTgt.Connection = targetConnection;
                //cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                //cmdTgt.Transaction = transaction;

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    old_code = Convert.ToInt32(reader["code"]);
                                    string oblignum = (reader["oblignum"] == DBNull.Value || reader["oblignum"] == null) ?
                                        null : reader["oblignum"].ToString().Trim();

                                    string fileTemplate = (old_code.ToString().Length <= 7) ?
                                        string.Format("*{0:0000000}.tif", old_code) :
                                        string.Format("*{0:000000000}.tif", old_code);

                                    List<string> filesList = DocFileTransfer.GetReferenceObligationFileList(old_code, fileTemplate, DocSourceDirectory);
                                    if (filesList == null || filesList.Count == 0)  // skip condition
                                        continue;

                                    if (DataLayer.VisitCodes == null || DataLayer.VisitCodes.Count == 0 ||
                                        !DataLayer.VisitCodes.ContainsKey(old_code) ||
                                        !DataLayer.VisitCodes.TryGetValue(old_code, out new_code))
                                        new_code = (!colExists) ? 0 : GetNewCodeFromTable(/*targetConnection, transaction,*/ sourceTableName, old_code, GEN_CODE_COL);
                                    if (new_code <= 0)
                                        continue;
                                    skip = false;   // added on 20/10/2020
                                    counter = 0;    // zeroing of unique_code per each new visit_code

                                    foreach (string file in filesList)
                                    {
                                        if (skip) break;    // added on 20/10/2020
                                        FileInfo finfo = new FileInfo(file);
                                        string srcFileName = finfo.Name;
                                        char mark = srcFileName[0];
                                        string imageType = (mark == 'V') ? DataLayer.REFER_DOC : DataLayer.OBLIG_DOC;

                                        if (cmdTgt.Parameters.Count > 0)
                                            cmdTgt.Parameters.Clear();

                                        for (int index = 0; index < fields_array.Length; index++)
                                        {
                                            switch (fields_array[index])
                                            {
                                                case "visit_code":
                                                    // get new_code from old_code
                                                    value = new_code as object;
                                                    break;
                                                case "unique_code":
                                                    counter++;
                                                    value = counter as object;
                                                    break;
                                                case "image_type":
                                                    value = imageType as object;
                                                    break;
                                                case "file_extension":
                                                    value = TIF as object;
                                                    break;
                                                case "addate":
                                                    value = DateTime.Now.Date as object;
                                                    break;
                                                case "oblignum":
                                                    value = (string.IsNullOrEmpty(oblignum) || mark == 'V') ?
                                                        DBNull.Value as object : oblignum as object;
                                                    break;
                                            }

                                            cmdTgt.Parameters.AddWithValue(fields_array[index], value);
                                        } // end for block

                                        // command "cmdTgt.ExecuteNonQuery()" inserted into try-catch block added on 20/10/2020
                                        try
                                        {
                                            if (cmdTgt.ExecuteNonQuery() > 0)
                                            {
                                                Qty++;  // added on 26/01/2021
                                                string tgtFileName = string.Format("{0}{1:D10}_{2}.tif", mark, new_code, counter);
                                                if (DocFileTransfer.CopyDocumentFile(SrcConnectionString, file, tgtFileName, imageType, new_code))
                                                    rows++;
                                                if (rows % 100 == 0)
                                                {
                                                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "Reference and Obligation", rows, "files from", records);
                                                    UpdateStatusMonitor();
                                                }
                                            }
                                        }
                                        catch (SqlException ex)
                                        {
                                            target_exception = string.Format(DataLayer.COPY_REF_OBLIG_FILES_ERROR,
                                                old_code, new_code, ex.Message);
                                            target_innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                                        }
                                        catch (Exception ex)
                                        {
                                            target_exception = string.Format(DataLayer.COPY_REF_OBLIG_FILES_ERROR,
                                                old_code, new_code, ex.Message);
                                            target_innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                                        }
                                        finally
                                        {
                                            if (!string.IsNullOrEmpty(target_exception))
                                            {
                                                docErrorMessage = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, target_exception, target_innerException, rows + 1);
                                                DataLayer.Update_Error_File(docErrorMessage);
                                                target_innerException = null;
                                                target_innerException = null;
                                                skip = true;
                                            }
                                        }
                                        // end try-catch block added on 20/10/2020

                                    } // end foreach block

                                    filesList.Clear();
                                    filesList = null;

                                    // definition of target file
                                } // end while block
                                CloseConnection(targetConnection);
                            }
                        } // end if block
                    } // end using block
                } // end try block
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //if (transaction != null)
                        //{
                        //    if (transaction.Connection != null && transaction.Connection.State == ConnectionState.Open)
                        //        transaction.Rollback();
                        //    transaction.Dispose();
                        //}
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            } // end using block
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }

        private bool CopyScannedDocOrPicture(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction,*/ string sourceTableName, string mark = "", string targetTableName = "DocumentsStores", string sourcePrimaryKey = "scan_code")  // corrected (parameter added) on 04/11/2020
        {
            //if (!Directory.Exists(DocSourceDirectory) || !Directory.Exists(DocTargetDirectory))
            //    return false;
            //// condition added here on 04/11/2020 : //
            //if (!DocFileTransfer.CreateDirectory(DocSourceDirectory, DocTargetDirectory/*, DataLayer.GENERAL_DOC_DIR*/))    // corrected on 11/07/2021 
            //    return false;
            // end condition added here on 04/11/2020

            bool status = true, skip = false;   // added on 20/20/2020
            string values = DataLayer.GetParametersSet(targetTableName) + ",@debit_line,@display_to_cust",
                    fields = values.Replace("@", ""),
                    source_fields = (string.IsNullOrEmpty(mark)) ?
                        DataLayer.TAB_SCAN_FORM_FIELDS : DataLayer.TAB_PICT_FORM_FIELDS,
                    subFolder = (string.IsNullOrEmpty(mark)) ? DataLayer.SCANFORM : DataLayer.PICFORM,
                    docType = (string.IsNullOrEmpty(mark)) ? DataLayer.DOCUMENT_TYPES[(int)DocDescrCode.SCANNED] :
                                                             DataLayer.DOCUMENT_TYPES[(int)DocDescrCode.PICTURE],
                    errorMsg, exception = null, innerException = null,
                    docName = (sourceTableName == "scan_form") ? "Scanned Document" : "Picture Form",   // added on 20/10/2020; corrected on 04/11/2020
                    target_exception = null, target_innerException = null, docErrorMessage;  // added on 20/10/2020
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            const string TIF = "tif";
            int rows = 0, records = 0, scan_code = 0, visit_code = 0, cust_num = 0, debit_line_code = 0,
                new_visit_code = 0, new_cust_num = 0, new_debit_line_code = 0, document_code = 0, doc_desc = 0;
            uint Qty = 0;   // added on 26/01/2021
            object value = null;
            DateTime addDate;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            //using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, source_fields, sourceTableName, DataLayer.ORDER_BY, sourcePrimaryKey);    // corrected on 04/11/2020

                //cmdTgt.CommandType = CommandType.Text;
                //cmdTgt.Connection = targetConnection;
                //cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                //cmdTgt.Transaction = transaction;

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    scan_code = Convert.ToInt32(reader["scan_code"]);
                                    string fileExtension = (string.IsNullOrEmpty(mark)) ? TIF :
                                        ((reader["file_finish"] == DBNull.Value || string.IsNullOrEmpty(reader["file_finish"].ToString()) ?
                                        TIF : reader["file_finish"].ToString()));
                                    string fileTemplate = string.Format("{0}{1}.{2}", mark, scan_code, fileExtension);

                                    List<string> filesList = DocFileTransfer.GetScannedDocsAndPicturesFileList(scan_code, fileTemplate, DocSourceDirectory, mark);
                                    if (filesList == null || filesList.Count == 0)  // skip condition
                                        continue;

                                    visit_code = int.Parse(reader["visit_code"].ToString());
                                    cust_num = int.Parse(reader["cust_num"].ToString());
                                    debit_line_code = int.Parse(reader["debit_line_code"].ToString());

                                    string agree_email = (!string.IsNullOrEmpty(mark)) ? "n" :
                                        ((reader["agree_email"] == DBNull.Value || string.IsNullOrEmpty(reader["agree_email"].ToString()) ?
                                        "n" : reader["agree_email"].ToString()));
                                    string remark = (!string.IsNullOrEmpty(mark)) ?
                                        reader["rem"].ToString().Trim() :
                                        reader["description"].ToString().Trim();
                                    addDate = (reader["createdate"] == DBNull.Value || reader["createdate"] == null) ?
                                        DateTime.Now : DateTime.Parse(reader["createdate"].ToString());

                                    new_visit_code = GetAltNewCode(/*targetConnection, transaction,*/ visit_code, "visit");
                                    new_cust_num = GetAltNewCode(/*targetConnection, transaction,*/ cust_num, "cust");
                                    // corrected on 04/11/2020 : ////
                                    new_debit_line_code = (debit_line_code > 0) ?
                                        GetAltNewCode(/*targetConnection, transaction,*/ debit_line_code, "debit") :
                                        0;
                                    // end corrected on 04/11/2020 //
                                    if (new_cust_num <= 0)
                                        continue;
                                    skip = false;   // added on 20/10/2020

                                    foreach (string file in filesList)
                                    {
                                        if (skip) break;    // added on 20/10/2020
                                        FileInfo finfo = new FileInfo(file);
                                        string srcFileName = finfo.Name;
                                        if (fileExtension != finfo.Extension.TrimStart(DOT))
                                            continue;

                                        if (cmdTgt.Parameters.Count > 0)
                                            cmdTgt.Parameters.Clear();

                                        for (int index = 0; index < fields_array.Length; index++)
                                        {
                                            switch (fields_array[index])
                                            {
                                                case "visit_code":
                                                    // get new_code from old_code
                                                    value = (new_visit_code == 0) ? DBNull.Value : new_visit_code as object;
                                                    break;
                                                case "cust_num":
                                                    // get new_code from old_code
                                                    value = new_cust_num as object;
                                                    break;
                                                case "debit_line":
                                                    // get new_code from old_code
                                                    value = (new_debit_line_code == 0) ? DBNull.Value : new_debit_line_code as object;
                                                    break;
                                                case "remark":
                                                    value = string.IsNullOrEmpty(remark) ? DBNull.Value : remark as object;
                                                    break;
                                                case "file_extension":
                                                    value = fileExtension as object;
                                                    break;
                                                case "addate":
                                                    value = addDate as object;
                                                    break;
                                                case "agree_email":
                                                    value = agree_email as object;
                                                    break;
                                                case "active":
                                                    value = "y" as object;
                                                    break;
                                                case "display_to_cust":
                                                    value = "n" as object;
                                                    break;
                                                case "doc_desc":
                                                    if (DocumentReversalCodesList != null &&
                                                        DocumentReversalCodesList.Count > 0 &&
                                                        DocumentReversalCodesList.ContainsKey(docType) &&
                                                        DocumentReversalCodesList.TryGetValue(docType, out doc_desc))
                                                        value = doc_desc as object;
                                                    else
                                                        value = (((string.IsNullOrEmpty(mark)) ? (int)DocDescrCode.SCANNED : (int)DocDescrCode.PICTURE) + 1) as object;
                                                    break;
                                            }

                                            cmdTgt.Parameters.AddWithValue(fields_array[index], value);
                                        } // end for block

                                        // 
                                        try
                                        {
                                            if (cmdTgt.ExecuteNonQuery() > 0)
                                            {
                                                Qty++;  // added on 26/01/2021
                                                using (SqlCommand cmdAux = new SqlCommand())
                                                {
                                                    //SqlConnection auxTargetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                                    cmdAux.CommandType = CommandType.Text;
                                                    cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                    cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                    //cmdAux.Transaction = transaction;
                                                    document_code = 0;
                                                    if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out document_code))
                                                    {
                                                        string tgtFileName = string.Format("{0}{1}.{2}", mark, document_code, fileExtension);
                                                        if (DocFileTransfer.CopyDocumentFile(SrcConnectionString, file, tgtFileName, subFolder, document_code))
                                                            rows++;
                                                        if (rows % 100 == 0)
                                                        {
                                                            txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "Scanned and Picture", rows, "files from", records);
                                                            UpdateStatusMonitor();
                                                        }
                                                    }
                                                    //CloseConnection(auxTargetConnection);
                                                }
                                            }
                                        }
                                        catch (SqlException ex)
                                        {
                                            target_exception = string.Format(DataLayer.COPY_SCAN_PICT_FILES_ERROR,
                                                docName, visit_code, cust_num, new_visit_code, new_cust_num, ex.Message);
                                            target_innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                                        }
                                        catch (Exception ex)
                                        {
                                            target_exception = string.Format(DataLayer.COPY_SCAN_PICT_FILES_ERROR,
                                                docName, visit_code, cust_num, new_visit_code, new_cust_num, ex.Message);
                                            target_innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                                        }
                                        finally
                                        {
                                            if (!string.IsNullOrEmpty(target_exception))
                                            {
                                                docErrorMessage = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, target_exception, target_innerException, rows + 1);
                                                DataLayer.Update_Error_File(docErrorMessage);
                                                target_innerException = null;
                                                target_innerException = null;
                                                skip = true;
                                            }
                                        }
                                        // end try-catch block added on 20/10/2020

                                    } // end foreach block

                                    filesList.Clear();
                                    filesList = null;

                                    // definition of target file
                                } // end while block
                            }
                            CloseConnection(targetConnection);
                        } // end if block
                    } // end using block
                } // end try block
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //if (transaction != null)
                        //{
                        //    if (transaction.Connection != null && transaction.Connection.State == ConnectionState.Open)
                        //        transaction.Rollback();
                        //    transaction.Dispose();
                        //}
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            } // end using block
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }
        #endregion _DOCUMENT_FILES_TRANSITION

        private int GetInitialCounter(/*SqlConnection targetConnection, SqlTransaction transaction,*/ string targetTableName, string fieldName)
        {
            int max = 0;
            string errorMsg, exception = null, innerException = null;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                try
                {
                    cmdTgt.CommandType = CommandType.Text;
                    cmdTgt.Connection = targetConnection;
                    cmdTgt.CommandText = string.Format(DataLayer.PKEY_MAXIMUM_SELECTION_QUERY,
                        fieldName, TgtIniCatalog, targetTableName);
                    //cmdTgt.Transaction = transaction;

                    var MaxVal = cmdTgt.ExecuteScalar();
                    if (MaxVal == DBNull.Value || MaxVal == null)
                        max = 0;
                    else
                    {
                        if (!int.TryParse(MaxVal.ToString(), out max))
                            max = 0;
                    }
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = string.Format("Failed to get maximal value of field {0} in table {1}: {2};{3}",
                            fieldName, targetTableName, exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        max = 0;
                    }
                    CloseConnection(targetConnection);
                }
            }

            return max;
        }

        private int GetNewCodeFromTable(/*SqlConnection targetConnection, SqlTransaction transaction,*/ string targetTableName, int old_code, string fieldName, string aux_fieldName = OLD_CODE_COL)
        {
            // condition added on 03/01/2022 : ///////////////////////////
            if (!CheckColumnExsistance(targetTableName, OLD_CODE_COL))
                return old_code;
            // end condition added on 03/01/2022 /////////////////////////

            int new_code = 0;
            string errorMsg, exception = null, innerException = null;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                try
                {
                    cmdTgt.CommandType = CommandType.Text;
                    cmdTgt.Connection = targetConnection;
                    cmdTgt.CommandText = string.Format(DataLayer.SELECT_AUXILIARY_KEYDUP_QRY_FORMAT,
                        fieldName, TgtIniCatalog, targetTableName, aux_fieldName, aux_fieldName);
                    // cmdTgt.Transaction = transaction;

                    cmdTgt.Parameters.AddWithValue(aux_fieldName, old_code as object);

                    var Code = cmdTgt.ExecuteScalar();
                    if (Code == DBNull.Value || Code == null)
                        new_code = 0;
                    else
                    {
                        if (!int.TryParse(Code.ToString(), out new_code))
                            new_code = 0;
                    }
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = string.Format("Failed to get value of field {0} in table {1}: {2};{3}",
                            fieldName, targetTableName, exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        new_code = 0;
                    }
                    CloseConnection(targetConnection);
                }
            }

            return new_code;
        }

        private int GetAltNewCode(/*SqlConnection targetConnection, SqlTransaction transaction,*/ int old_code, string parameter)
        {   // function update - field_name added - on 04/11/2020 
            int new_code = 0;
            bool colExists = false;
            Dictionary<int, int> dictionary = new Dictionary<int, int>();
            string targetTableName = null, field_name = null;

            switch (parameter)
            {
                case "visit":
                    dictionary = DataLayer.VisitCodes;
                    targetTableName = "Visits";
                    field_name = "code";
                    break;
                case "cust":
                    dictionary = DataLayer.CustomerCodes;
                    targetTableName = "Customers";
                    field_name = "cust_num";
                    break;
                case "debit":
                    dictionary = DataLayer.DebitCodes;
                    targetTableName = "Debits";
                    field_name = "line_code";
                    break;
            }

            colExists = CheckColumnExsistance(/*targetConnection, transaction,*/ targetTableName, OLD_CODE_COL);
            if (dictionary == null || dictionary.Count == 0 ||
                !dictionary.ContainsKey(old_code) ||
                !dictionary.TryGetValue(old_code, out new_code))
                new_code = (!colExists) ? 0 : GetNewCodeFromTable(/*targetConnection, transaction,*/ targetTableName, old_code, field_name, OLD_CODE_COL);

            return new_code;
        }

        private bool OnInitDocumentReversalCodesList()
        {
            DocumentReversalCodesList = new Dictionary<string, int>();
            //SqlConnection targetConnection = GetOpenedSqlConnection();
            //if (targetConnection == null || targetConnection.State != ConnectionState.Open)
            //{
            //    if (targetConnection != null)
            //        targetConnection.Dispose();

            //    return false;
            //}
            //SqlTransaction transaction = targetConnection.BeginTransaction(IsolationLevel.Serializable);

            return InitDocumentReversalCodesList(/*targetConnection, transaction*/);
        }

        private bool InitDocumentReversalCodesList(/*SqlConnection targetConnection, SqlTransaction transaction,*/ string targetTableName = "DocumentDescriptions")
        {
            bool status = true;
            string exception = null, innerException = null, errorMsg = null;
            const string DESCRIPTION = "description";
            int code = 0, new_records = 0;
            object obj = DBNull.Value;
            SqlConnection targetConnection = GetOpenedSqlConnection();
            if (targetConnection == null || targetConnection.State != ConnectionState.Open)
            {
                if (targetConnection != null)
                    targetConnection.Dispose();

                return false;
            }

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                //cmdTgt.Transaction  = transaction;
                //cmdTgt.CommandText  = string.Format(DataLayer.GENERIC_TARGET_SELECTION, "code, description", TgtIniCatalog, "DocumentDescriptions", DataLayer.ORDER_BY, "code");
                try
                {
                    foreach (string docType in DataLayer.DOCUMENT_TYPES)
                    {
                        if (cmdTgt.Parameters.Count > 0)
                            cmdTgt.Parameters.Clear();

                        cmdTgt.CommandText = string.Format(DataLayer.SELECT_AUXILIARY_KEYDUP_QRY_FORMAT,
                            "code", TgtIniCatalog, targetTableName, DESCRIPTION, DESCRIPTION);
                        cmdTgt.Parameters.AddWithValue(string.Format("@{0}", DESCRIPTION), docType.Trim() as object);
                        obj = cmdTgt.ExecuteScalar();
                        if (obj != DBNull.Value && obj != null)
                            code = int.Parse(obj.ToString());
                        else
                        {
                            cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT,
                                TgtIniCatalog, targetTableName, DESCRIPTION, string.Format("@{0}", DESCRIPTION));
                            if (cmdTgt.ExecuteNonQuery() > 0)
                            {
                                using (SqlCommand cmdAux = new SqlCommand())
                                {
                                    cmdAux.CommandType = CommandType.Text;
                                    cmdAux.Connection = targetConnection;
                                    cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                    //cmdAux.Transaction = transaction;
                                    int new_code = 0;
                                    if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                    {
                                        code = new_code;
                                        ++new_records;
                                    }
                                }
                            }
                        }

                        // add to adictionary
                        DocumentReversalCodesList.Add(docType, code);
                    }   // end for loop
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage("Document Description Codes List Initialization Error", exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //if (transaction != null)
                        //{
                        //    if (transaction.Connection != null && transaction.Connection.State == ConnectionState.Open)
                        //        transaction.Rollback();
                        //    transaction.Dispose();
                        //}
                        status = false;
                    }
                    else
                    {
                        //if (new_records > 0
                        //    transaction.Commit();
                    }
                    //transaction.Dispose();
                    CloseConnection(targetConnection);
                }
            }

            return status;
        }
        // end added on 05/08/2020 ////////////////////////////////////////////////////////////////     

        // Auxiliary method
        #region _AUXILIARY_METHODS
        private int GetPrimaryKeyMinValue(/*OdbcConnection sourceConnection,*/ string sourceTableName, string pk_name)
        {
            int ret = 1;
            string errorMsg, exception = null, innerException = null;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = string.Format(DataLayer.PKEY_MINIMUM_SELECTION_QUERY, pk_name, sourceTableName);

                try
                {
                    var result = cmdSrc.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        ret = Convert.ToInt32(result);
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
                        errorMsg = DataLayer.GetErrorMessage(SrcDataSource, sourceTableName, exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                    }
                    CloseConnection(sourceConnection);
                }
            }

            return ret;
        }

        private bool UpdateCitiesRecordset()
        {
            bool status = OnUpdateCitiesRecordset();

            if (status)
            {
                int count = DataLayer.targetCityCodes.Count;
                using (OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    status = OnUpdateCitiesRecordset(sourceConnection);
                }
            }

            if (status)
            {
                int count = DataLayer.CityCodes.Count;
                count = DataLayer.DbFoundCityCodesList.Count;   // added on 10/06/2021 for test purposes only
            }

            return status;
        }

        private bool OnUpdateCitiesRecordset()
        {   // city_code changed to symbol_code on 28/06/2021
            string errorMsg, exception = null, innerException = null;
            int city_code = 0, symbol_code = 0;
            bool status = true;

            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                cmdTgt.CommandText = string.Format(DataLayer.SELECT_TARGET_SPECIF_FORMAT, "city_name, city_code", TgtIniCatalog, "Cities", " ORDER BY city_name");      // commented on 28/06/2021
                //cmdTgt.CommandText = string.Format(DataLayer.SELECT_TARGET_SPECIF_FORMAT, "city_name, symbol_code", TgtIniCatalog, "Cities", " ORDER BY city_name");  // corrected on 28/06/2021
                //cmdTgt.Transaction = transaction;

                try
                {
                    using (SqlDataReader reader = cmdTgt.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            while (reader.Read())
                            {
                                if (reader["city_code"] != DBNull.Value && reader["city_code"] != null)         // commented on 28/06/2021
                                //if (reader["symbol_code"] != DBNull.Value && reader["symbol_code"] != null)   // corrected on 28/06/2021
                                {
                                    if (!DataLayer.targetCityCodes.ContainsKey(reader["city_name"].ToString()))
                                    {
                                        city_code = Convert.ToInt32(reader["city_code"]);       // commented on 28/06/2021
                                        //city_code = Convert.ToInt32(reader["symbol_code"]);   // corrected on 28/06/2021
                                        if (city_code != 0)
                                            DataLayer.targetCityCodes.Add(reader["city_name"].ToString().Trim().Trim('\'').Trim('\"').Trim().Replace("\"\"", "\"").Replace("  ", " ").Replace("\t", " "),
                                                city_code);   // corrected on 08/06/2021
                                    }
                                }
                            }
                        }
                        reader.Close();
                    }
                    // added on 08/06/2021 : /////////
                    //cmdTgt.CommandText = string.Format(DataLayer.SELECT_TARGET_SPECIF_FORMAT, "city_code, city_name", TgtIniCatalog, "Cities", " ORDER BY city_code");        // commented on 28/06/2021
                    //cmdTgt.CommandText = string.Format(DataLayer.SELECT_TARGET_SPECIF_FORMAT, "symbol_code, city_name", TgtIniCatalog, "Cities", " ORDER BY symbol_code");    // commented on 28/06/2021
                    cmdTgt.CommandText = string.Format(DataLayer.SELECT_TARGET_SPECIF_FORMAT, "symbol_code, city_code", TgtIniCatalog, "Cities", " ORDER BY symbol_code");      // corrected on 01/07/2021
                    using (SqlDataReader reader = cmdTgt.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            while (reader.Read())
                            {
                                //if (reader["city_code"] != DBNull.Value && reader["city_code"] != null)         // commented on 28/06/2021
                                if (reader["symbol_code"] != DBNull.Value && reader["symbol_code"] != null)   // corrected on 28/06/2921
                                {
                                    symbol_code = Convert.ToInt32(reader["symbol_code"]);   // corrected on 01/07/2021
                                    city_code   = Convert.ToInt32(reader["city_code"]);     // corrected on 28/06/2021
                                    //if (city_code != 0 && !DataLayer.targetCityList.ContainsKey(city_code))   // commented on 01/07/2021
                                    if (symbol_code != 0 && !DataLayer.targetCitySymbolCodesList.ContainsKey(symbol_code)) // corrected on 01/07/2021
                                    {
                                        //DataLayer.targetCityList.Add(city_code, reader["city_name"].ToString());
                                        DataLayer.targetCitySymbolCodesList.Add(symbol_code, city_code);
                                    }
                                }
                            }
                        }
                        reader.Close();
                    }
                    // end added on 08/06/2021 ///////
                }
                catch (SqlException ex)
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
                        errorMsg = DataLayer.GetErrorMessage("Failed to update city codes", exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //transaction.Rollback();
                        //transaction.Dispose();
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }
                    CloseConnection(targetConnection);
                }
            }

            return status;
        }

        private bool OnUpdateCitiesRecordset(OdbcConnection sourceConnection)
        {
            string srcCityName, errorMsg, exception = null, innerException = null;
            // string tgtCityName = null,   // added on 09/06/2021
            int old_code = 0, new_code = 0, out_code = 0;
            bool status = true;

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, "city_code, city_name", "t_city", DataLayer.ORDER_BY, "city_code");

                try
                {
                    // condition added on 09/06/2021 : ////
                    if (File.Exists(DataLayer.CITY_NOT_FOUND_FILE_NAME))
                        File.Delete(DataLayer.CITY_NOT_FOUND_FILE_NAME);
                    // end condition added on 09/06/2021 //

                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            while (reader.Read())
                            {
                                if (reader["city_code"] != DBNull.Value && reader["city_code"] != null)
                                {
                                    old_code = Convert.ToInt32(reader["city_code"]);
                                    if (old_code != 0)
                                    {
                                        srcCityName = reader["city_name"].ToString().Trim().Trim('\'').Trim('\"').Trim().Replace("\"\"", "\"").Replace("  ", " ").Replace("\t", " ");
                                        // block added on 09/06/2021 : ////////////////////////////
                                        //if (DataLayer.targetCityList.ContainsKey(old_code) &&
                                        //    DataLayer.targetCityList.TryGetValue(old_code, out tgtCityName) &&
                                        //    !string.IsNullOrEmpty(tgtCityName) &&
                                        //    (tgtCityName == srcCityName || tgtCityName.IndexOf(srcCityName) == 0) || 
                                        //    (!string.IsNullOrEmpty(srcCityName.Split('-')[0]) && 
                                        //    tgtCityName.IndexOf(srcCityName.Split('-')[0]) == 0))
                                        // upper block replaced on 01/07/2021 : ///////////////////
                                        if (DataLayer.targetCitySymbolCodesList.ContainsKey(old_code) &&
                                            DataLayer.targetCitySymbolCodesList.TryGetValue(old_code, out out_code))
                                            new_code = out_code;
                                        else
                                            // end block added on 09/06/2021
                                            new_code = DataLayer.GetNewCode(srcCityName, "Cities");
                                        // conditions added on 09/06/2021 : ///////////////////////
                                        if (new_code == 0)
                                            new_code = GetCityCodeFromTargetDbTable(srcCityName);

                                        if (new_code == 0)
                                            DataLayer.WriteCityErrorLog(old_code, srcCityName);
                                        // ende conditions added on 09/06/2021 ////////////////////

                                        if (!DataLayer.CityCodes.ContainsKey(old_code))
                                            DataLayer.CityCodes.Add(old_code, new_code);
                                    } // end condition "old_code != 0"
                                }
                            }
                        }
                        reader.Close();
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (FileNotFoundException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";

                }
                catch (IOException ex)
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
                        errorMsg = DataLayer.GetErrorMessage("Failed to update city codes", exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                }
            }

            return status;
        }

        private bool IsNullForeignKeyValue(string targetTableName, OdbcDataReader reader)
        {
            bool ret = false;
            string pKeyName = null, fKeyName = null, errorMsg = null;

            switch (targetTableName.ToLower())
            {   // temporary commented for test:
                //case "visits":
                //    if (reader["licence"] == DBNull.Value ||
                //        reader["licence"] == null ||
                //        string.IsNullOrEmpty(reader["licence"].ToString()))
                //    {
                //        pKeyName = "code";
                //        fKeyName = "licence";
                //        ret = true;
                //    }
                //    break;
                // end temporary commented for test
                case "timetable":
                    if (reader["cust_num"] == DBNull.Value ||
                        reader["cust_num"] == null ||
                        string.IsNullOrEmpty(reader["cust_num"].ToString()))
                    {
                        pKeyName = "dline";
                        fKeyName = "cust_num";
                        ret = true;
                    }
                    if (reader["visit_code"] == DBNull.Value ||
                    reader["visit_code"] == null ||
                    string.IsNullOrEmpty(reader["visit_code"].ToString()))
                    {
                        pKeyName = "dline";
                        fKeyName = "visit_code";
                        ret = true;
                    }
                    break;
            }

            if (ret)
            {
                errorMsg = string.Format("Skip error record in the Table \"{0}\", {1} = {2}: foreign key {3} is null or not defined",
                    targetTableName, pKeyName, reader[pKeyName].ToString(), fKeyName);
                DataLayer.Update_Error_File(errorMsg);
            }

            return ret;
        }

        private bool IsSkipCondition(string targetTableName, string primaryKeyName, OdbcDataReader reader)
        {
            bool ret = false;
            int code = 0, index = Convert.ToInt32(reader[primaryKeyName]);

            switch (targetTableName.ToLower())
            {
                case "visits":
                    if (reader["cust_num"] != DBNull.Value)
                    {
                        code = Convert.ToInt32(reader["cust_num"]);
                        if (DataLayer.SkippedCustomersList.Contains(code))
                        {
                            ret = true;
                            DataLayer.SkippedVisitsList.Add(index);
                        }
                    }
                    break;
                case "debits":
                    if (reader["code"] != DBNull.Value)
                    {
                        code = Convert.ToInt32(reader["code"]);
                        if (DataLayer.SkippedVisitsList.Contains(code))
                        {
                            ret = true;
                            DataLayer.SkippedDebitsList.Add(index);
                        }
                    }
                    break;
                case "timetable":
                    if (reader["cust_num"] != DBNull.Value)
                    {
                        code = Convert.ToInt32(reader["cust_num"]);
                        if (DataLayer.SkippedCustomersList.Contains(code))
                        {
                            ret = true;
                            DataLayer.SkippedTimetableList.Add(index);
                        }
                    }
                    break;
            }

            return ret;
        }

        // overloaded function added on 01/04/2020: /////
        private bool IsSkipCondition(string sourceTableName, OdbcDataReader reader)
        {
            bool ret = false;
            switch (sourceTableName.ToLower())
            {
                case "answer":
                    if (reader["answer_blob"] == DBNull.Value ||
                        reader["answer_blob"] == null ||
                        string.IsNullOrEmpty(reader["answer_blob"].ToString()))
                        ret = true;
                    break;
                case "form_outer_doc":
                    ret = !DocFileTransfer.IsSourceFileExist(reader["doc_name"].ToString(), /*DocSourceDirectory*/ ExternalsDirectory); // corrected on 11/07/2021
                    break;
            }

            return ret;
        }

        // end of overloaded function added on 01/04/2020

        private bool CheckDelReasonsTable()
        {
            bool status = true;
            int? delReasonCount = 0;
            string exception = null, innerException = null, errorMsg;

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = GetOpenedOdbcConnection(SrcConnectionString);
                cmdSrc.CommandText = string.Format(DataLayer.GENERIC_COUNT_SELECTION_QUERY, "*", "delreason");

                try
                {
                    delReasonCount = cmdSrc.ExecuteScalar() as int?;
                    cmdSrc.CommandText = string.Format(DataLayer.SELECT_VALUES_LIST_FORMAT, "reason_code", "reason_code", "deltimetable");
                    DelReasonList = cmdSrc.ExecuteScalar().ToString();
                    if (!string.IsNullOrEmpty(DelReasonList) && (delReasonCount == null || delReasonCount == 0))
                    {
                        NeedUpdateDelReasonsTable = true;
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage("", exception, innerException).TrimEnd();
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                }
            }

            //if (status && needUpdate)
            //{
            //    status = UpdateDelReasonsTable(sourceConnection, delReasonList);
            //}

            return status;
        }

        private bool UpdateDelReasonsTable(OdbcConnection sourceConnection, string delReasonList, string tableName = "delreason")
        {
            bool status = true;
            OdbcTransaction transaction = sourceConnection.BeginTransaction(IsolationLevel.Serializable);  // BEGIN TRANSACTIONS IN SOURCE DB
            string exception = null, innerException = null, errorMsg,
                values = DataLayer.GetParametersSet(tableName),
                fields = values.Replace("@", "");
            string[] delReasonArray = delReasonList.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            //string[] fields_array = fields.Split(',');
            //string[] values_array = values.Split(',');
            int code = 0;

            if (delReasonArray.Length == 0)
                return status;

            using (OdbcCommand cmdTgt = new OdbcCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = sourceConnection;
                cmdTgt.CommandText = string.Format(DataLayer.INSERT_SOURCE_COMMON_FORMAT, tableName, fields, values);

                try
                {
                    foreach (string item in delReasonArray)
                    {
                        if (int.TryParse(item, out code))
                        {
                            if (cmdTgt.Parameters.Count > 0)
                                cmdTgt.Parameters.Clear();

                            //cmdTgt.Parameters.AddWithValue("code", code as object);
                            cmdTgt.Parameters.AddWithValue("reason", GetDefaultDelReasonDescription(code) as object);

                            cmdTgt.Transaction = transaction;
                            if (cmdTgt.ExecuteNonQuery() == 0)
                            {
                                errorMsg = string.Format("Failed to insert data for code = {0} into \"{1}\" table", code, tableName);
                                DataLayer.Update_Error_File(errorMsg);
                            }
                        }
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage("", exception, innerException).TrimEnd();
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    else
                    {
                        transaction.Commit();
                        transaction.Dispose();
                    }
                }
            }

            return status;
        }


        private string GetDefaultDelReasonDescription(int code)
        {
            string delReasonDesc = null;

            switch (code)
            {
                case 1:
                    delReasonDesc = "מחיקת ממתינים";
                    break;
                case 2:
                    delReasonDesc = "אין התחייבות";
                    break;
                case 3:
                    delReasonDesc = "תור לא מתאים";
                    break;
                case 4:
                    delReasonDesc = "ביצע בדיקה זאת";
                    break;
                case 5:
                    delReasonDesc = "קיים תור במועד";
                    break;
                case 6:
                    delReasonDesc = "הקדמת תור";
                    break;
                case 7:
                    delReasonDesc = "מוותר על הבדיקה";
                    break;
                case 8:
                    delReasonDesc = "ישן";
                    break;
                case 9:
                    delReasonDesc = "לא הגיע";
                    break;
                case 10:
                    delReasonDesc = "תור נדחה";
                    break;
                default:
                    delReasonDesc = "test";
                    break;
            }

            return delReasonDesc;
        }

        private bool GetDebitsGlobalData(OdbcConnection sourceConnection)
        {
            bool status = true;
            string exception = null, innerException = null, errorMsg;

            try
            {
                using (OdbcCommand cmdSrc = new OdbcCommand())
                {
                    cmdSrc.CommandType = CommandType.Text;
                    cmdSrc.Connection = sourceConnection;
                    cmdSrc.CommandText = string.Format(DataLayer.SELECT_GLOBAL_PAR_VALUE, "g_acc_wide");
                    g_acc_wide = RetrieveDebitsGlobalData(cmdSrc, "g_acc_wide");        // corrected on 22/03/2021
                                                                                        //(cmdSrc.ExecuteScalar().ToString() ?? string.Empty).Trim();   // commented on 22/03/2021

                    cmdSrc.CommandText = string.Format(DataLayer.SELECT_GLOBAL_PAR_VALUE, "g_acc_org_num");
                    g_acc_org_num = RetrieveDebitsGlobalData(cmdSrc, "g_acc_org_num");  // corrected on 22/03/2021
                    //(cmdSrc.ExecuteScalar().ToString() ?? string.Empty).Trim();       // commented on 22/03/2021
                }
            }
            catch (OdbcException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (InvalidCastException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (IndexOutOfRangeException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (NullReferenceException ex)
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
                    errorMsg = DataLayer.GetErrorMessage("", exception, innerException).TrimEnd();
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }

        // function added on 22/03/2021: ////////
        private string RetrieveDebitsGlobalData(OdbcCommand cmdSrc, string paramName)
        {
            string paramValue = null, exception = null;
            try
            {
                paramValue = (cmdSrc.ExecuteScalar().ToString() ?? string.Empty).Trim();
            }
            catch (OdbcException ex)
            {
                exception = ex.Message;
            }
            catch (NullReferenceException ex)
            {
                exception = ex.Message;
            }
            catch (Exception ex)
            {
                exception = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    if (paramValue == null)
                    {
                        paramValue = (paramName == "g_acc_wide") ? "y" : "";
                    }
                }
            }

            return paramValue;
        }
        // end function added on 22/03/2021: ////

        private string GetAccPrimeForDebit(int debit_line_code, string acc_add)
        {
            string acc_prime = null;

            if (g_acc_wide == "y")
            {
                if (acc_add == "oldacc")
                    acc_prime = string.Format("{0:00000000}", debit_line_code);
                else if (acc_add.Length > 0)
                    acc_prime = acc_add + string.Format("{0:00000000}", debit_line_code);
                else
                {
                    if (string.IsNullOrEmpty(g_acc_org_num))
                        g_acc_org_num = "!!!";
                    else if (g_acc_org_num.Length >= 3)
                        g_acc_org_num = g_acc_org_num.Substring(g_acc_org_num.Length - 3);
                    else
                        g_acc_org_num = new string('!', 3 - g_acc_org_num.Length) + g_acc_org_num;

                    acc_prime = g_acc_org_num + "0000" + string.Format("{0:00000000}", debit_line_code);
                }
            }
            else
                acc_prime = string.Format("{0:00000000}", debit_line_code);

            return acc_prime;
        }

        // function changed on 06/08/2020
        private bool CheckColumnExsistance(string tableName, string fieldName)
        {
            bool status = false;
            string exception = null, innerException = null, errorMsg;
            SqlConnection targetConnection = GetOpenedSqlConnection();

            try
            {
                using (SqlCommand cmdTgt = new SqlCommand())
                {
                    cmdTgt.CommandType  = CommandType.Text;
                    cmdTgt.Connection   = targetConnection;
                    cmdTgt.CommandText  = string.Format(DataLayer.SELECT_INFOSCHEMA_COLUMNS, tableName, fieldName);
                    //cmdTgt.Transaction = transaction;
                    status = (Convert.ToInt16(cmdTgt.ExecuteScalar()) == 0 ? false : true);
                }
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (InvalidCastException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (IndexOutOfRangeException ex)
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
                    errorMsg = DataLayer.GetErrorMessage("", exception, innerException).TrimEnd();
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                }
                else
                {
                    switch (tableName.ToLower())
                    {
                        case "debits":
                            switch (fieldName)
                            {
                                case "acc_prime":
                                    is_acc_prime = status;
                                    break;
                            }
                            break;
                    }
                }
                CloseConnection(targetConnection);
            }

            return status;
        }

        // added on 28/10/2021 : /////////////////////
        private bool CheckUpdateColumnExsistance(string tableName, string fieldName = LAST_UPDATE_COLUMN)
        {
            bool status = false;
            string exception = null, innerException = null, errorMsg;
            OdbcConnection srcConnection = GetOpenedOdbcConnection(SrcConnectionString);

            try
            {
                using (OdbcCommand cmdSrc = new OdbcCommand())
                {
                    cmdSrc.CommandType  = CommandType.Text;
                    cmdSrc.Connection   = srcConnection;
                    cmdSrc.CommandText  = string.Format(DataLayer.SELECT_SISCOLUMNS_INFO, tableName, fieldName);
                    //cmdTgt.Transaction = transaction;
                    status = (Convert.ToInt16(cmdSrc.ExecuteScalar()) == 0 ? false : true);
                }
            }
            catch (OdbcException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (InvalidCastException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (IndexOutOfRangeException ex)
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
                    errorMsg = DataLayer.GetErrorMessage("", exception, innerException).TrimEnd();
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                }
               
                CloseConnection(srcConnection);
            }

            return status;
        }
        // end added on 28/10/2021 ///////////////////
        // ADDED ON 12/09/2021 : /////////////////////
        private bool CheckFileTransferTemporaryTable(ref bool exist, string tableName = DataLayer.TMP_FILE_TRANSFER_TABLE)
        {
            bool status = true;
            string exception = null, innerException = null, errorMsg;

            try
            {
                using (OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        using (OdbcCommand cmd = new OdbcCommand())
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection = conn;
                            cmd.CommandText = string.Format(DataLayer.CHECK_TEMP_TABLE_QUERY, tableName);

                            exist = int.Parse(cmd.ExecuteScalar().ToString()) != 0;
                        }
                        CloseConnection(conn);
                    }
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Check of temporary table '{0}' exsistance ", tableName),
                        exception, innerException);
                    MessageBox.Show(errorMsg, "DATABASE CHECK ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }

        private bool CreateFileTranserTemporaryTable(string tableName = DataLayer.TMP_FILE_TRANSFER_TABLE)
        {
            bool status = true;
            string exception = null, innerException = null, errorMsg;

            try
            {
                using (OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        // condition added on 29/09/2021 : //////////
                        if (!IsAuthenticated)
                        {
                            if (!Authentication(conn))
                            {
                                CloseConnection(conn);
                                return false;
                            }
                        }
                        // end condition added on 29/09/2021 ////////
                        
                        using (OdbcCommand cmd = new OdbcCommand())
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection  = conn;
                            cmd.CommandText = string.Format(DataLayer.CREATE_TEMP_TABLE_QUERY, tableName);

                            cmd.ExecuteNonQuery();
                        }
                    }

                    CloseConnection(conn);
                }
            }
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Creation of temporary table '{0}' ", tableName), exception, innerException);
                    MessageBox.Show(errorMsg, "DATABASE CHECK ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }

        private bool CheckSaveDocumentFilesDirectories()
        {
            bool status = true;
            for (int index = 0; index < DataLayer.FILES_TRANSFER_PARAMETERS.Length; index++)
            {
                string par_name = DataLayer.FILES_TRANSFER_PARAMETERS[index], par_val = null;
                switch (index)
                {
                    case 0:
                        par_val = DocSourceDirectory;
                        break;
                    case 1:
                        par_val = DocTargetDirectory;
                        break;
                    case 2:
                        par_val = TgtDataSource;
                        break;
                    case 3:
                        par_val = TgtIniCatalog;
                        break;
                    case 4:
                        par_val = SplitLibrary.ToString();
                        break;
                    case 5:
                        par_val = DocExtSourceDirectory;
                        break;
                }
                status = status && OnCheckSaveDocumentFilesDirectories(par_name, par_val, index);
            }

            return status;
        }

        private bool OnCheckSaveDocumentFilesDirectories(string par_name, string par_val, int index)
         {
            bool status = true;
            string exception = null, innerException = null, errorMsg;
            int? count = CheckParameter(par_name);
            if (count == null)
                return false;

            try
            {
                using (OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                      //if (par_name == DataLayer.FILES_TRANSFER_PARAMETERS[0] && count == 0)       // commented on 25/01/2022
                        if (par_name == DataLayer.FILES_TRANSFER_PARAMETERS[0] || count == 0)   // corrected on 25/01/2022
                        {
                            if (!Authentication(conn))
                                return false;
                        }
                        using (OdbcCommand cmd = new OdbcCommand())
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection = conn;
                            cmd.CommandText = (count == 0) ?
                                DataLayer.PARAMETER_TABLE_INSERT_QUERY :
                                DataLayer.PARAMETER_TABLE_UPDATE_QUERY;

                            if (cmd.Parameters.Count > 0)
                                cmd.Parameters.Clear();

                            cmd.Parameters.AddWithValue("par_name", par_name as object);
                            cmd.Parameters.AddWithValue("par_val", par_val as object);

                            if (cmd.ExecuteNonQuery() >= 0)
                            {
                                txtStatus.Text = string.Format("Check parameter '{0}' in t_parameter table", par_name);
                                UpdateStatusMonitor();
                            }
                            CloseConnection(conn);
                        }
                    }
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Check parameter '{0}' presence in t_parameter table '{0}'", par_name),
                        exception, innerException);
                    MessageBox.Show(errorMsg, "DATABASE CHECK ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }

        private int? CheckParameter(string par_name)
        {
            int? result = null;
            string exception = null, innerException = null, errorMsg;
            try
            {
                using (OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        using (OdbcCommand cmd = new OdbcCommand())
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection = conn;
                            cmd.CommandText = string.Format(DataLayer.GENERIC_PARAM_TAB_COUNT_QUERY, par_name);

                            result = cmd.ExecuteScalar() as int?;
                        }
                        CloseConnection(conn);
                    }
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Check parameter '{0}' presence in t_parameter table '{0}'", par_name),
                        exception, innerException);
                    MessageBox.Show(errorMsg, "DATABASE CHECK ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    result = null;
                }
            }

            return result;
        }

        private bool Authentication(OdbcConnection connection)
        {
            bool status = true;
            string exception = null, innerException = null, errorMsg;

            if (connection != null && connection.State == ConnectionState.Open)
            {
                try
                {
                    using (OdbcCommand cmd = new OdbcCommand(DataLayer.SOURCE_DB_AUTHENTICATION_QRY, connection))
                    {
                        int ret = cmd.ExecuteNonQuery();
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
                        errorMsg = DataLayer.GetErrorMessage("Check Database Authentication", exception, innerException);
                        MessageBox.Show(errorMsg, "DATABASE UPDATE ERROR");
                        DataLayer.Update_Error_File(errorMsg);
                    }
                    else // condition added on 29/09/2021
                    {
                        IsAuthenticated = true;
                    }
                }
            }

            return status;
        }
        // END ADDED ON 12/09/2021 ///////////////////
        #endregion _AUXILIARY_METHODS

        // Additional methods for files transfer
        #region _DOCUMENT_FILES_TRANSFER
        private void chkTransferAnswer_CheckedChanged(object sender, EventArgs e)
        {
            TransferAnswers = ((CheckBox)sender).Checked;
        }

        private void cmbDocumentDescriptionCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblDocDescCodeError.Visible = string.IsNullOrEmpty(((ComboBox)sender).Text);
            if (lblDocDescCodeError.Visible)
                DocDescriptionCode = 0;
            else
            {
                KeyValuePair<int, string> item_pair = (KeyValuePair<int, string>)((ComboBox)sender).SelectedItem;
                DocDescriptionCode = item_pair.Key;
            }
        }

        private void cmbDocumentDescriptionCode_TextUpdate(object sender, EventArgs e)
        {
            lblDocDescCodeError.Visible = string.IsNullOrEmpty(((ComboBox)sender).Text);
        }

        private void txtSourceDirectory_TextChanged(object sender, EventArgs e)
        {
            lblSourceDirectoryError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text) && !optTransferRecords.Checked;  // condition added on 03/08/2020
        }

        // added on 24/01/2022 : ///////////////////////////////////////////////////
        private void txtExtSourceDirectory_TextChanged(object sender, EventArgs e)
        {
            //lblExtSourceDirectoryError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text) && !optTransferRecords.Checked;
        }
        // end added on 24/01/2022 /////////////////////////////////////////////////
        private void txtDestinationDirectory_TextChanged(object sender, EventArgs e)
        {
            lblDestinationDirError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text) && !optTransferRecords.Checked;   // condition added on 03/08/2020
        }

        private bool CopyTo_DocumentsStoresTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction,*/ string sourceTableName, string targetTableName, string srcPrimaryKey, string primaryKeyName, List<string> fkeysList)
        {
            string errorMsg, exception = null, innerException = null,
                //alter_field = null, default_value = string.Empty, alter_value = string.Empty,
                source = DataLayer.GetParametersSet(sourceTableName),
                values = DataLayer.GetParametersSet(targetTableName),
                fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            string[] source_array = source.Split(',');
            byte[] bytData = null;

            int rows = 0, records = 0, new_value = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021
            bool status = true, skip = false;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            //SqlConnection targetConnection = GetOpenedSqlConnection();

            using (OdbcCommand cmdSrc = new OdbcCommand())
            //using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = string.Format(DataLayer.SELECT_OUTDOC_SOURCE_FORMAT,   // DataLayer.SELECT_SOURCE_SPECIF_FORMAT,   // corrected on 06/09/2021
                    (sourceTableName.ToLower() == "answer") ? 
                    DataLayer.TAB_ANSWER_FIELDS : 
                    DataLayer.TAB_FORM_OUTER_DOC_FIELDS,
                    sourceTableName, 
                    (sourceTableName.ToLower() == "answer") ?
                    DataLayer.ANSWER_BLOB_RESTRICT :
                    DataLayer.OUTDOC_NAME_RESTRICT,
                    //DataLayer.ORDER_BY, // commented on 06/09/2021
                    srcPrimaryKey);

                //cmdTgt.CommandType = CommandType.Text;
                //cmdTgt.Connection = targetConnection;
                //cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                // added on 25/01/2022 : ///////////////////////
                records = GetRecordsCount(sourceTableName, 
                    (sourceTableName.ToLower() == "answer") ?
                        DataLayer.ANSWER_BLOB_RESTRICT :
                        DataLayer.OUTDOC_NAME_RESTRICT);
                // end added on 25/01/2022 /////////////////////

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            if (reader.RecordsAffected != -1)   // condition added on 25/01/2022
                                records = reader.RecordsAffected;

                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    if (IsSkipCondition(sourceTableName, reader))
                                        continue;

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        if (fields_array[index] == "doc_desc" || fields_array[index] == "active")
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index],
                                                (fields_array[index] == "doc_desc") ?
                                                    DocDescriptionCode as object :
                                                    'y' as object);
                                            continue;
                                        }
                                        else if (fields_array[index] == "agree_email")
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index],
                                                (sourceTableName.ToLower() == "form_outer_doc") ?
                                                    reader[source_array[index]] as object :
                                                    'n' as object);
                                            continue;
                                        }
                                        // added on 15/11/2020
                                        else if (fields_array[index] == "file_extension" && sourceTableName == "answer")
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index], DOC_EXTENSION as object);
                                            continue;
                                        }

                                        if (fkeysList.Contains(fields_array[index]))
                                        {
                                            if (reader[source_array[index]] != DBNull.Value && reader[source_array[index]] != null)
                                            {
                                                new_value = DataLayer.GetNewCode(Convert.ToInt32(reader[source_array[index]]), targetTableName, fields_array[index]);
                                                // condition added on 25/01/2022 : //////////////////////////////////////////////////////////////////////////////////////
                                                if (new_value <= 0)
                                                {
                                                    string refTargetTable = fields_array[index] == "visit_code" ? "Visits" : "Customers";
                                                    new_value = GetNewCodeFromTable(refTargetTable, Convert.ToInt32(reader[source_array[index]]), source_array[index]);
                                                }
                                                // end condition added on 25/01/2022 ////////////////////////////////////////////////////////////////////////////////////
                                                if (new_value > 0)
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                }
                                                else
                                                {
                                                    skip = true;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                        else
                                        {
                                            if (reader[source_array[index]] != DBNull.Value && reader[source_array[index]] != null)
                                            {
                                                string typeName = reader[source_array[index]].GetType().Name;

                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[source_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[source_array[index]] as object);
                                                    else
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                else
                                                {
                                                    if (fields_array[index] == "agree_email" && sourceTableName.ToLower() == "answer")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], 'n' as object);
                                                    // condition added on 02/07/2020 : ////////////////
                                                    else if (fields_array[index] == "file_extension" && sourceTableName == "form_outer_doc")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index],
                                                            Path.GetExtension(reader["doc_name"].ToString()).TrimStart(DOT) as object);
                                                    // end condition added on 02/07/2020 //////////////
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[source_array[index]] as object);
                                                }
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                    }

                                    if (skip)
                                        continue;

                                    //cmdTgt.Transaction = transaction;
                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++; // added here
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, sourceTableName, rows, "rows from", records);
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                //SqlConnection auxTargetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                //cmdAux.Transaction = transaction;
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    // Transfer File, Define Library name
                                                    if (sourceTableName.ToLower() == "answer")
                                                    {
                                                        bytData = (byte[])reader["answer_blob"];
                                                        DocFileTransfer.WriteBinaryFile(new_code, bytData);
                                                    }
                                                    else
                                                    {
                                                        string docName = reader["doc_name"].ToString();
                                                        DocFileTransfer.CopyDocumentFile(new_code, docName);
                                                    }
                                                }
                                                //CloseConnection(auxTargetConnection);
                                            }
                                        }
                                    }
                                }   // end loop by reader.Read()
                                CloseConnection(targetConnection);
                            }
                            reader.Close();
                        }   // end condition block if reader...
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //if (transaction != null)
                        //{
                        //    if (transaction.Connection != null && transaction.Connection.State == ConnectionState.Open)
                        //        transaction.Rollback();
                        //    transaction.Dispose();
                        //}
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }
                    //CloseConnection(sourceConnection);
                }
            }
            CloseConnection(sourceConnection);
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }


        private bool OnInitDocDescCodeDropDownList()
        {
            DocumentCodesList = new Dictionary<int, string>();
            //SqlConnection targetConnection = GetOpenedSqlConnection();
            //if (targetConnection == null || targetConnection.State != ConnectionState.Open)
            //{
            //    if (targetConnection != null)
            //        targetConnection.Dispose();

            //    return false;
            //}

            return InitDocDescCodeDropDownList(/*targetConnection*/);
        }

        private bool InitDocDescCodeDropDownList(/*SqlConnection targetConnection*/)
        {
            bool status = true;
            int records = 0;
            string exception = null, innerException = null, errorMsg = null;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
            if (targetConnection == null || targetConnection.State != ConnectionState.Open)
            {
                if (targetConnection != null)
                    targetConnection.Dispose();

                return false;
            }

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                cmdTgt.CommandText = string.Format(DataLayer.GENERIC_TARGET_SELECTION, "code, description", TgtIniCatalog, "DocumentDescriptions", DataLayer.ORDER_BY, "code");
                try
                {
                    using (SqlDataReader reader = cmdTgt.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            while (reader.Read())
                            {
                                DocumentCodesList.Add(Convert.ToInt32(reader["code"]), reader["description"].ToString());
                            }
                        }
                    }
                    if (DocumentCodesList.Count > 0)
                        cmbDocumentDescriptionCode.DataSource = DocumentCodesList.ToList();
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage("Document Description Codes List Initialization Error", exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        CloseConnection(targetConnection);
                        status = false;
                    }
                    CloseConnection(targetConnection);
                }
            }

            return status;
        }

        private string GetTargetSqlConnectionString()
        {
            string error = null;
            TgtUserName = txtTgtUserID.Text.Trim();
            TgtPassword = txtTgtPassword.Text.Trim();
            TgtDataSource = txtTgtDataSource.Text.Trim();
            TgtIniCatalog = txtTgtCatalog.Text.Trim();

            if (string.IsNullOrEmpty(TgtUserName))
            {
                error = "User ID is not defined";
            }
            else if (string.IsNullOrEmpty(TgtPassword))
            {
                error = "Password is not defined";
            }
            else if (string.IsNullOrEmpty(TgtDataSource))
            {
                error = "Data Source is not de finded";
            }
            else if (string.IsNullOrEmpty(TgtIniCatalog))
            {
                error = "Catalog is not defined";
            }

            if (!string.IsNullOrEmpty(error))
            {
                string errorMsg = string.Format("Failed to fill Document Description Code list:\n {0} for SQL server", error);
                MessageBox.Show(error, DataLayer.TRANSFER_ERROR);
                DataLayer.Update_Error_File(error);
                return null;
            }

            TgtConnectionString = string.Format(DataLayer.TARGET_CONNECTION_STRING_FORMAT, TgtDataSource, TgtIniCatalog, TgtUserName, TgtPassword);

            return TgtConnectionString;
        }
        #endregion _DOCUMENT_FILES_TRANSFER 

        // functions added on 26/05/2020 : ///////

        private void chkTransferWrongPhones_CheckedChanged(object sender, EventArgs e)
        {
            TranferPhonesEmails = ((CheckBox)sender).Checked;
        }

        // corrected on 09/08/2021 : //////////////////////////////////////////////////////////////
//        private bool CorrectCustomersTable(/*SqlConnection targetConnection, SqlTransaction transaction*/)
//        {
//            bool status = true;
//            string CUSTOMERS = "Customers", exception = null, errorMsg;
//            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

//            try
//            {
//                using (SqlCommand cmdTgt = new SqlCommand())
//                {
//                    cmdTgt.CommandType = CommandType.Text;
//                    cmdTgt.Connection = targetConnection;
//                    //cmdTgt.Transaction = transaction;

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set addphone = ltrim(rtrim(addphone)), email = ltrim(rtrim(email)), 
//homephone = ltrim(rtrim(homephone)), workphone = ltrim(rtrim(workphone)), 
//mobilephone = ltrim(rtrim(mobilephone)), fax = ltrim(rtrim(fax))");
//                    cmdTgt.ExecuteNonQuery();

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set p_o_b = null where p_o_b = 0");
//                    cmdTgt.ExecuteNonQuery();

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set home = null where home = 0");
//                    cmdTgt.ExecuteNonQuery();

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set sex = null where ltrim(rtrim(sex)) = ''");
//                    cmdTgt.ExecuteNonQuery();

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set email = null where ltrim(rtrim(email)) = ''");
//                    cmdTgt.ExecuteNonQuery();

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set homephone = null where ltrim(rtrim(homephone)) = ''");
//                    cmdTgt.ExecuteNonQuery();

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set workphone = null where ltrim(rtrim(workphone)) = ''");
//                    cmdTgt.ExecuteNonQuery();

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set mobilephone = null where ltrim(rtrim(mobilephone)) = ''");
//                    cmdTgt.ExecuteNonQuery();

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set fax = null where ltrim(rtrim(fax)) = ''");
//                    cmdTgt.ExecuteNonQuery();

//                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, CUSTOMERS,
//                        @"set addphone = null where ltrim(rtrim(addphone)) = ''");
//                    cmdTgt.ExecuteNonQuery();
//                }
//            }
//            catch (SqlException ex)
//            {
//                exception = ex.Message;
//            }
//            catch (Exception ex)
//            {
//                exception = ex.Message;
//            }
//            finally
//            {
//                if (!string.IsNullOrEmpty(exception))
//                {
//                    errorMsg = DataLayer.GetErrorMessage("Update failed", "customers", exception, "");
//                    MessageBox.Show(errorMsg, "TRANSFER ERROR");
//                    DataLayer.Update_Error_File(errorMsg);
//                    status = false;
//                }
//                CloseConnection(targetConnection);
//            }

//            return status;
//        }

        private bool CorrectVisitsTable(/*SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            bool status = true;
            // added on 07/09/2020 for Dr.Hirsh : ////
            if (TgtIniCatalog.Contains("drhirsh"))
                return status;
            // end added on 07/09/2020 for Dr.Hirsh //
            string VISITS = "Visits", exception = null, errorMsg;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            try
            {
                using (SqlCommand cmdTgt = new SqlCommand())
                {
                    cmdTgt.CommandType = CommandType.Text;
                    cmdTgt.Connection = targetConnection;
                    //cmdTgt.Transaction = transaction;

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set oblignum = null where ltrim(rtrim(oblignum)) = ''");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set remark = null where ltrim(rtrim(remark)) = ''");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set interface_code = null where ltrim(rtrim(interface_code)) = ''");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set remainder_lang = null where ltrim(rtrim(remainder_lang)) = ''");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set my_rem = null where ltrim(rtrim(my_rem)) = ''");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set reminder_ret = null where ltrim(rtrim(reminder_ret)) = ''");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set turn_vnum = null where ltrim(rtrim(turn_vnum)) = ''");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set placement_clerk = null where ltrim(rtrim(placement_clerk)) = ''");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set firstdebit = null where firstdebit = 0");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set turn_date = null where turn_date = '1900-01-01'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set time_actual = null where time_actual = '00:00:00.0000000'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set ans_delivery_date = null where ans_delivery_date = '1900-01-01'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set auto_remainder_time = null where auto_remainder_time = '00:00:00.0000000'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set drink_begin_time = null where drink_begin_time = '1900-01-01 00:00:00.000'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set signature_date = null where signature_date = '1900-01-01'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set signature_time = null where signature_time = '00:00:00.0000000'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set ans_last_watch = null where ans_last_watch = '1900-01-01 00:00:00.000'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set user_oper_time = null where user_oper_time = '00:00:00.0000000'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set send_reminder_sms = null where send_reminder_sms = '1900-01-01 00:00:00.000'");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set turn_agent = null where turn_agent = 0");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set weight = null where weight = 0");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set height = null where height = 0");
                    //cmdTgt.ExecuteNonQuery();

                    //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                    //    @"set demog_code_last_mark = null where demog_code_last_mark = 0");
                    //cmdTgt.ExecuteNonQuery();

                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, VISITS,
                        @"set branch_code = 1 where branch_code is NULL");
                    cmdTgt.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
            }
            catch (Exception ex)
            {
                exception = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    errorMsg = DataLayer.GetErrorMessage("Update failed", "visits", exception, "");
                    MessageBox.Show(errorMsg, "TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
                CloseConnection(targetConnection);
            }

            return status;
        }

        // function commented on 09/08/2021 : /////////////////////////////////////////////////////
        //private bool CorrectBusinessBranchesTable(/*SqlConnection targetConnection, SqlTransaction transaction*/)
        //{
        //    bool status = true;
        //    string BBRANCHES = "BusinessBranches", exception = null, errorMsg;
        //    SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

        //    try
        //    {
        //        using (SqlCommand cmdTgt = new SqlCommand())
        //        {
        //            cmdTgt.CommandType = CommandType.Text;
        //            cmdTgt.Connection = targetConnection;
        //            //cmdTgt.Transaction = transaction;

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set docname = null where ltrim(rtrim(docname)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set header_code = null where header_code = 0");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set branch_name_sms = null where ltrim(rtrim(branch_name_sms)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set address_sms = null where ltrim(rtrim(address_sms)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set header_text = null where rtrim(ltrim(header_text)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set company_code = null where company_code = 0");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set reminder_code = null where rtrim(ltrim(reminder_code)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set address = null where rtrim(ltrim(address)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set pacs_place = null where rtrim(ltrim(pacs_place)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set give_service_code = null where rtrim(ltrim(give_service_code)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set decoding_branch = null where rtrim(ltrim(decoding_branch)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set leumit_report_name = null where rtrim(ltrim(leumit_report_name)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set app_code_klalit = null where rtrim(ltrim(app_code_klalit)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set mahon_code_klalit = null where rtrim(ltrim(mahon_code_klalit)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set ot_mahoz_klalit = null where rtrim(ltrim(ot_mahoz_klalit)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set klalit_code_xml = null where rtrim(ltrim(klalit_code_xml)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set code_health_minister = null where rtrim(ltrim(code_health_minister)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set bituah_leumy_code = null where rtrim(ltrim(bituah_leumy_code)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set phone1 = null where rtrim(ltrim(phone1)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set phone2 = null where rtrim(ltrim(phone2)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set mobile = null where rtrim(ltrim(mobile)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set fax = null where rtrim(ltrim(fax)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set email = null where rtrim(ltrim(email)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set manager = null where rtrim(ltrim(manager)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set zipcode = null where rtrim(ltrim(zipcode)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set mac_file_prefix = null where rtrim(ltrim(mac_file_prefix)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set meuhedet_sapak = null where rtrim(ltrim(meuhedet_sapak)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set macorgnum = null where rtrim(ltrim(macorgnum)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set code_meuhedet = null where rtrim(ltrim(code_meuhedet)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, BBRANCHES,
        //                @"set call_cust_place = null where rtrim(ltrim(call_cust_place)) = ''");
        //            cmdTgt.ExecuteNonQuery();
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    catch (Exception ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    finally
        //    {
        //        if (!string.IsNullOrEmpty(exception))
        //        {
        //            errorMsg = DataLayer.GetErrorMessage("Update failed", "business branches", exception, "");
        //            MessageBox.Show(errorMsg, "TRANSFER ERROR");
        //            DataLayer.Update_Error_File(errorMsg);
        //            status = false;
        //        }
        //        CloseConnection(targetConnection);
        //    }

        //    return status;
        //}
        // end function commented on 09/08/2021 ///////////////////////////////////////////////////
        // added on 08-09/07/2020 : ///////////////////////
        //private bool CorrectDiarysTable(/*SqlConnection targetConnection, SqlTransaction transaction*/)
        //{
        //    bool status = true;
        //    string DIARYS = "Diarys", exception = null, errorMsg;
        //    SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

        //    try
        //    {
        //        using (SqlCommand cmdTgt = new SqlCommand())
        //        {
        //            cmdTgt.CommandType = CommandType.Text;
        //            cmdTgt.Connection = targetConnection;
        //            //cmdTgt.Transaction = transaction;

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, DIARYS,
        //                @"set form_code = null where (ltrim(rtrim(form_code)) = '' or form_code = '0')");   // corrected on 22/09/2020
        //            cmdTgt.ExecuteNonQuery();
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    catch (Exception ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    finally
        //    {
        //        if (!string.IsNullOrEmpty(exception))
        //        {
        //            errorMsg = DataLayer.GetErrorMessage("Update failed", "diarys", exception, "");
        //            MessageBox.Show(errorMsg, "TRANSFER ERROR");
        //            DataLayer.Update_Error_File(errorMsg);
        //            status = false;
        //        }
        //        CloseConnection(targetConnection);
        //    }

        //    return status;
        //}

        //private bool CorrectInsurersTable(/*SqlConnection targetConnection, SqlTransaction transaction*/)
        //{
        //    bool status = true;
        //    string INSURERS = "Insurers", exception = null, errorMsg;
        //    SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

        //    try
        //    {
        //        using (SqlCommand cmdTgt = new SqlCommand())
        //        {
        //            cmdTgt.CommandType = CommandType.Text;
        //            cmdTgt.Connection = targetConnection;
        //            //cmdTgt.Transaction = transaction;

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, INSURERS,
        //                @"set outer_code = null where rtrim(ltrim(outer_code)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, INSURERS,
        //                @"set path_name = null where rtrim(ltrim(path_name)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, INSURERS,
        //                @"set answer_path = null where rtrim(ltrim(answer_path)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, INSURERS,
        //                @"set ewave_code = null where rtrim(ltrim(ewave_code)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, INSURERS,
        //                @"set code_health_minister = null where rtrim(ltrim(code_health_minister)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, INSURERS,
        //                @"set insur_phone = null where rtrim(ltrim(insur_phone)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, INSURERS,
        //                @"set email = null where rtrim(ltrim(email)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, INSURERS,
        //                @"set card= null where rtrim(ltrim(card)) = ''");
        //            cmdTgt.ExecuteNonQuery();
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    catch (Exception ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    finally
        //    {
        //        if (!string.IsNullOrEmpty(exception))
        //        {
        //            errorMsg = DataLayer.GetErrorMessage("Update failed", "insurers", exception, "");
        //            MessageBox.Show(errorMsg, "TRANSFER ERROR");
        //            DataLayer.Update_Error_File(errorMsg);
        //            status = false;
        //        }
        //        CloseConnection(targetConnection);
        //    }

        //    return status;
        //}
        // end added on 08-09/07/2020 /////////////////////
        // added on 09/08/2020 : //////////////////////////
        //private bool CorrectTimeTable(/*SqlConnection targetConnection, SqlTransaction transaction*/)
        //{
        //    bool status = true;
        //    string TIMETABLE = "TimeTable", exception = null, errorMsg;
        //    SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

        //    try
        //    {
        //        using (SqlCommand cmdTgt = new SqlCommand())
        //        {
        //            cmdTgt.CommandType = CommandType.Text;
        //            cmdTgt.Connection = targetConnection;
        //            //cmdTgt.Transaction = transaction;

        //            //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, TIMETABLE,
        //            //    @"set lock_time = null where lock_time = '1900-01-01'");
        //            //cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, TIMETABLE,
        //                @"set cust_tor_num = null where cust_tor_num = 0");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, TIMETABLE,
        //                @"set parentdline = null where parentdline = 0");
        //            cmdTgt.ExecuteNonQuery();
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    catch (Exception ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    finally
        //    {
        //        if (!string.IsNullOrEmpty(exception))
        //        {
        //            errorMsg = DataLayer.GetErrorMessage("Update failed", "timetable", exception, "");
        //            MessageBox.Show(errorMsg, "TRANSFER ERROR");
        //            DataLayer.Update_Error_File(errorMsg);
        //            status = false;
        //        }
        //        CloseConnection(targetConnection);
        //    }

        //    return status;
        //}
        // end added on 09/08/2020 ////////////////////////
        // added on 28/12/2020 ////////////////////////////
        //private bool CorrectEmployeesTable()
        //{
        //    bool status = true;
        //    string EMPLOYEES = "Employees", exception = null, errorMsg;
        //    SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

        //    try
        //    {
        //        using (SqlCommand cmdTgt = new SqlCommand())
        //        {
        //            cmdTgt.CommandType = CommandType.Text;
        //            cmdTgt.Connection = targetConnection;
        //            //cmdTgt.Transaction = transaction;

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set p_o_b = null where p_o_b = 0");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set home = null where home = 0");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set phone_mobile = rtrim(ltrim(phone_mobile))");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set phone_mobile = null where rtrim(ltrim(phone_mobile)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set phone_home = rtrim(ltrim(phone_home))");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set phone_home = null where rtrim(ltrim(phone_home)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set phone_home = rtrim(ltrim(phone_beeper))");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set phone_home = null where rtrim(ltrim(phone_beeper)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set id_num = null where rtrim(ltrim(id_num)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set id_num = RIGHT('000000000' + id_num, 9) where id_num is not null and rtrim(ltrim(id_num)) != ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set email = null where rtrim(ltrim(email)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set street = null where rtrim(ltrim(street)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set sleFvel = 1 where slevel <= 0 OR slevel > 19");
        //            cmdTgt.ExecuteNonQuery();

        //            // added on 31/12/2020 : //////////////////////////////////////////////////////////////////////////
        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set d_password = null where rtrim(ltrim(d_password)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set payments = null where rtrim(ltrim(payments)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set sex = null where rtrim(ltrim(sex)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set remark = null where rtrim(ltrim(remark)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set subscriber_beeper = null where rtrim(ltrim(subscriber_beeper)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set licence = null where rtrim(ltrim(licence)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set specialty = null where rtrim(ltrim(specialty)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set description = null where rtrim(ltrim(description)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set degree = null where rtrim(ltrim(degree)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set dealer = null where rtrim(ltrim(dealer)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set master_licence = null where rtrim(ltrim(master_licence)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set azip = null where rtrim(ltrim(azip)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set men_acc_key = null where rtrim(ltrim(men_acc_key)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set fin_name = null where rtrim(ltrim(fin_name)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set fin_password = null where rtrim(ltrim(fin_password)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set interface_code = null where rtrim(ltrim(interface_code)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set fin_file = null where rtrim(ltrim(fin_file)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set interface_password = null where rtrim(ltrim(interface_password)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set eshbal_file = null where rtrim(ltrim(eshbal_file)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set eshbal_name = null where rtrim(ltrim(eshbal_name)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set eshbal_password = null where rtrim(ltrim(eshbal_password)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set ewave_code = null where rtrim(ltrim(ewave_code)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set pic_file_name = null where rtrim(ltrim(pic_file_name)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //                @"set hlicence = null where rtrim(ltrim(hlicence)) = ''");
        //            cmdTgt.ExecuteNonQuery();

        //            //cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, EMPLOYEES,
        //            //    @"");
        //            //cmdTgt.ExecuteNonQuery();
        //            // end added on 31/12/2020 ////////////////////////////////////////////////////////////////////////
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    catch (Exception ex)
        //    {
        //        exception = ex.Message;
        //    }
        //    finally
        //    {
        //        if (!string.IsNullOrEmpty(exception))
        //        {
        //            errorMsg = DataLayer.GetErrorMessage("Update failed", "employees", exception, "");
        //            MessageBox.Show(errorMsg, "TRANSFER ERROR");
        //            DataLayer.Update_Error_File(errorMsg);
        //            status = false;
        //        }
        //        CloseConnection(targetConnection);
        //    }

        //    return status;
        //}
        // end added on 28/12/2020 ////////////////////////

        internal protected bool IsCustomersSpecialFields(string targetTableName, string fieldName, string value, ref string validated)
        {
            bool ret = false;
            switch (targetTableName.ToLower())
            {
                case "customers":
                    switch (fieldName)
                    {
                        case "addphone":
                        case "fax":
                        case "homephone":
                        case "mobilephone":
                        case "workphone":
                            ret = true;
                            if (string.IsNullOrEmpty(value))
                            {
                                validated = null;
                                DataLayer.Update_Error_File(string.Format("Table \"{0}\": field {1} is not defined (empty)", targetTableName, fieldName));
                            }
                            else
                            {
                                if (!phoneAttribute.IsValid(value))
                                {
                                    validated = TranferPhonesEmails ? value : null;
                                    string error = string.Format(phoneAttribute.ErrorMessage, fieldName);
                                    DataLayer.Update_Error_File(string.Format("Table \"{0}\": {1}", targetTableName, error));
                                }
                                else
                                    validated = value;
                            }
                            break;
                        case "email":
                            if (string.IsNullOrEmpty(value))
                            {
                                validated = null;
                                DataLayer.Update_Error_File(string.Format("Table \"{0}\": field {1} is not defined (empty)", targetTableName, fieldName));
                            }
                            else
                            {
                                if (!emailAttribute.IsValid(value))
                                {
                                    validated = TranferPhonesEmails ? value : null;
                                    string error = string.Format(emailAttribute.ErrorMessage, fieldName);
                                    DataLayer.Update_Error_File(string.Format("Table \"{0}\": {1}", targetTableName, error));
                                }
                                else
                                    validated = value;
                            }
                            ret = true;
                            break;
                    }
                    break;
            }

            return ret;
        }

        private void cmbCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            //string test = ((ComboBox)sender).Text;
            //test = ((ComboBox)sender).SelectedItem.ToString();
            // added on 15/06/2020 : ////////////
            int index = ((ComboBox)sender).SelectedIndex;
            string Company = ((ComboBox)sender).Text;

            if (chkDefaultData.Checked)
            {
                //if (string.IsNullOrEmpty(txtTgtUserID.Text))
                txtTgtUserID.Text = DataLayer.SQLSRV_DB_USERID_DEFAULT[index];      // corrected on 15/06/2020

                //if (string.IsNullOrEmpty(txtTgtPassword.Text))
                txtTgtPassword.Text = DataLayer.SQLSRV_DB_PASSWD_DEFAULT[index];    // corrected on 15/06/2020

                //if (string.IsNullOrEmpty(txtSrcDataSource.Text))
                txtSrcDataSource.Text = DataLayer.SYBASE_DB_SOURCE_DEFAULT[index];  // corrected on 15/06/2020
                                                                                    //if (string.IsNullOrEmpty(txtTgtDataSource.Text))
                txtTgtDataSource.Text = DataLayer.SQLSRV_DB_SOURCE_DEFAULT[index];  // corrected on 15/06/2020

                //if (string.IsNullOrEmpty(txtTgtCatalog.Text))
                txtTgtCatalog.Text = DataLayer.SQLSRV_DB_CATALOG_DEFAULT[index];            // inserted on 01/03/2020; corrected on 15/06/2020

                //if (string.IsNullOrEmpty(txtSourceDirectory.Text))
                txtSourceDirectory.Text = DataLayer.DOCFILES_SOURCE_DIRECTORY[index];       // corrected on 15/06/2020

                // added on 24/01/2022 : ///////////////////////////////////////////
                //if (string.IsNullOrEmpty(txtExtSourceDirectory.Text))
                txtExtSourceDirectory.Text = DataLayer.DOCFILES_SOURCE_DIRECTORY[index];
                // end added on 24/01/2022 /////////////////////////////////////////

                //if (string.IsNullOrEmpty(txtDestinationDirectory.Text))
                txtDestinationDirectory.Text = DataLayer.DOCFILES_TARGET_DIRECTORY[index];  // corrected on 15/06/2020

                chkDefaultData.Text = "איפוס נתונים";
            }
            else
            {
                if (Company != CompanyPreset && !string.IsNullOrEmpty(CompanyPreset))
                {
                    if (!string.IsNullOrEmpty(txtTgtUserID.Text))
                        txtTgtUserID.Clear();

                    if (!string.IsNullOrEmpty(txtTgtPassword.Text))
                        txtTgtPassword.Clear();

                    if (!string.IsNullOrEmpty(txtSrcDataSource.Text))
                        txtSrcDataSource.Clear();
                    if (!string.IsNullOrEmpty(txtTgtDataSource.Text))
                        txtTgtDataSource.Clear();

                    if (!string.IsNullOrEmpty(txtTgtCatalog.Text))
                        txtTgtCatalog.Clear();

                    if (!string.IsNullOrEmpty(txtSourceDirectory.Text))
                        txtSourceDirectory.Clear();

                    // added on 24/01/2022 : //////////////////////////////////
                    if (!string.IsNullOrEmpty(txtExtSourceDirectory.Text))
                        txtExtSourceDirectory.Clear();
                    // end added on 24/01/2022 ////////////////////////////////

                    if (!string.IsNullOrEmpty(txtDestinationDirectory.Text))
                        txtDestinationDirectory.Clear();
                }
                //chkDefaultData.Text = "ברירת מחדל";
            }
        }

        private bool AddTemporaryIndex(/*SqlConnection targetConnection, SqlTransaction transaction,*/ string targetTableName, string fieldName)
        {
            bool status = true;
            string errorMsg, exception = null, innerException = null;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            using (SqlCommand cmdTgt = new SqlCommand())
            {

                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                cmdTgt.CommandText = string.Format(DataLayer.CREATE_TEMPORARY_INDEX, TgtIniCatalog, targetTableName, fieldName);
                //cmdTgt.Transaction  = transaction;

                try
                {
                    cmdTgt.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //transaction.Rollback();
                        //transaction.Dispose();
                        //CloseConnection(targetConnection);
                        status = false;
                    }
                    CloseConnection(targetConnection);
                }
            }

            return status;
        }

        // overloaded function added on 25/01/2022 : //////
        private bool AddTemporaryIndex(string targetTableName, string fieldName, string indexName)
        {
            bool status = true;
            string errorMsg, exception = null, innerException = null;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                cmdTgt.CommandText = string.Format(DataLayer.CREATE_TEMP_GENERIC_INDEX, targetTableName, TgtIniCatalog, targetTableName, fieldName);

                try
                {
                    cmdTgt.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    else
                    {
                        IndexNamesList.Add(targetTableName);
                    }
                    CloseConnection(targetConnection);
                }
            }

            return status;
        }
        // end overloaded function added on 25/01/2022 ////

        // overloaded function added on 06/08/2020
        private bool AddTemporaryIndex(SqlCommand cmdTgt, string targetTableName, string fieldName = OLD_CODE_COL)
        {
            bool status = true;
            string errorMsg, exception = null, innerException = null;
            // added on 06/09/2020 : //////////////////////
            ////if (targetTableName.ToLower() == "turnsurgs"    ||
            ////    targetTableName.ToLower() == "reasonvisits" ||
            ////    targetTableName.ToLower() == "targets"      ||
            ////    targetTableName.ToLower() == "arrivesources")
            ////    return status;
            // end added on 06/09/2020 ////////////////////

            cmdTgt.CommandText = string.Format(DataLayer.CREATE_TEMP_GENERIC_INDEX, targetTableName, TgtIniCatalog, targetTableName, fieldName);

            try
            {
                cmdTgt.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (InvalidCastException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (IndexOutOfRangeException ex)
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
                    errorMsg = errorMsg = string.Format("Failed to create index on table {0} field {1} : \n{2} {3}", targetTableName, fieldName, exception, innerException);
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
                else
                    IndexNamesList.Add(targetTableName);
            }

            return status;
        }

        private bool RemoveTemporaryIndex(/*SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            bool status = true;
            string errorMsg, exception = null, innerException = null;
            string tgtTableName = null;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                //cmdTgt.Transaction = transaction;

                try
                {
                    foreach (string item in IndexNamesList)
                    {
                        cmdTgt.CommandText = string.Format(DataLayer.DELETE_TEMP_GENERIC_INDEX, item, TgtIniCatalog, item);
                        tgtTableName = item;
                        cmdTgt.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = errorMsg = string.Format("Failed to drop index on table {0} : \n{1} {2}", tgtTableName, exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(targetConnection);
                }
            }

            return status;
        }

        // added on 07/10/2020 : ////////////////
        private bool CheckIndexExists(string targetTableName, string indexName = "ind")
        {
            bool status = false;
            string errorMsg, exception = null, innerException = null;
            string tgtTableName = null;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType  = CommandType.Text;
                cmdTgt.Connection   = targetConnection;
                cmdTgt.CommandText  = string.Format(DataLayer.CHECK_TEMP_GENERIC_INDEX, indexName, targetTableName);
                //cmdTgt.Transaction = transaction;

                try
                {
                    string count = cmdTgt.ExecuteScalar().ToString();
                    int idx_count = string.IsNullOrEmpty(count) ? 0 : int.Parse(count);
                    status = (idx_count > 0);
                }
                catch (SqlException ex)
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
                        errorMsg = errorMsg = string.Format("Failed to drop index on table {0} : \n{1} {2}", tgtTableName, exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(targetConnection);
                }
            }

            return status;
        }
        // end added on 07/10/2020 //////////////

        private void txtTgtCatalog_Leave(object sender, EventArgs e)
        {
            // added since 05/04/2020 : /////////
            if (!lblTgtCatalogError.Visible)
                OnInitDocDescCodeDropDownList();
            // end added on 05/04/2020 //////////
        }

        private void optTransferRecords_CheckedChanged(object sender, EventArgs e)
        {
            bool option = ((RadioButton)sender).Checked;
            // COMMENTED ON 12/09/2021 : //////////////////
            //lblDocDescriptCode.Enabled = !option;
            //cmbDocumentDescriptionCode.Enabled = !option;
            //chkTransferAnswer.Enabled = !option;
            //chkTransferAnswer.Checked = !option;
            //lblTgtDirectory.Enabled = !option;
            //txtDestinationDirectory.Enabled = !option;
            //lblSrcLibrary.Enabled = !option;
            //txtSourceDirectory.Enabled = !option;

            //txtDestinationDirectory.Text = (option) ? string.Empty : DocTargetDirectory;
            //txtSourceDirectory.Text = (option) ? string.Empty : DocSourceDirectory;
            // END COMMENTED ON 12/09/2021 ////////////////
            //cmbDocumentDescriptionCode.Text = string.Empty;
        }

        private void optTransferAllData_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void optTransferFiles_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkSplitLibrary_CheckedChanged(object sender, EventArgs e)
        {
            SplitLibrary = ((CheckBox)sender).Checked;
        }

        private void Dummy()
        {

        }

        private bool InitFormTypesMatchTable(string sourceTableName = "Forms", string targetTableName = "FormTypes", string primaryKey = "form_code")
        {
            bool status = true;
            string exception = null, innerException = null, errorMsg = null,
            fields = DataLayer.GetParametersSet(targetTableName);
            string[] fields_array = fields.Split(',');
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            int records = 0;
            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = string.Format(DataLayer.GENERIC_SOURCE_SELECTION, fields, sourceTableName, DataLayer.ORDER_BY, primaryKey);

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            while (reader.Read())
                            {
                                int form_code = Convert.ToInt32(reader[fields_array[0]]);
                                string form_name = reader[fields_array[1]].ToString().Trim().Replace(" - ", " ");
                                if (DataLayer.OldFormTypesCodes != null && !DataLayer.OldFormTypesCodes.ContainsKey(form_code))
                                    DataLayer.OldFormTypesCodes.Add(form_code, form_name);
                            }
                        }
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
                        errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to read data from table {0}", sourceTableName), exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            }
            if (!status)
                return status;

            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
            using (SqlCommand cmdTgt = new SqlCommand())
            {
                cmdTgt.CommandType = CommandType.Text;
                cmdTgt.Connection = targetConnection;
                if (cmdTgt.Connection == null || cmdTgt.Connection.State != ConnectionState.Open)
                    return false;
                cmdTgt.CommandText = string.Format(DataLayer.GENERIC_TARGET_SELECTION, fields, TgtIniCatalog, targetTableName, DataLayer.ORDER_BY, primaryKey);

                try
                {
                    using (SqlDataReader reader = cmdTgt.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            while (reader.Read())
                            {
                                int form_code = Convert.ToInt32(reader[fields_array[0]]);
                                string form_name = reader[fields_array[1]].ToString().Trim().Replace(" - ", " ");
                                if (DataLayer.NewFormTypesCodes != null && !DataLayer.NewFormTypesCodes.ContainsKey(form_name))
                                    DataLayer.NewFormTypesCodes.Add(form_name, form_code);
                            }
                        }
                    }
                }
                catch (SqlException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to read data from table {0}", targetTableName), exception, innerException);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(targetConnection);
                }
            }

            return status;
        }

        private int GetNewFormCodeByOldOne(int old_form_code)
        {
            int ret = 0, new_form_code = 0;
            string form_name = null;

            if (DataLayer.OldFormTypesCodes != null && DataLayer.OldFormTypesCodes.Count != 0 && DataLayer.OldFormTypesCodes.ContainsKey(old_form_code))
            {
                if (DataLayer.OldFormTypesCodes.TryGetValue(old_form_code, out form_name))
                {
                    if (!string.IsNullOrEmpty(form_name))
                    {
                        if (DataLayer.NewFormTypesCodes != null && DataLayer.NewFormTypesCodes.Count != 0 && DataLayer.NewFormTypesCodes.ContainsKey(form_name))
                        {
                            if (DataLayer.NewFormTypesCodes.TryGetValue(form_name, out new_form_code))
                            {
                                ret = new_form_code;
                            }
                        }
                    }
                }
            }

            return ret;
        }

        #region _ADDNEW_UPDATE_DELETE
        private void DataUpdate()
        {
            DoDataUpdate();
        }

        private bool DoDataUpdate()
        {
            // Open databases
            txtStatus.Text = "Establishing and opening connection to Databases...";
            emailAttribute = new EmailAddressAttribute();
            phoneAttribute = new PhoneAttribute();
            UpdateStatusMonitor();
            BusinessBranchRecords = 0;
            DocFileTransfer.ClearLogFiles();

            using (OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString))
            {
                txtSrcCatalog.Text = sourceConnection.DataSource;
                GetDebitsGlobalData(sourceConnection);
            }

            if (string.IsNullOrEmpty(TgtConnectionString))
                TgtConnectionString = GetTargetSqlConnectionString();

            OnSavePresets();
            CheckSaveDocumentFilesDirectories(); // added here on 10/07/2022
            UpdateStatusMonitor();

            CheckColumnExsistance("Debits", "acc_prime");

            IndexNamesList = new List<string>();
            #region _DELREASONS_TABLE_CHECK
            if (!CheckDelReasonsTable())
            {
                string errorMsg = string.Format(DataLayer.TABLE_CHECK_UPDATE_ERROR_MESSAGE, "delreason");
                MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                DataLayer.Update_Error_File(errorMsg);
            }
            #endregion _DELREASONS_TABLE_CHECK

            if (!TablesStatus.Cities_Updated)
            {
                if (UpdateCitiesRecordset())
                    TablesStatus.Cities_Updated = true;
            }

            if (!TablesStatus.FormTypes_Copied)
            {
                if (InitFormTypesMatchTable())
                    TablesStatus.FormTypes_Copied = true;
            }

            if (AddNewUpdateDelete) // condition added on 03/01/2022
                InitLastIndexDataList();

            // ADDED FOR TEST ONLY !!!
            //ProcessTimetabRemTable();
            // END ADDED FOR TEST ONLY

            if (optTransferAllData.Checked || optTransferRecords.Checked)
            {
                // -- CUSTOMERS TABLES BLOCK PROCESSING -- //
                #region _CUSTOMERS_TABLES_BLOCK_ADDNEWUPDATEDELETE
                if (!TablesStatus.Insurers_Copied)
                {
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Insurers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();
                    DataLayer.SetTime("Insurers");

                    if (ProcessInsurersTable())
                        TablesStatus.Insurers_Copied = true;
                    DataLayer.SetTime("Insurers", 1);
                }

                if (!TablesStatus.InsurerDistricts_Copied)
                {
                    DataLayer.SetTime("InsurerDistricts");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "InsurerDistricts", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessDistrictsTable())
                        TablesStatus.InsurerDistricts_Copied = true;
                    DataLayer.SetTime("InsurerDistricts", 1);
                }

                if (!TablesStatus.InsurerBranches_Copied)
                {
                    DataLayer.SetTime("InsurerBranches");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "InsurerBranches", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessBranchesTable())
                        TablesStatus.InsurerBranches_Copied = true;
                    DataLayer.SetTime("InsurerBranches", 1);
                }

                if (!TablesStatus.Statuses_Copied)
                {
                    DataLayer.SetTime("Statuses");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Statuses", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessStatusesTable())
                        TablesStatus.Statuses_Copied = true;
                    DataLayer.SetTime("Statuses", 1);
                }

                if (!TablesStatus.Employees_Copied)
                {
                    DataLayer.SetTime("Employees");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Employees", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessEmployeesTable())
                        TablesStatus.Employees_Copied = true;
                    DataLayer.SetTime("Employees", 1);
                }

                if (!TablesStatus.EmployeesOccupation_Copied)
                {
                    DataLayer.SetTime("Occupation_of_employees");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Occupation_of_employees", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessEmployeesOccupationTable(/*sourceConnection, targetConnection, transaction*/))
                        TablesStatus.EmployeesOccupation_Copied = true;
                    DataLayer.SetTime("Occupation_of_employees", 1);
                }
                // end added on 16/12/2019

                if (!TablesStatus.Customers_Copied)
                {
                    DataLayer.SetTime("Customers");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Customers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessCustomersTable())
                        TablesStatus.Customers_Copied = true;
                    DataLayer.SetTime("Customers", 1);
                }

                // added on 14/06/2021 : //////////////////
                if (!TablesStatus.MedicalSheets_Copied)
                {
                    DataLayer.SetTime("MedicalSheets");
                    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "MedicalSheets", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessMedicalSheetsTable())
                        TablesStatus.MedicalSheets_Copied = true;
                    DataLayer.SetTime("MedicalSheets", 1);
                }
                // end added on 14/06/2021 ////////////////

                // added on 26/05/2021 : ////////
                if (!TablesStatus.SecurityQuestions_Copied)
                {
                    DataLayer.SetTime("SecurityQuestions");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "SecurityQuestions", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessSecurityQuestionsTable())
                        TablesStatus.SecurityQuestions_Copied = true;
                    DataLayer.SetTime("SecurityQuestions", 1);
                }

                if (!TablesStatus.CustSecurityAnswers_Copied)
                {
                    DataLayer.SetTime("CustSecurityAnswers");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "CustSecurityAnswers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessCustSecurityAnswersTable())
                        TablesStatus.CustSecurityAnswers_Copied = true;
                    DataLayer.SetTime("CustSecurityAnswers", 1);
                }
                // end added on 26/01/2021 ////// 
                #endregion _CUSTOMERS_TABLES_BLOCK_ADDNEWUPDATEDELETE

                // -- DIARYS TABLES BLOCK COPYING --//
                #region _DIARYS_TABLES_BLOCK_ADDNEWUPDATEDELETE
                //if (!TablesStatus.FormTypes_Copied) // optional
                //{
                //    DataLayer.SetTime("FormTypes");
                //    txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, "FormTypes", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CopyFormTypesTable(sourceConnection, targetConnection, transaction))
                //        TablesStatus.FormTypes_Copied = true;
                //    DataLayer.SetTime("FormTypes", 1);
                //}

                if (!TablesStatus.Departments_Copied)
                {
                    DataLayer.SetTime("Departments");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Departments", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessDepartmentsTable())
                        TablesStatus.Departments_Copied = true;
                    DataLayer.SetTime("Departments", 1);
                }

                if (!TablesStatus.Specializations_Copied)
                {
                    DataLayer.SetTime("Specializations");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Specializations", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessSpecializationsTable())
                        TablesStatus.Specializations_Copied = true;
                    DataLayer.SetTime("Specializations", 1);
                }

                if (!TablesStatus.Rooms_Copied)
                {
                    DataLayer.SetTime("Rooms");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Rooms", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessRoomsTable())
                        TablesStatus.Rooms_Copied = true;
                    DataLayer.SetTime("Rooms", 1);
                }

                if (!TablesStatus.Diarys_Copied)
                {
                    DataLayer.SetTime("Diarys");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Diarys", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessDiarysTable())
                        TablesStatus.Diarys_Copied = true;
                    DataLayer.SetTime("Diarys", 1);
                }
                #endregion _DIARYS_TABLES_BLOCK_ADDNEWUPDATEDELETE

                // -- VISITS TABLES BLOCK PROCESSING -- //
                #region _VISITS_AUXILIARY_TABLES_BLOCK_ADDNEWUPDATEDELETE
                if (!TablesStatus.Clinics_Copied)
                {
                    DataLayer.SetTime("Clinics");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Clinics", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessClinicsTable())
                        TablesStatus.Clinics_Copied = true;
                    DataLayer.SetTime("Clinics", 1);
                }

                if (!TablesStatus.TurnSurgs_Copied)
                {
                    DataLayer.SetTime("TurnSurgs");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "TurnSurgs", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessTurnSurgsTable())
                        TablesStatus.TurnSurgs_Copied = true;
                    DataLayer.SetTime("TurnSurgs", 1);
                }

                if (!TablesStatus.ReasonVisits_Copied)
                {
                    DataLayer.SetTime("ReasonVisits");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "ReasonVisits", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessReasonVisitsTable())
                        TablesStatus.ReasonVisits_Copied = true;
                    DataLayer.SetTime("ReasonVisits", 1);
                }

                if (!TablesStatus.ArriveSources_Copied)
                {
                    DataLayer.SetTime("ArriveSources");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "ArriveSources", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessArriveSourcesTable())
                        TablesStatus.ArriveSources_Copied = true;
                    DataLayer.SetTime("ArriveSources", 1);
                }

                if (!TablesStatus.Targets_Copied)
                {
                    DataLayer.SetTime("Targets");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Targets", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessTargetsTable())
                        TablesStatus.Targets_Copied = true;
                    DataLayer.SetTime("Targets", 1);
                }

                if (!TablesStatus.CustVerification_Copied)
                {
                    DataLayer.SetTime("CustVerifications");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "CustVerifications", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessCustVerificationsTable())
                        TablesStatus.CustVerification_Copied = true;
                    DataLayer.SetTime("CustVerifications", 1);
                }
                #endregion _VISITS_AUXILIARY_TABLES_BLOCK_ADDNEWUPDATEDELETE

                #region _DEBITS_AUXILIARY_TABLES_BLOCK_ADDNEWUPDATEDELETE
                if (!TablesStatus.CommonTables_Copied)
                {
                    DataLayer.SetTime("CommonSimpleTables");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "CommonSimpleTables", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessCommonSimpleTablesTable())
                        TablesStatus.CommonTables_Copied = true;
                    DataLayer.SetTime("CommonSimpleTables", 1);
                }

                if (!TablesStatus.Scopes_Copied)
                {
                    DataLayer.SetTime("Scopes");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Scopes", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessScopesTable())
                        TablesStatus.Scopes_Copied = true;
                    DataLayer.SetTime("Scopes", 1);
                }

                if (!TablesStatus.Groups_Copied)
                {
                    DataLayer.SetTime("Groups");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Groups", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessGroupsTable())
                        TablesStatus.Groups_Copied = true;
                    DataLayer.SetTime("Groups", 1);
                }

                if (!TablesStatus.Opers_Copied)
                {
                    DataLayer.SetTime("Opers");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Opers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessOpersTable())
                        TablesStatus.Opers_Copied = true;
                    DataLayer.SetTime("Opers", 1);
                }

                if (!TablesStatus.PriceGroups_Copied)
                {
                    DataLayer.SetTime("PriceGroups");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "PriceGroups", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessPriceGroupsTable())
                        TablesStatus.PriceGroups_Copied = true;
                    DataLayer.SetTime("PriceGroups", 1);
                }
                #endregion _DEBITS_AUXILIARY_TABLES_BLOCK_ADDNEWUPDATEDELETE

                #region _VISITS_AND_DEBITS_TABLES_BLOCK_ADDNEWUPDATEDELETE
                if (!TablesStatus.BusinessBranchGroupes_Copied)
                {
                    DataLayer.SetTime("BusinessBranchGroups");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "BusinessBranchGroups", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessBusinessBranchGroupesTable())
                        TablesStatus.BusinessBranchGroupes_Copied = true;
                    DataLayer.SetTime("BusinessBranchGroups", 1);
                }
                if (!TablesStatus.BusinessBranches_Copied)
                {
                    DataLayer.SetTime("BusinessBranches");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "BusinessBranches", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessBusinessBranchesTable())
                        TablesStatus.BusinessBranches_Copied = true;
                    DataLayer.SetTime("BusinessBranches", 1);
                }

                // ADDED ON 28/01/2021 : ////////
                if (!TablesStatus.DefaultDistrictForBusinessBranches_Copied)
                {
                    DataLayer.SetTime("DefaultDistrictForBusinessBranches");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "DefaultDistrictForBusinessBranches", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessDefaultDistrictForBusinessBranches())
                        TablesStatus.DefaultDistrictForBusinessBranches_Copied = true;
                    DataLayer.SetTime("DefaultDistrictForBusinessBranches", 1);
                }
                // END ADDED ON 28/01/2021 //////

                if (!TablesStatus.Visits_Copied)
                {
                    DataLayer.SetTime("Visits");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Visits", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessVisitsTable())
                        TablesStatus.Visits_Copied = true;
                    DataLayer.SetTime("Visits", 1);
                }

                if (!TablesStatus.Debits_Copied)
                {
                    DataLayer.SetTime("Debits");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Debits", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    long last_index = 0;
                    if (ProcessDebitsTable(ref last_index))
                        TablesStatus.Debits_Copied = true;
                    if (DataLayer.DebitCodes.Count > 0)
                    {
                        UpdateVisitsTable();
                        PostUpdateVisitsTable(); // function added on 30/08/2022
                        UpdateDebitsTable(last_index);
                    }
                    DataLayer.SetTime("Debits", 1);
                }
                #endregion _VISITS_AND_DEBITS_TABLES_BLOCK_ADDNEWUPDATEDELETE

                #region _TIMETABLE_TABLES_BLOCK_ADDNEWUPDATEDELETE
                if (!TablesStatus.Timetable_Copied)
                {
                    DataLayer.SetTime("TimeTable");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "TimeTable", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessTimetableTable())
                        TablesStatus.Timetable_Copied = true;
                    DataLayer.SetTime("TimeTable", 1);
                }

                if (!TablesStatus.TimetabRem_Copied)
                {
                    DataLayer.SetTime("TimeTabRems");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "TimeTabRems", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessTimetabRemTable())
                        TablesStatus.TimetabRem_Copied = true;
                    DataLayer.SetTime("TimeTabRems", 1);
                }

                if (!TablesStatus.DelReasons_Copied)
                {
                    DataLayer.SetTime("DelReasons");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "DelReasons", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessDelReasonsTable())
                        TablesStatus.DelReasons_Copied = true;
                    DataLayer.SetTime("DelReasons", 1);
                }

                if (!TablesStatus.DelAppointments_Copied)
                {
                    DataLayer.SetTime("DelAppointments");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "DelAppointments", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessDelAppointmentsTable())
                        TablesStatus.DelAppointments_Copied = true;
                    DataLayer.SetTime("DelAppointments", 1);
                }
                #endregion _TIMETABLE_TABLES_BLOCK_ADDNEWUPDATEDELETE

                #region _PRICELIST_TABLES_BLOCK_ADDNEWUPDATEDELETE
                if (!TablesStatus.MainPriceList_Copied)
                {
                    DataLayer.SetTime("MainPriceLists");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "MainPriceLists", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessMainPriceListsTable())
                        TablesStatus.MainPriceList_Copied = true;
                    DataLayer.SetTime("MainPriceLists", 1);
                }

                if (!TablesStatus.FreeOpers_Copied)
                {
                    DataLayer.SetTime("FreeOpers");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "FreeOpers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessFreeOpersTable())
                        TablesStatus.FreeOpers_Copied = true;
                    DataLayer.SetTime("FreeOpers", 1);
                }

                if (!TablesStatus.SelfPaymentForDebit_Copied)
                {
                    DataLayer.SetTime("SelfPaymentsForDebit");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "SelfPaymentsForDebit", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessSelfPaymentForDebitTable())
                        TablesStatus.SelfPaymentForDebit_Copied = true;
                    DataLayer.SetTime("SelfPaymentsForDebit", 1);
                }

                if (!TablesStatus.ConvCodes_Copied)
                {
                    DataLayer.SetTime("ConvCodes");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "ConvCodes", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessConvCodesTable())
                        TablesStatus.ConvCodes_Copied = true;
                    DataLayer.SetTime("ConvCodes", 1);
                }
                #endregion _PRICELIST_TABLES_BLOCK_ADDNEWUPDATEDELETE

                #region _ADDITIONAL_TABLES_BLOCK_ADDNEWUPDATEDELETE
                // added on 21/01/2021 : ////////
                if (!TablesStatus.SurgPay_Copied)
                {
                    DataLayer.SetTime("SurgPay");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "SurgPay", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessSurgPayTable())
                        TablesStatus.SurgPay_Copied = true;
                    DataLayer.SetTime("SurgPay", 1);
                }

                if (!TablesStatus.QuantitiesPriceList_Copied)
                {
                    DataLayer.SetTime("QuantitiesPriceList");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "QuantitiesPriceList", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessQuantitiesPriceListTable())
                        TablesStatus.QuantitiesPriceList_Copied = true;
                    DataLayer.SetTime("QuantitiesPriceList", 1);
                }
                // end added on 21/06/2021 //////

                // added on 24/06/2021 : ////////
                if (!TablesStatus.Cpt4Codes_Copied)
                {
                    DataLayer.SetTime("Cpt4Codes");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "Cpt4Codes", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessCpt4CodesTable(/*sourceConnection, targetConnection, transaction*/))
                        TablesStatus.Cpt4Codes_Copied = true;
                    DataLayer.SetTime("Cpt4Codes", 1);
                }

                if (!TablesStatus.TableItems_Copied)
                {
                    DataLayer.SetTime("TableItems");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "TableItems", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessTableItemsTable(/*sourceConnection, targetConnection, transaction*/))
                        TablesStatus.TableItems_Copied = true;
                    DataLayer.SetTime("TableItems", 1);
                }
                // end added on 24/06/2021 //////
                if (!TablesStatus.EmployeeOpers_Copied)
                {
                    DataLayer.SetTime("EmployeeOpers");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "EmployeeOpers", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (AppendToEmployeeOpersTable(/*sourceConnection, targetConnection, transaction*/))
                        TablesStatus.EmployeeOpers_Copied = true;
                    DataLayer.SetTime("EmployeeOpers", 1);
                }
                // added on 22/09/2021 : ////////

                // end added on 22/09/2021 //////
                // added on 13/04/2022 : ////////
                if (!TablesStatus.DiaryRemarks_Copied)
                {
                    DataLayer.SetTime("DiaryRemarks");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "DiaryRemarks_Copied", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (AppendToDiaryRemarks())
                        TablesStatus.DiaryRemarks_Copied = true;
                    DataLayer.SetTime("DiaryRemarks", 1);
                }

                if (!TablesStatus.ManageLineRems_Copied)
                {
                    DataLayer.SetTime("ManageLineRems");
                    txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, "ManageLineRems", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessManageLineRems())
                        TablesStatus.ManageLineRems_Copied = true;
                    DataLayer.SetTime("ManageLineRems", 1);
                }
                // end added on 13/04/2022 //////
                #endregion _ADDITIONAL_TABLES_BLOCK_ADDNEWUPDATEDELETE

                #region _MAIN_TABLES_CORRECTION_BLOCK
                // CUSTOMERS AND VISITS TABLES RE-UPDATE PART: //////////////////
                //if (!TablesStatus.CustomersTable_Corrected)
                //{
                //    DataLayer.SetTime("Customers", 2);
                //    txtStatus.Text = string.Format("Re-updating table \"{0}\" data ... {1} {2} {3}", "Customers", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectCustomersTable())
                //        TablesStatus.CustomersTable_Corrected = true;
                //    DataLayer.SetTime("Customers", 3);
                //}

                if (!TablesStatus.VisitsTable_Corrected)
                {
                    DataLayer.SetTime("Visits", 2);
                    txtStatus.Text = string.Format("Re-updating table \"{0}\" data ... {1} {2} {3}", "Visits", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (CorrectVisitsTable())
                        TablesStatus.VisitsTable_Corrected = true;
                    DataLayer.SetTime("Visits", 3);
                }

                //if (!TablesStatus.BusinessBranches_Corrected) // condition commented on 09/08/2021
                //{
                //    DataLayer.SetTime("BusinessBranches", 2);
                //    txtStatus.Text = string.Format("Re-updating table \"{0}\" data ... {1} {2} {3}", "BusinessBranches", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectBusinessBranchesTable())
                //        TablesStatus.BusinessBranches_Corrected = true;
                //    DataLayer.SetTime("BusinessBranches", 3);
                //}

                //if (!TablesStatus.Diarys_Corrected)
                //{
                //    DataLayer.SetTime("Diarys", 2);
                //    txtStatus.Text = string.Format("Re-updating table \"{0}\" data ... {1} {2} {3}", "Diarys", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectDiarysTable())
                //        TablesStatus.Diarys_Corrected = true;
                //    DataLayer.SetTime("Diarys", 3);
                //}

                //if (!TablesStatus.Insurers_Corrected)
                //{
                //    DataLayer.SetTime("Diarys", 2);
                //    txtStatus.Text = string.Format("Re-updating table \"{0}\" data ... {1} {2} {3}", "Insurers", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectInsurersTable())
                //        TablesStatus.Insurers_Corrected = true;
                //    DataLayer.SetTime("Insurers", 3);
                //}

                //if (!TablesStatus.TimeTable_Corrected)
                //{
                //    DataLayer.SetTime("TimeTable", 2);
                //    txtStatus.Text = string.Format("Re-updating table \"{0}\" data ... {1} {2} {3}", "TimeTable", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectTimeTable())
                //        TablesStatus.TimeTable_Corrected = true;
                //    DataLayer.SetTime("TimeTable", 3);
                //}

                //if (!TablesStatus.Employees_Corrected)
                //{
                //    DataLayer.SetTime("Employees", 2);
                //    txtStatus.Text = string.Format("Updating table \"{0}\" data ... {1} {2} {3}", "Employees", string.Empty, string.Empty, string.Empty);
                //    UpdateStatusMonitor();

                //    if (CorrectEmployeesTable())
                //        TablesStatus.Employees_Corrected = true;
                //    DataLayer.SetTime("Employees", 3);
                //}
                #endregion _MAIN_TABLES_CORRECTION_BLOCK
            }

            if (optTransferAllData.Checked || optTransferFiles.Checked)
            {
                #region _DOCUMENTS_STORES_TABLE_BLOCK_ADDNEWUPDATEDELETE

                if (!TablesStatus.DocumentsStores_Copied)
                {
                    DataLayer.SetTime("DocumentsStatus");
                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "DocumentsStatus", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessDocumentsStoresTable())
                        TablesStatus.DocumentsStores_Copied = true;
                    DataLayer.SetTime("DocumentsStatus", 1);
                }

                // ADDED ON 12/09/2021 : /////////////
                bool exist = false;
                if (CheckFileTransferTemporaryTable(ref exist) && !exist)
                    CreateFileTranserTemporaryTable();
                // END ADDED ON 121/09/2021 //////////

                if (!TablesStatus.Doc_ReferObl_Copied)
                {
                    DataLayer.SetTime("ReferenceStatus");
                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "ReferenceStatus", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessReferenceOrObligation())
                        TablesStatus.Doc_ReferObl_Copied = true;
                    DataLayer.SetTime("ReferenceStatus", 1);
                }

                if (!TablesStatus.Doc_ScanPict_Copied)
                {
                    DataLayer.SetTime("ScanPictureStatus");
                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "ScanPictureStatus", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();

                    if (ProcessScannedDocOrPicture("scan_form") &&
                        ProcessScannedDocOrPicture("picture_form", "P"))
                        TablesStatus.Doc_ScanPict_Copied = true;
                    DataLayer.SetTime("ScanPictureStatus", 1);
                }

                // added on 06/04/2021 : /////////////
                if (!TablesStatus.Employees_Pictures_Copied)
                {
                    DataLayer.SetTime("EmployeePictureStatus");
                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "EmployeePictureStatus", string.Empty, string.Empty, string.Empty);
                    UpdateStatusMonitor();
                    if (ProcessEmployeesPictures())
                        TablesStatus.Employees_Pictures_Copied = true;
                    DataLayer.SetTime("EmployeePictureStatus", 1);
                }
                // end added on 06/04/2021 ///////////
                #endregion _DOCUMENT_STORES_TABLE_BLOCK_ADDNEWUPDATEDELETE
            }

            if (IndexNamesList != null && IndexNamesList.Count > 0)
                RemoveTemporaryIndex();

            // added here on 03/01/2022 : ///////
            if (AddNewUpdateDelete)
                UpdateLastIndicesTable();
            // end added on 03/01/2022 //////////

            DataLayer.MarkTransferProcessFinish();  // WRITING LOG FILE THAT MARKS THE FINISH OF TRANSFERING PROCESS
            txtStatus.Text = DataLayer.PROCESS_FINISHED_MESSAGE;
            UpdateStatusMonitor();  // added on 04/01/2022

            return true;
        }

        private bool InitLastIndexDataList()
        {
            bool status = true;
            int records = 0;
            string exception = null, innerException = null, errorMsg;
            LastIndexDataList = new Dictionary<string, LastIndexData>();

            using (OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString))
            {
                using (OdbcCommand cmdSrc = new OdbcCommand())
                {
                    cmdSrc.CommandType = CommandType.Text;
                    cmdSrc.Connection = sourceConnection;
                    cmdSrc.CommandText = DataLayer.NEWRECORDS_TOTAL_SELECT_QUERY;
                    try
                    {
                        using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                        {
                            if (reader.HasRows && !reader.IsClosed)
                            {
                                records = reader.RecordsAffected;
                                while (reader.Read())
                                {
                                    string table_name = reader["table_name"].ToString();
                                    if (!LastIndexDataList.ContainsKey(table_name))
                                    {
                                        LastIndexData lastIndexData = new LastIndexData(
                                            reader["pk_field_name"].ToString(),
                                            long.Parse(reader["last_index"].ToString()),
                                            DateTime.Parse(reader["date_time"].ToString()));
                                        LastIndexDataList.Add(table_name, lastIndexData);
                                    }
                                }
                            }
                        }
                    }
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
                    catch (InvalidCastException ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (Win32Exception ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (IndexOutOfRangeException ex)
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
                            errorMsg = string.Format("Failed to extract data from auxiliar table of last codes:\n{0} {1}", exception, innerException);
                            MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                            DataLayer.Update_Error_File(errorMsg);
                            status = false;
                            CloseConnection(sourceConnection);
                        }
                    }
                }
            }

            return status;
        }

        // function added on 03/01/2022 : ////////////
        private bool UpdateLastIndicesTable()
        {
            bool status = true;
            if (LastIndexDataList == null || LastIndexDataList.Count <= 0)
            {
                return status;
            }

            //LastIndexData lastIndexData;
            foreach (KeyValuePair<string, LastIndexData> entry in LastIndexDataList)
            {
                string tableName    = entry.Key;
                string pKeyName     = entry.Value.pk_field_name;
                DateTime lastDate   = entry.Value.date_time;
                long lastIndex      = GetLastIndex(tableName, pKeyName, lastDate);
                if (lastIndex > entry.Value.last_index)
                {
                    UpdateLastIndicesTable(lastIndex, tableName, pKeyName);
                }
            }

            txtStatus.Text = string.Format("Finished to update last indices in the auxiliar table '{0}'", "auxtab_last_indices");
            UpdateStatusMonitor();

            return status;
        }

        private bool UpdateLastIndicesTable(long last_index, string table_name, string pk_field_name, string aux_table_name = "auxtab_last_indices", string last_index_field_name = "last_index")
        {
            bool status = true;
            string exception = null, innerException = null, errorMsg;

            try
            {
                using (OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        if (!IsAuthenticated)
                        {
                            if (!Authentication(conn))
                            {
                                CloseConnection(conn);
                                return false;
                            }
                        }

                        using (OdbcCommand cmd = new OdbcCommand())
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection  = conn;
                            cmd.CommandText = string.Format(DataLayer.UPDATE_LAST_INDEX_QUERY,
                                aux_table_name, last_index_field_name, last_index_field_name, "date_time");

                            if (cmd.Parameters.Count > 0)
                                cmd.Parameters.Clear();

                            cmd.Parameters.AddWithValue(last_index_field_name, last_index as object);
                            cmd.Parameters.AddWithValue("table_name", table_name as object);
                            cmd.Parameters.AddWithValue("pk_field_name", pk_field_name as object);

                            if (cmd.ExecuteNonQuery() >= 0)
                            {
                                txtStatus.Text = string.Format("Updating last index '{0}' for table '{1}' in '{2}'", pk_field_name, table_name, aux_table_name);
                                UpdateStatusMonitor();
                            }
                            CloseConnection(conn);
                        }
                    }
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to update last index '{0}' for table '{1}' in '{2}'", pk_field_name, table_name, aux_table_name),
                        exception, innerException);
                    MessageBox.Show(errorMsg, "SOURCE DATABASE UPDATE ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }

        // overloaded function added : ///////////////
        private long GetLastIndex(string tableName, string pKeyName, DateTime lastDate)
        {
            long last_index = 0;
            string exception = null, innerException = null, errorMsg;
            object obj_last_index;
            try
            {
                using (OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        using (OdbcCommand cmd = new OdbcCommand())
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection = conn;

                            // GET MAXIMAL (LAST) INDEX:
                            cmd.CommandText = string.Format(DataLayer.SELECT_LAST_INDEX_QUERY, pKeyName, tableName);

                            //last_index = int.Parse(cmd.ExecuteScalar().ToString());
                            obj_last_index = cmd.ExecuteScalar();
                            if (obj_last_index != null && obj_last_index != DBNull.Value)
                                last_index = int.Parse(cmd.ExecuteScalar().ToString());
                        }
                        CloseConnection(conn);
                    }
                }
            }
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to extract last index {0} for table '{1}' ",
                       pKeyName, tableName), exception, innerException);
                    MessageBox.Show(errorMsg, "Last index definition");
                    DataLayer.Update_Error_File(errorMsg);
                    last_index = 0;
                }
            }

            return last_index;
        }
        // end overloaded function added /////////////
        // end function added on 03/01/2022 : ////////

        #region _BLOCK_OF_CUSTOMERS_TABLES_PROCESSING
        private bool ProcessInsurersTable(/*OdbcConnection sourceConnection, SqlConnection targetConnection, SqlTransaction transaction*/)
        {
            bool status = true;
            string sourceTableName  = "Tinsur";
            string targetTableName  = "Insurers";
            string primaryKeyName   = "insur_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, "default_district_code");

                    // COMMENTED ON 10/07/2022 : ////////////////
                    //srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                    //    sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    //status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, "default_district_code");

                    //srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    //status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                    // END COMMENTED ON 10/07/2022 //////////////
                }
            }
            // return Copy_Table(sourceTableName, targetTableName, primaryKeyName, "default_district_code");
            return status;
        }

        private bool ProcessDistrictsTable()
        {
            bool status = true;
            string sourceTableName = "tdistrict";
            string targetTableName = "InsurerDistricts";
            string primaryKeyName = "district_code";
            string foreignKeyName = "insur_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    /*
                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);
                    */ 
                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }
            //return Copy_Table(sourceTableName, targetTableName, primaryKeyName, foreignKeyName);

            return status;
        }

        private bool ProcessBranchesTable()
        {
            bool status = true;
            string sourceTableName  = "tbranch";
            string targetTableName  = "InsurerBranches";
            string primaryKeyName   = "branch_code";
            string foreignKeyName1  = "district_code";
            string foreignKeyName2  = "city_code";   // added on 09/06/2021
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName1, foreignKeyName2);

                    /*
                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName1, foreignKeyName2);
                    */
                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName1/*, foreignKeyname2*/);
            return status;
        }

        private bool ProcessStatusesTable()
        {
            bool status = true;
            string sourceTableName = "t_status";
            string targetTableName = "Statuses";
            string primaryKeyName = "status_code";
            string srcCommandText;
            LastIndexData lastIndexData;
            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);


                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessEmployeesTable()
        {
            bool status = true;
            string sourceTableName  = "demographic";
            string targetTableName  = "Employees";
            string primaryKeyName   = "code";
            string foreignKeyName   = "city_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessEmployeesOccupationTable()
        {
            bool status = true;
            string sourceTableName  = "functions_of_employees";
            string targetTableName  = "Occupation_of_employees";
            string primaryKeyName   = "";
            string foreignKeyName   = "demographic_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey("demographic") &&
                LastIndexDataList.TryGetValue("demographic", out lastIndexData))
            {
                if (lastIndexData.pk_field_name == "code")
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, foreignKeyName, lastIndexData.last_index, foreignKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);
                }
            }

            //return Copy_Table(sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
            return status;
        }

        private bool ProcessCustomersTable()
        {
            bool status = true;
            string sourceTableName  = "cust";
            string targetTableName  = "Customers";
            string primaryKeyName   = "cust_num";
            string srcCommandText;
            LastIndexData lastIndexData;
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_CHECKUP_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);   // ADDED FOR TEST PURPOSES ONLY!!!

            List<string> foreignKeys = new List<string>() {
                                "branch_code",
                                "insur_code",
                                "district_code",
                                "status_code",
                                "adviser_code",
                                "city_code" // added on 09/06/2021
                            };

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }
            //return Copy_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
            return status;
        }

        private bool ProcessMedicalSheetsTable()
        {
            bool status = true;
            string sourceTableName  = "cust_sheet";
            string targetTableName  = "MedicalSheets";
            string primaryKeyName   = "unique_line";
            string foreignKeyName   = "cust_num";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = CopyMedicalSheetsTable(sourceTableName, targetTableName, "", foreignKeyName, srcCommandText);
                }
            }

            return status;
        }

        private bool ProcessSecurityQuestionsTable()
        {
            bool status = true;
            string errorMsg, exception = null, sourceTableName = "t_security_questions", 
                targetTableName = "SecurityQuestions",
                values = DataLayer.GetParametersSet(targetTableName);

            string fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');

            int rows = 0, records = 0;
            uint Qty = 0;

            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType  = CommandType.Text;
                cmdSrc.Connection   = sourceConnection;
                cmdSrc.CommandText  = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, fields, sourceTableName, DataLayer.ORDER_BY, fields_array[0]);

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType  = CommandType.Text;
                                cmdTgt.Connection   = targetConnection;
                                cmdTgt.CommandText  = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {

                                    if (IsPrimaryKeyDuplication(txtTgtCatalog.Text, targetTableName, fields_array[0], reader[fields_array[0]].ToString()))
                                        continue;

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        var param = reader[fields_array[index]];
                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                    } // end for


                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        Qty++;
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, targetTableName, rows, "rows", "");
                                            UpdateStatusMonitor();
                                        }
                                    }
                                }   // end loop by reader.Read()
                            }
                            CloseConnection(targetConnection);
                        } // end condition block if reader.HasRows()
                        reader.Close();
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                }
                catch (IndexOutOfRangeException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, "", rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);

            return status;
        }

        private bool ProcessCustSecurityAnswersTable()
        {
            bool status = true;
            string sourceTableName  = "cust_security_answers";
            string targetTableName  = "CustSecurityAnswers";
            string primaryKeyName   = "";
            string foreignKeyName   = "cust_num";
            string linkedTableName  = "cust";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(linkedTableName) &&
                LastIndexDataList.TryGetValue(linkedTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, foreignKeyName, lastIndexData.last_index, foreignKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);
                }
            }

            return status;
        }

        #endregion _BLOCK_OF_CUSTOMERS_TABLES_PROCESSING

        #region _BLOCK_OF_DIARYS_TABLES_PROCESSING
        private bool ProcessDepartmentsTable()
        {
            bool status = true;
            string sourceTableName  = "departments";
            string targetTableName  = "Departments";
            string primaryKeyName   = "dep_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }
            
            //return Copy_Table(sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessSpecializationsTable()
        {
            bool status = true;
            string sourceTableName  = "specialization";
            string targetTableName  = "Specializations";
            string primaryKeyName   = "speccode";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessRoomsTable()
        {
            bool status = true;
            string sourceTableName  = "rooms";
            string targetTableName  = "Rooms";
            string primaryKeyName   = "roomcode";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);


                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessDiarysTable()
        {
            bool status = true;
            string sourceTableName  = "diarys";
            string targetTableName  = "Diarys";
            string primaryKeyName   = "diarynum";
            string srcCommandText;
            LastIndexData lastIndexData;
            List<string> foreignKeys = new List<string>() {
                "dep_code",
                "roomcode",
                "speccode",
                "surg_code",
                "insur_code_add"
            };

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
               LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);


                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
            return status;
        }
        #endregion _BLOCK_OF_DIARYS_TABLES_PROCESSING
        // -- VISITS TABLES BLOCK PROCESSING -- //
        #region _VISITS_AUXILIARY_TABLES_BLOCK_PROCESSING
        private bool ProcessClinicsTable()
        {
            bool status = true;
            string sourceTableName  = "t_clinic";
            string targetTableName  = "Clinics";
            string primaryKeyName   = ""; //"clinic_code"; - corrected on 03/11/2019 
            string foreignKeyName   = "insur_code";
            string srcCommandText;
            LastIndexData lastIndexData;
            DataLayer.MinClinicCode = GetPrimaryKeyMinValue(sourceTableName, "clinic_code");

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (lastIndexData.pk_field_name == "clinic_code")
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, "clinic_code", lastIndexData.last_index, "clinic_code");
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), "clinic_code", lastIndexData.last_index, "clinic_code");
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, "clinic_code", LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, "clinic_code", srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
            return status;
        }

        private bool ProcessTurnSurgsTable()
        {
            bool status = true;
            string sourceTableName  = "turn_surg";
            string targetTableName  = "TurnSurgs";
            string primaryKeyName   = ""; //"licence";
            string foreignKeyName   = "agent_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (lastIndexData.pk_field_name == "surgcode")
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, "surgcode", lastIndexData.last_index, "surgcode");
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), "surgcode", lastIndexData.last_index, "surgcode");
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, "surgcode", LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, "surgcode", srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
            return status;
        }

        private bool ProcessReasonVisitsTable()
        {
            bool status = true;
            string sourceTableName  = "t_ReasonVisit";
            string targetTableName  = "ReasonVisits";
            string primaryKeyName   = "reason_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessArriveSourcesTable()
        {
            bool status = true;
            string sourceTableName  = "t_arrsource";
            string targetTableName  = "ArriveSources";
            string primaryKeyName   = "source_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
            return true;
        }

        private bool ProcessTargetsTable()
        {
            bool status = true;
            string sourceTableName  = "target";
            string targetTableName  = "Targets";
            string primaryKeyName   = "targetcode";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessCustVerificationsTable()
        {
            bool status = true;
            string sourceTableName  = "t_cust_verification";
            string targetTableName  = "CustVerifications";
            string primaryKeyName   = "verification_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
            return status;
        }
        #endregion _VISITS_AUXILIARY_TABLES_BLOCK_PROCESSING

        #region _DEBITS_AUXILIARY_TABLES_BLOCK_PROCESSING
        private bool ProcessCommonSimpleTablesTable()
        {
            bool status = true;
            string sourceTableName  = "t_common_table";
            string targetTableName  = "CommonSimpleTables";
            string primaryKeyName   = "prime_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessScopesTable()
        {
            bool status = true;
            string sourceTableName  = "t_scope";
            string targetTableName  = "Scopes";
            string primaryKeyName   = "scope_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);


                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessGroupsTable()
        {
            bool status = true;
            string sourceTableName  = "groups";
            string targetTableName  = "Groups";
            string primaryKeyName   = "groups_num";
            string foreignKeyName   = "scope_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
            return status;
        }

        private bool ProcessOpersTable()
        {
            bool status = true;
            string sourceTableName  = "toper";
            string targetTableName  = "Opers";
            string primaryKeyName   = "oper_code";
            string foreignKeyName   = "oper_grouprepnum";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
            return status;
        }

        private bool ProcessPriceGroupsTable()
        {
            bool status = true;
            string sourceTableName  = "t_price_groups";
            string targetTableName  = "PriceGroups";
            string primaryKeyName   = "group_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);


                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
            return status;
        }
        #endregion _DEBITS_AUXILIARY_TABLES_BLOCK_PROCESSING

        #region _VISITS_AND_DEBITS_TABLES_BLOCK_PROCESSING
        private bool ProcessBusinessBranchGroupesTable()
        {
            bool status = true;
            string sourceTableName  = "t_business_branch_groupes";
            string targetTableName  = "BusinessBranchGroups";
            string primaryKeyName   = "branch_group_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName);
            return status;
        }

        private bool ProcessBusinessBranchesTable()
        {
            bool status = true;
            string sourceTableName  = "t_business_branch";
            string targetTableName  = "BusinessBranches";
            string primaryKeyName   = ""; // "branch_code";
            string foreignKeyName   = "branch_group_code";
            DataLayer.MinBusinessBranchCode = GetPrimaryKeyMinValue(sourceTableName, "branch_code");
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (lastIndexData.pk_field_name == "branch_code")
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, "branch_code", lastIndexData.last_index, "branch_code");
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), "branch_code", lastIndexData.last_index, "branch_code");
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, "branch_code", LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, "branch_code", srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, foreignKeyName);
            return status;
        }

        private bool ProcessVisitsTable()
        {
            bool status = true;
            string sourceTableName  = "visits";
            string targetTableName  = "Visits";
            string primaryKeyName   = "code";
            //string srcCommandText   = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);      // COMMENTED TEMPORARY FOR TEST 
            string srcCommandText;
            LastIndexData lastIndexData;

            List<string> foreignKeys = new List<string>() {
                "adviser_code",
                "agent_code",
                "clerc2_code",
                "clerk_code",
                //"clinic_code",    - removed on 03/11/2019
                "cust_num",
                "dep_code",
                "fsurg_code",
                "ftech_code",
                //"licence",        - removed on 07/11/2019
                "prime_adviser_code",
                "reasonvisit_code",
                "room_code",
                "source_code",
                "target_code",
                "verification_code"
                //,"firstdebit" // field added on 05/02/2020; removed on 04/03/2020
            };

            if (!CheckIndexExists(targetTableName)) // condition added on 07/10/2020
                status = AddTemporaryIndex(targetTableName, "firstdebit");
            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
            return status;
        }

        private bool ProcessDebitsTable(ref long last_index)
        {
            bool status = true;
            string sourceTableName  = "debit";
            string targetTableName  = "Debits";
            string primaryKeyName   = "line_code";
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            string srcCommandText;
            LastIndexData lastIndexData;

            List<string> foreignKeys = new List<string>()
            {
                "code",
                "branch_code",
                "discount_reason_code",
                "district_code",
                "insur_code",
                "oper_code",
                "price_group_code"
            };

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    last_index = lastIndexData.last_index;
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    // added here on 30/08/2022 : /////////
                    if (AddNewUpdateDelete || DataLayer.DebitCodes.Count == 0)
                        UpdateDebitCodesDict();
                    // end added on 30/08/2022 ////////////

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
            return status;
        }
        #endregion _VISITS_AND_DEBITS_TABLES_BLOCK_PROCESSING

        #region _TIMETABLE_TABLES_BLOCK_PROCESSING
        private bool ProcessTimetableTable()
        {
            bool status = true;
            string sourceTableName  = "timetable";
            string targetTableName  = "TimeTable";
            string primaryKeyName   = "dline";
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            string srcCommandText;
            LastIndexData lastIndexData;

            List<string> foreignKeys = new List<string>()
            {
                "diarynum",
                "cust_num",
                "insur_code",
                "surg_code",
                "tech_code",
                "visit_code"//,
            };

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
            return status;
        }

        private bool ProcessTimetabRemTable()
        {
            bool status = true;
            string sourceTableName  = "timetabrem";
            string targetTableName  = "TimeTabRems";
            string primaryKeyName   = "";
            string foreignKeyName   = "dline";

            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (/*primaryKeyName*/foreignKeyName == lastIndexData.pk_field_name)
                {
                    //srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                    //    sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, foreignKeyName, lastIndexData.last_index, foreignKeyName); // CHANGED
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), foreignKeyName, lastIndexData.last_index, foreignKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, /*primaryKeyName*/foreignKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, /*primaryKeyName*/foreignKeyName, srcCommandText);
                }
            }

            //status &= SpecialDeleteTable(sourceTableName, targetTableName, foreignKeyName); // added on 11/01/2021; commented for test on 29/05/2022
            status &= SpecialDeleteTable(targetTableName, foreignKeyName);  // added on 30/05/2022

            return status;
        }

        private bool ProcessDelReasonsTable()
        {
            bool status = true;
            string sourceTableName  = "delreason";
            string targetTableName  = "DelReasons";
            string primaryKeyName   = "code";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }
            //return (NeedUpdateDelReasonsTable && !string.IsNullOrEmpty(DelReasonList)) ?
            //    (Copy_Table(/*targetConnection, transaction,*/ targetTableName, primaryKeyName)) :
            //    (Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName));
            return status;
        }

        private bool ProcessDelAppointmentsTable()
        {
            bool status = true;
            string sourceTableName  = "deltimetable";
            string targetTableName  = "DelAppointments";
            string primaryKeyName   = "newdline";
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            string srcCommandText;
            LastIndexData lastIndexData;

            List<string> foreignKeys = new List<string>()
            {
                "cust_num",
                "diarynum",
                "reason_code",
                "staff_code",
                "visit_code"
            };

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY,
                        sourceTableName, LastTransferDateTime.ToString(), primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);

                    srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
                    status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            //return Copy_Table(/*sourceConnection, targetConnection, transaction,*/ sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
            return status;
        }
        #endregion _TIMETABLE_TABLES_BLOCK_PROCESSING

        #region _PRICELIST_TABLES_BLOCK_PROCESSING
        private bool ProcessMainPriceListsTable()
        {
            string sourceTableName = "price_list";
            string targetTableName = "MainPriceLists";
            string primaryKeyName = "";
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, "dateactual");
            List<string> foreignKeys = new List<string>()
            {
                "business_branch_code",
                "district_code",
                "insur_code",
                "oper_code",
                "price_group_code",
                "surg_code"
            };

            Dictionary<string, string> fieldsMatch = new Dictionary<string, string>()
            {
                { "business_branch_code", "branch_code" },
                { "price", "cost" },
                { "date_actual", "dateactual" },
                { "change_date", "datechange" },
                { "price_group_code", "price_groupe_code"}
            };

            return Process_Table(sourceTableName, targetTableName, primaryKeyName, foreignKeys, fieldsMatch);
        }

        private bool Process_Table(string sourceTableName, string targetTableName, string primaryKeyName, List<string> foreignKeys, Dictionary<string, string> fieldsMatch)
        {
            bool status = true, skip = false;   // second variable added on 03/01/2022 
            string errorMsg, exception = null, innerException = null,
                default_value = string.Empty, alter_field = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName),
                update = DataLayer.GetUpdatedParametersSet(targetTableName);
            string fields = values.Replace("@", ""), PkTable;
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            int rows = 0, records = 0, old_code, new_code = 0, new_oper_code = 0,
                new_insur_code = 0, new_district_code = 0, new_business_branch_code = 0,
                new_price_group_code = 0, new_surg_code = 0;
            DateTime date_actual = new DateTime();
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, 
                    DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, 
                    (targetTableName.ToLower() == "convcodes") ? 
                        DataLayer.TABLE_CONV_CODES_PKEYS    : 
                        DataLayer.TAB_MAINPRICELIST_PKEYS);

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                //cmdTgt.CommandText  = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;   // added on 03/01/2022

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        var param = (fieldsMatch != null && fieldsMatch.Count > 0 &&
                                            fieldsMatch.ContainsKey(fields_array[index]) &&
                                            fieldsMatch.TryGetValue(fields_array[index], out alter_field)) ?
                                                reader[alter_field] : reader[fields_array[index]] as object;
                                        if (foreignKeys.Contains(fields_array[index]))
                                        {
                                            old_code = Convert.ToInt32(param);
                                            switch (fields_array[index])
                                            {
                                                case "oper_code":
                                                    PkTable = "Opers";
                                                    new_oper_code = (old_code == 0) ? 0 :
                                                        GetNewCodeFromTable(PkTable, old_code, fields_array[index]);
                                                    new_code = new_oper_code;
                                                    break;
                                                case "insur_code":
                                                    PkTable = "Insurers";
                                                    new_insur_code = (old_code == 0) ? 0 :
                                                        GetNewCodeFromTable(PkTable, old_code, fields_array[index]);
                                                    new_code = new_insur_code;
                                                    break;
                                                case "district_code":
                                                    PkTable = "InsurerDistricts";
                                                    new_district_code = (old_code == 0) ? 0 :
                                                        GetNewCodeFromTable(PkTable, old_code, fields_array[index]);
                                                    new_code = new_district_code;
                                                    break;
                                                case "business_branch_code":
                                                    PkTable = "BusinessBranches";
                                                    new_business_branch_code = (old_code == 0) ? 0 :
                                                        GetNewCodeFromTable(PkTable, old_code, "branch_code");
                                                    new_code = new_business_branch_code;
                                                    break;
                                                case "price_group_code":
                                                    PkTable = "PriceGroups";
                                                    new_price_group_code = (old_code == 0) ? 0 :
                                                        GetNewCodeFromTable(PkTable, old_code, "group_code");
                                                    new_code = new_price_group_code;
                                                    break;
                                                case "surg_code":
                                                    PkTable = "TurnSurgs";
                                                    new_surg_code = (old_code == 0) ? 0 :
                                                        GetNewCodeFromTable(PkTable, old_code, "old_code");
                                                    new_code = new_surg_code;
                                                    break;
                                            }

                                            // conditions added on 03/01/2022 : ///////////////////
                                            if (new_code <= 0)
                                            {
                                                if ((targetTableName.ToLower() == "mainpricelists" || targetTableName.ToLower() == "convcodes") &&
                                                    (fields_array[index] == "insur_code" || fields_array[index] == "oper_code"))
                                                {
                                                    skip = true;
                                                    break;
                                                }
                                            }
                                            // end conditions added on 03/01/2021 /////////////////
                                            
                                            cmdTgt.Parameters.AddWithValue(values_array[index],
                                                (param != DBNull.Value && param != null) ?
                                                 new_code as object :
                                                 DBNull.Value as object);
                                        }
                                        else
                                        {
                                            if (fields_array[index] == "date_actual")
                                                date_actual = Convert.ToDateTime(param);

                                            if (param != DBNull.Value && param != null)
                                            {
                                                string typeName = param.GetType().Name;

                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(param.ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now);
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                else
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                }
                                            }
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], param.GetType().Name) as object);
                                            }
                                        }
                                    } // end for by fields

                                    // condition added on 03/01/2022 : ////////
                                    if (skip)
                                        continue;
                                    // end condition added on 03/01/2022 //////

                                    bool isInsertMode = (targetTableName.ToLower() == "mainpricelists") ?
                                            IsInsertMode(targetTableName, date_actual, new_oper_code, new_insur_code,
                                                new_district_code, new_business_branch_code, new_price_group_code, new_surg_code) :
                                            IsInsertMode(targetTableName, new_oper_code, new_insur_code);
                                    cmdTgt.CommandText = (isInsertMode) ?
                                        string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values) :
                                        string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, targetTableName, update);
                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, targetTableName, rows, "rows", "");
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                old_code = Convert.ToInt32(reader[primaryKeyName]);
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                }
                                            }
                                        }
                                    }
                                }   // end loop by reader.Read()
                                CloseConnection(targetConnection);
                            }
                            reader.Close();
                        } // end condition block if reader
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            }

            return status;
        }

        // 1
        private bool IsInsertMode(string targetTableName, DateTime date_actual, int oper_code, int insur_code,
            int district_code, int business_branch_code, int price_group_code, int surg_code)
        {
            bool status = true;
            int count = 0;
            string errorMsg, exception = null, innerException = null;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
            try
            {
                using (SqlCommand cmdTgt = new SqlCommand())
                {
                    if (cmdTgt.Parameters.Count > 0)
                        cmdTgt.Parameters.Clear();

                    cmdTgt.CommandType = CommandType.Text;
                    cmdTgt.Connection = targetConnection;
                    cmdTgt.CommandText = string.Format(DataLayer.SQLSRVR_COUNT_SELECTION_QUERY,
                        DataLayer.ASTERISK, TgtIniCatalog, targetTableName) +
                        " WHERE oper_code = @oper_code AND insur_code = @insur_code AND date_actual = @date_actual AND" +
                        " district_code = @district_code AND business_branch_code = @business_branch_code AND" +
                        " price_group_code = @price_group_code AND surg_code = @surg_code";
                    cmdTgt.Parameters.AddWithValue("oper_code", oper_code as object);
                    cmdTgt.Parameters.AddWithValue("insur_code", insur_code as object);
                    cmdTgt.Parameters.AddWithValue("date_actual", date_actual as object);
                    cmdTgt.Parameters.AddWithValue("district_code", district_code as object);
                    cmdTgt.Parameters.AddWithValue("business_branch_code", business_branch_code as object);
                    cmdTgt.Parameters.AddWithValue("price_group_code", price_group_code as object);
                    cmdTgt.Parameters.AddWithValue("surg_code", surg_code as object);

                    count = Convert.ToInt32(cmdTgt.ExecuteScalar());
                    status = (count == 0);
                }
            }
            catch (OdbcException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (IndexOutOfRangeException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException);
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
                CloseConnection(targetConnection);
            }

            return status;
        }

        // 2 - overloaded table
        private bool IsInsertMode(string targetTableName, int oper_code, int insur_code)
        {
            bool status = true;
            int count = 0;
            string errorMsg, exception = null, innerException = null;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
            try
            {
                using (SqlCommand cmdTgt = new SqlCommand())
                {
                    if (cmdTgt.Parameters.Count > 0)
                        cmdTgt.Parameters.Clear();

                    cmdTgt.CommandType = CommandType.Text;
                    cmdTgt.Connection = targetConnection;
                    cmdTgt.CommandText = string.Format(DataLayer.SQLSRVR_COUNT_SELECTION_QUERY,
                        DataLayer.ASTERISK, TgtIniCatalog, targetTableName) +
                        " WHERE oper_code = @oper_code AND insur_code = @insur_code";
                    cmdTgt.Parameters.AddWithValue("oper_code", oper_code as object);
                    cmdTgt.Parameters.AddWithValue("insur_code", insur_code as object);
                    count = Convert.ToInt32(cmdTgt.ExecuteScalar());
                    status = (count == 0);
                }
            }
            catch (OdbcException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (IndexOutOfRangeException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException);
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
                CloseConnection(targetConnection);
            }

            return status;
        }

        private bool ProcessFreeOpersTable()
        {
            bool status = true;
            string sourceTableName  = "discount_oper_list";
            string targetTableName  = "FreeOpers";
            string primaryKeyName   = "line_code";
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            string srcCommandText;
            LastIndexData lastIndexData;

            List<string> foreignKeys = new List<string>()
            {
                "business_branch_code",
                "discount_business_branch_code",
                "discount_oper_code",
                "insur_code",
                "oper_code"
            };

            Dictionary<string, string> fieldsMatch = new Dictionary<string, string>()
            {
                { "business_branch_code",  "branch_code" },
                { "discount_business_branch_code", "discount_branch_code" }
            };

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys, fieldsMatch);
                }
            }

            //srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY, sourceTableName, LastTransferDateTime.ToString(), primaryKeyName);
            //status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

            //srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
            //status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

            return status;
        }

        private bool ProcessSelfPaymentForDebitTable()
        {
            bool status = true;
            string sourceTableName  = "self_pay_for_debit";
            string targetTableName  = "SelfPaymentsForDebit";
            string primaryKeyName   = "line_code";
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);
            string srcCommandText;
            LastIndexData lastIndexData;

            List<string> foreignKeys = new List<string>()
            {
                "district_code",
                "group_code",
                "insur_code",
                "new_district_code",
                "new_insur_code",
                "new_oper_code",
                "oper_code",
                "price_group_code",
                "surg_code"
            };

            Dictionary<string, string> fieldsMatch = new Dictionary<string, string>()
            {
                { "price", "cost" },
                { "date_actual", "price_date" }
            };

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys, fieldsMatch);
                }
            }

            //srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY, sourceTableName, LastTransferDateTime.ToString(), primaryKeyName);
            //status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

            //srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
            //status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

            return status;
        }

        private bool ProcessConvCodesTable()
        {
            string sourceTableName = "conv_codes";
            string targetTableName = "ConvCodes";
            string primaryKeyName = "";
            //string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, "insur_code, oper_code");
            List<string> foreignKeys = new List<string>()
            {
                "insur_code",
                "oper_code"
            };

            return Process_Table(sourceTableName, targetTableName, primaryKeyName, foreignKeys, null);
        }
        #endregion _PRICELIST_TABLES_BLOCK_PROCESSING

        #region _ADDITIONAL_TABLES_BLOCK_PROCESSING
        // added on 21/01/2021 : ////////////////
        private bool ProcessSurgPayTable()
        {
            bool status = true;
            string sourceTableName = "t_surgpay";
            string targetTableName = "SurgPay";
            string primaryKeyName = "keycode";
            string foreignKeyName = "surg_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            List<string> auxiliarKeys = new List<string>()
            {
                "district_code",
                "groups_num",
                "insur_code",
                "oper_user_code1",
                "oper_user_code2"
            };

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, auxiliarKeys, foreignKeyName);
                }
            }

            //srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY, sourceTableName, LastTransferDateTime.ToString(), primaryKeyName);
            //status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName1);

            //srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
            //status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

            return status;
        }

        private bool ProcessQuantitiesPriceListTable()
        {
            bool status = true;
            string sourceTableName  = "t_quan_pricelist";
            string targetTableName  = "QuantitiesPriceList";
            string primaryKeyName   = "line_code";
            string foreignKeyName   = "keycode";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName);
                }
            }

            //srcCommandText = string.Format(DataLayer.SELECT_UPDATED_RECORDS_QUERY, sourceTableName, LastTransferDateTime.ToString(), primaryKeyName);
            //status &= Update_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeyName1);

            //srcCommandText = string.Format(DataLayer.SELECT_DELETED_RECORDS_QUERY, sourceTableName, primaryKeyName, LastTransferDateTime.ToString());
            //status &= Delete_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText);

            return status;
        }
        // end added on 21/01/2021 //////////////
        // added on 28/01/2021 : ////////////////
        private bool ProcessDefaultDistrictForBusinessBranches()
        {
            string sourceTableName  = "default_district_of_branch";
            string targetTableName  = "DefaultDistrictForBusinessBranches";
            string primaryKeyName   = "";
            string selectedFieldSet = "business_branch_code, district_code";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, selectedFieldSet, sourceTableName, DataLayer.ORDER_BY, selectedFieldSet);
            List<string> foreignKeys = new List<string>()
            {
                "business_branch_code",
                "district_code"
            };

            return Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
        }
        // end added on 28/01/2021

        // added on 24/06/2021 : ////////////////
        private bool ProcessCpt4CodesTable()
        {
            bool status = true;
            string sourceTableName  = "t_cpt4";
            string targetTableName  = "Cpt4Codes";
            string primaryKeyName   = "cpt4_code";
            string srcCommandText;
            LastIndexData lastIndexData;

            CheckCpt4CodesTable();
            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = Append_Table(sourceTableName, targetTableName, "", srcCommandText);
                }
            }
            
            return status;
        }

        private bool ProcessTableItemsTable()
        {
            bool status = true;
            string sourceTableName      = "t_completion_types";
            string targetTableName      = "TableItems";
            string src_primaryKeyName   = "completion_code";
            string tgt_primaryKeyName   = "formItemCode";
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (src_primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, src_primaryKeyName, lastIndexData.last_index, src_primaryKeyName);
                    status = OnCopyTableItemsTable(sourceTableName, targetTableName, tgt_primaryKeyName, srcCommandText);
                }
            }

            return status;
        }
        // end added on 24/06/2021 //////////////

        #endregion _ADDITIONAL_TABLES_BLOCK_PROCESSING

        #region _DOCUMENTS_STORES_TABLE_BLOCK_PROCESSING
        private bool ProcessDocumentsStoresTable()
        {
            bool status = true;
            ExternalsDirectory = string.IsNullOrEmpty(DocExtSourceDirectory) ? GetExternalDocumentsDirectory() : DocExtSourceDirectory; // added on 11/07/2021; corrected on 24/01/2022
            if (!DocFileTransfer.CreateDirectory(/*DocSourceDirectory*/ExternalsDirectory, DocTargetDirectory, DataLayer.GENERAL_DOC_DIR))  // corrected on 11/07/2021
                return false;

            string[] sourceTableName = { "answer", "form_outer_doc" };
            string[] sourcePrimaryKey = { "answer_code", "form_num" };

            string targetTableName  = "DocumentsStores";
            string primaryKeyName   = "document_code";
            List<string> foreignKeys = new List<string>()
            {
                "visit_code",
                "cust_num"
            };
            string srcCommandText;
            LastIndexData lastIndexData;

            if (TransferAnswers)
            {
                //CopyTo_DocumentsStoresTable(/*sourceConnection, targetConnection, transaction,*/ sourceTableName[(int)DocSrcTables.answer], targetTableName, sourcePrimaryKey[(int)DocSrcTables.answer], primaryKeyName, foreignKeys);
                if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName[(int)DocSrcTables.answer]) &&
                LastIndexDataList.TryGetValue(sourceTableName[(int)DocSrcTables.answer], out lastIndexData))
                {
                    if (primaryKeyName == lastIndexData.pk_field_name)
                    {
                        srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                            sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                        status = AppendTo_DocumentsStoresTable(sourceTableName[(int)DocSrcTables.answer], targetTableName, sourcePrimaryKey[(int)DocSrcTables.answer], primaryKeyName, srcCommandText, foreignKeys);
                    }
                }
            }

            //return CopyTo_DocumentsStoresTable(/*sourceConnection, targetConnection, transaction,*/ sourceTableName[(int)DocSrcTables.form_outer_doc], targetTableName, sourcePrimaryKey[(int)DocSrcTables.form_outer_doc], primaryKeyName, foreignKeys);
            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName[(int)DocSrcTables.form_outer_doc]) &&
                LastIndexDataList.TryGetValue(sourceTableName[(int)DocSrcTables.form_outer_doc], out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status &= AppendTo_DocumentsStoresTable(sourceTableName[(int)DocSrcTables.form_outer_doc], targetTableName, sourceTableName[(int)DocSrcTables.form_outer_doc], primaryKeyName, srcCommandText, foreignKeys);
                }
            }

            return status;
        }

        private bool ProcessReferenceOrObligation(string sourceTableName = "visits", string targetTableName = "VisitsImages", string primaryKeyName = "code")
        {
            bool status = true;
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
            LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_SPECREC_QUERY, "code, oblignum",
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = ProcessReferenceOrObligation(sourceTableName, targetTableName, primaryKeyName, srcCommandText);
                }
            }

            return status;
        }

        private bool ProcessReferenceOrObligation(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText)
        {
            //if (!Directory.Exists(DocSourceDirectory) || !Directory.Exists(DocTargetDirectory))
            //    return false;
            //if (!DocFileTransfer.CreateDirectory(DocSourceDirectory, DocTargetDirectory/*, DataLayer.GENERAL_DOC_DIR*/))    // corrected on 11/07/2021
            //    return false;

            bool status = true, skip = false,
                 colExists = CheckColumnExsistance(sourceTableName, OLD_CODE_COL);
            string values = DataLayer.GetParametersSet(targetTableName),
                   fields = values.Replace("@", ""), errorMsg, exception = null, innerException = null,
                   target_exception = null, target_innerException = null, docErrorMessage;
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            const string TIF = "tif";
            int rows = 0, records = 0, old_code = 0, new_code = 0,
                counter = 0;
            uint Qty = 0;   // added on 26/01/2021
            object value = null;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText;

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    old_code = Convert.ToInt32(reader["code"]);
                                    string oblignum = (reader["oblignum"] == DBNull.Value || reader["oblignum"] == null) ?
                                        null : reader["oblignum"].ToString().Trim();

                                    string fileTemplate = (old_code.ToString().Length <= 7) ?
                                        string.Format("*{0:0000000}.tif", old_code) :
                                        string.Format("*{0:000000000}.tif", old_code);

                                    List<string> filesList = DocFileTransfer.GetReferenceObligationFileList(old_code, fileTemplate, DocSourceDirectory);
                                    if (filesList == null || filesList.Count == 0)  // skip condition
                                        continue;

                                    if (DataLayer.VisitCodes == null || DataLayer.VisitCodes.Count == 0 ||
                                        !DataLayer.VisitCodes.ContainsKey(old_code) ||
                                        !DataLayer.VisitCodes.TryGetValue(old_code, out new_code))
                                        new_code = (!colExists) ? 0 : GetNewCodeFromTable(sourceTableName, old_code, GEN_CODE_COL);
                                    if (new_code <= 0)
                                        continue;
                                    skip = false;
                                    counter = 0;

                                    foreach (string file in filesList)
                                    {
                                        if (skip) break;
                                        FileInfo finfo = new FileInfo(file);
                                        string srcFileName = finfo.Name;
                                        char mark = srcFileName[0];
                                        string imageType = (mark == 'V') ? DataLayer.REFER_DOC : DataLayer.OBLIG_DOC;

                                        if (cmdTgt.Parameters.Count > 0)
                                            cmdTgt.Parameters.Clear();

                                        for (int index = 0; index < fields_array.Length; index++)
                                        {
                                            switch (fields_array[index])
                                            {
                                                case "visit_code":
                                                    // get new_code from old_code
                                                    value = new_code as object;
                                                    break;
                                                case "unique_code":
                                                    counter++;
                                                    value = counter as object;
                                                    break;
                                                case "image_type":
                                                    value = imageType as object;
                                                    break;
                                                case "file_extension":
                                                    value = TIF as object;
                                                    break;
                                                case "addate":
                                                    value = DateTime.Now.Date as object;
                                                    break;
                                                case "oblignum":
                                                    value = (string.IsNullOrEmpty(oblignum) || mark == 'V') ?
                                                        DBNull.Value as object : oblignum as object;
                                                    break;
                                            }

                                            cmdTgt.Parameters.AddWithValue(fields_array[index], value);
                                        } // end for block

                                        try
                                        {
                                            if (cmdTgt.ExecuteNonQuery() > 0)
                                            {
                                                Qty++;  // added on 26/01/2021
                                                string tgtFileName = string.Format("{0}{1:D10}_{2}.tif", mark, new_code, counter);
                                                if (DocFileTransfer.CopyDocumentFile(SrcConnectionString, file, tgtFileName, imageType, new_code))
                                                    rows++;
                                                if (rows % 100 == 0)
                                                {
                                                    txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "Reference and Obligation", rows, "files from", records);
                                                    UpdateStatusMonitor();
                                                }
                                            }
                                        }
                                        catch (SqlException ex)
                                        {
                                            target_exception = string.Format(DataLayer.COPY_REF_OBLIG_FILES_ERROR,
                                                old_code, new_code, ex.Message);
                                            target_innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                                        }
                                        catch (Exception ex)
                                        {
                                            target_exception = string.Format(DataLayer.COPY_REF_OBLIG_FILES_ERROR,
                                                old_code, new_code, ex.Message);
                                            target_innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                                        }
                                        finally
                                        {
                                            if (!string.IsNullOrEmpty(target_exception))
                                            {
                                                docErrorMessage = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, target_exception, target_innerException, rows + 1);
                                                DataLayer.Update_Error_File(docErrorMessage);
                                                target_innerException = null;
                                                target_innerException = null;
                                                skip = true;
                                            }
                                        }
                                        // end try-catch block added on 20/10/2020

                                    } // end foreach block

                                    filesList.Clear();
                                    filesList = null;

                                    // definition of target file
                                } // end while block
                                CloseConnection(targetConnection);
                            }
                        } // end if block
                    } // end using block
                } // end try block
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            } // end using block
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }

        private bool ProcessScannedDocOrPicture(string sourceTableName, string mark = "", string targetTableName = "DocumentsStores", string primaryKeyName = "scan_code")
        {
            bool status = true;
            string srcCommandText;
            string source_fields = (string.IsNullOrEmpty(mark)) ?
                        DataLayer.TAB_SCAN_FORM_FIELDS : DataLayer.TAB_PICT_FORM_FIELDS;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
            LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_SPECREC_QUERY, source_fields,
                        sourceTableName, primaryKeyName, lastIndexData.last_index, primaryKeyName);
                    status = ProcessScannedDocOrPicture(sourceTableName, srcCommandText, mark, targetTableName, primaryKeyName);
                }
            }

            return status;
        }

        private bool ProcessScannedDocOrPicture(string sourceTableName, string srcCommandText, string mark, string targetTableName, string sourcePrimaryKey)
        {
            //if (!Directory.Exists(DocSourceDirectory) || !Directory.Exists(DocTargetDirectory))
            //    return false;
            //if (!DocFileTransfer.CreateDirectory(DocSourceDirectory, DocTargetDirectory/*, DataLayer.GENERAL_DOC_DIR*/))    // corrected on 11/07/2021
            //    return false;

            bool status = true, skip = false;
            string values = DataLayer.GetParametersSet(targetTableName) + ",@debit_line,@display_to_cust",
                    fields = values.Replace("@", ""),
                    subFolder = (string.IsNullOrEmpty(mark)) ? DataLayer.SCANFORM : DataLayer.PICFORM,
                    docType = (string.IsNullOrEmpty(mark)) ? DataLayer.DOCUMENT_TYPES[(int)DocDescrCode.SCANNED] :
                                                             DataLayer.DOCUMENT_TYPES[(int)DocDescrCode.PICTURE],
                    errorMsg, exception = null, innerException = null,
                    docName = (sourceTableName == "scan_form") ? "Scanned Document" : "Picture Form",
                    target_exception = null, target_innerException = null, docErrorMessage;
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            const string TIF = "tif";
            int rows = 0, records = 0, scan_code = 0, visit_code = 0, cust_num = 0, debit_line_code = 0,
                new_visit_code = 0, new_cust_num = 0, new_debit_line_code = 0, document_code = 0, doc_desc = 0;
            uint Qty = 0;   // added on 26/01/2021
            object value = null;
            DateTime addDate;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText;

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    scan_code = Convert.ToInt32(reader["scan_code"]);
                                    string fileExtension = (string.IsNullOrEmpty(mark)) ? TIF :
                                        ((reader["file_finish"] == DBNull.Value || string.IsNullOrEmpty(reader["file_finish"].ToString()) ?
                                        TIF : reader["file_finish"].ToString()));
                                    string fileTemplate = string.Format("{0}{1}.{2}", mark, scan_code, fileExtension);

                                    List<string> filesList = DocFileTransfer.GetScannedDocsAndPicturesFileList(scan_code, fileTemplate, DocSourceDirectory, mark);
                                    if (filesList == null || filesList.Count == 0)  // skip condition
                                        continue;

                                    visit_code = int.Parse(reader["visit_code"].ToString());
                                    cust_num = int.Parse(reader["cust_num"].ToString());
                                    debit_line_code = int.Parse(reader["debit_line_code"].ToString());

                                    string agree_email = (!string.IsNullOrEmpty(mark)) ? "n" :
                                        ((reader["agree_email"] == DBNull.Value || string.IsNullOrEmpty(reader["agree_email"].ToString()) ?
                                        "n" : reader["agree_email"].ToString()));
                                    string remark = (!string.IsNullOrEmpty(mark)) ?
                                        reader["rem"].ToString().Trim() :
                                        reader["description"].ToString().Trim();
                                    addDate = (reader["createdate"] == DBNull.Value || reader["createdate"] == null) ?
                                        DateTime.Now : DateTime.Parse(reader["createdate"].ToString());

                                    new_visit_code = GetAltNewCode(visit_code, "visit");
                                    new_cust_num = GetAltNewCode(cust_num, "cust");
                                    new_debit_line_code = (debit_line_code > 0) ?
                                        GetAltNewCode(debit_line_code, "debit") :
                                        0;

                                    if (new_cust_num <= 0)
                                        continue;
                                    skip = false;

                                    foreach (string file in filesList)
                                    {
                                        if (skip) break;
                                        FileInfo finfo = new FileInfo(file);
                                        string srcFileName = finfo.Name;
                                        if (fileExtension != finfo.Extension.TrimStart(DOT))
                                            continue;

                                        if (cmdTgt.Parameters.Count > 0)
                                            cmdTgt.Parameters.Clear();

                                        for (int index = 0; index < fields_array.Length; index++)
                                        {
                                            switch (fields_array[index])
                                            {
                                                case "visit_code":
                                                    // get new_code from old_code
                                                    value = (new_visit_code == 0) ? DBNull.Value : new_visit_code as object;
                                                    break;
                                                case "cust_num":
                                                    // get new_code from old_code
                                                    value = new_cust_num as object;
                                                    break;
                                                case "debit_line":
                                                    // get new_code from old_code
                                                    value = (new_debit_line_code == 0) ? DBNull.Value : new_debit_line_code as object;
                                                    break;
                                                case "remark":
                                                    value = string.IsNullOrEmpty(remark) ? DBNull.Value : remark as object;
                                                    break;
                                                case "file_extension":
                                                    value = fileExtension as object;
                                                    break;
                                                case "addate":
                                                    value = addDate as object;
                                                    break;
                                                case "agree_email":
                                                    value = agree_email as object;
                                                    break;
                                                case "active":
                                                    value = "y" as object;
                                                    break;
                                                case "display_to_cust":
                                                    value = "n" as object;
                                                    break;
                                                case "doc_desc":
                                                    if (DocumentReversalCodesList != null &&
                                                        DocumentReversalCodesList.Count > 0 &&
                                                        DocumentReversalCodesList.ContainsKey(docType) &&
                                                        DocumentReversalCodesList.TryGetValue(docType, out doc_desc))
                                                        value = doc_desc as object;
                                                    else
                                                        value = (((string.IsNullOrEmpty(mark)) ? (int)DocDescrCode.SCANNED : (int)DocDescrCode.PICTURE) + 1) as object;
                                                    break;
                                            }

                                            cmdTgt.Parameters.AddWithValue(fields_array[index], value);
                                        } // end for block

                                        // try-catch block
                                        try
                                        {
                                            if (cmdTgt.ExecuteNonQuery() > 0)
                                            {
                                                Qty++;  // added on 26/01/2021
                                                using (SqlCommand cmdAux = new SqlCommand())
                                                {
                                                    cmdAux.CommandType = CommandType.Text;
                                                    cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                    cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                    //cmdAux.Transaction = transaction;
                                                    document_code = 0;
                                                    if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out document_code))
                                                    {
                                                        string tgtFileName = string.Format("{0}{1}.{2}", mark, document_code, fileExtension);
                                                        if (DocFileTransfer.CopyDocumentFile(SrcConnectionString, file, tgtFileName, subFolder, document_code))
                                                            rows++;
                                                        if (rows % 100 == 0)
                                                        {
                                                            txtStatus.Text = string.Format(DataLayer.FILE_PROCESS_STAGE, "Scanned and Picture", rows, "files from", records);
                                                            UpdateStatusMonitor();
                                                        }
                                                    }
                                                    //CloseConnection(auxTargetConnection);
                                                }
                                            }
                                        }
                                        catch (SqlException ex)
                                        {
                                            target_exception = string.Format(DataLayer.COPY_SCAN_PICT_FILES_ERROR,
                                                docName, visit_code, cust_num, new_visit_code, new_cust_num, ex.Message);
                                            target_innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                                        }
                                        catch (Exception ex)
                                        {
                                            target_exception = string.Format(DataLayer.COPY_SCAN_PICT_FILES_ERROR,
                                                docName, visit_code, cust_num, new_visit_code, new_cust_num, ex.Message);
                                            target_innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                                        }
                                        finally
                                        {
                                            if (!string.IsNullOrEmpty(target_exception))
                                            {
                                                docErrorMessage = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, target_exception, target_innerException, rows + 1);
                                                DataLayer.Update_Error_File(docErrorMessage);
                                                target_innerException = null;
                                                target_innerException = null;
                                                skip = true;
                                            }
                                        }
                                        // end try-catch block

                                    } // end foreach block

                                    filesList.Clear();
                                    filesList = null;

                                    // definition of target file
                                } // end while block
                            }
                            CloseConnection(targetConnection);
                        } // end if block
                    } // end using block
                } // end try block
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            } // end using block
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }
        #endregion _DOCUMENTS_STORES_TABLE_BLOCK_PROCESSING

        #region _BLOCK_OF_APPENDING_DATA
        // 1
        private bool Append_Table(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText, params string[] added_fields)
        {
            bool needIndex = false, colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            string errorMsg, exception = null, innerException = null, alter_field = null, default_value = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName);
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            string fields = values.Replace("@", "");
            // added on 27/12/2021 : /////////////////
            if (sourceTableName == "t_common_table")
                fields = fields.Replace(OLD_CODE_COL, primaryKeyName);
            // end added on 27/12/2021 ///////////////
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists)
                {
                    fields_array[fields_array.Length - 1] = string.IsNullOrEmpty(primaryKeyName) ? DataLayer.GetPrimaryKeyColNameByTable(targetTableName) : primaryKeyName;
                    needIndex = true;
                }
            }
            // added on 27/12/2021 : /////////////////
            if (sourceTableName == "t_common_table")
                fields = fields.Replace(primaryKeyName, OLD_CODE_COL);
            // end added on 27/12/2021 ///////////////

            int rows = 0, records = 0, old_code = 0, new_value = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021
            bool status = true, skip = false;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText;

                //if (sourceTableName == "timetabrem" && added_fields != null && !string.IsNullOrEmpty(added_fields[0]))
                //    cmdSrc.CommandText += added_fields[0];
                // added on 26/05/2021 : ////////////////////////////////////////////
                if (sourceTableName == "cust_security_answers")
                    cmdSrc.CommandText += string.Format(", {0}", fields_array[1]);
                // end added ////////////////////////////////////////////////////////
                records = GetRecordsCount(cmdSrc, sourceTableName); // added on 05/01/2022

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader != null && reader.HasRows && !reader.IsClosed)
                        {
                            //records = reader.RecordsAffected;
                            if (targetTableName.ToLower() == "businessbranches")
                                BusinessBranchRecords = records;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    if (targetTableName.ToLower() == "clinics" && reader["clinic_code"] != DBNull.Value)
                                    {
                                        int primary_key_code = Convert.ToInt32(reader["clinic_code"]);
                                        if (IsPrimaryKeyDuplication(txtTgtCatalog.Text, targetTableName, "clinic_code", primary_key_code))
                                            continue;
                                    }
                                    if (targetTableName.ToLower() == "businessbranches" && reader["branch_code"] != DBNull.Value)
                                    {
                                        int primary_key_code = Convert.ToInt32(reader["branch_code"]);
                                        if (IsPrimaryKeyDuplication(txtTgtCatalog.Text, targetTableName, "branch_code", primary_key_code))
                                            continue;
                                    }
                                    if (targetTableName.ToLower() == "turnsurgs" && reader["licence"] != DBNull.Value)
                                    {
                                        string primary_key_code = reader["licence"].ToString().Trim();
                                        if (DataLayer.LicensesList.Contains(primary_key_code))
                                        {
                                            DataLayer.Update_Error_File(string.Format(DataLayer.PKEY_DUPLICATION_ERROR_MSG_FRMT, "licence",
                                                "surgname", (reader["surgname"] == DBNull.Value) ? "" : reader["surgname"].ToString(),
                                                "id_num", (reader["id_num"] == DBNull.Value) ? "NULL" : reader["id_num"].ToString(),
                                                "licence", reader["licence"].ToString(), targetTableName));
                                            continue;
                                        }
                                        else
                                            DataLayer.LicensesList.Add(primary_key_code);
                                        if (IsPrimaryKeyDuplication(txtTgtCatalog.Text, targetTableName, "licence", primary_key_code))
                                            continue;
                                    }
                                    // ADDED ON 22/06/2021 : ////////////////////////////////////////////////////
                                    if (targetTableName.ToLower() == "cpt4codes" &&
                                        reader["cpt4_code"] != DBNull.Value &&
                                        reader["cpt4_code"] != null)
                                    {
                                        if (Cpt4CodesList.Contains(Convert.ToInt32(reader["cpt4_code"])))
                                            continue;
                                    }
                                    // end added ////////////////////////////////////////////////////////////////
                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;
                                        // params array of foreign key and special fields checkup block: /////////////
                                        if (added_fields.Length == 1 && fields_array[index] == added_fields[0])
                                        {
                                            switch (added_fields[0])
                                            {
                                                case "default_district_code":
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value /*null*/);
                                                    break;
                                                case "insur_code":
                                                case "district_code":
                                                case "agent_code":
                                                case "branch_group_code":
                                                case "scope_code":
                                                case "oper_grouprepnum":
                                                case "demographic_code":
                                                case "dline":
                                                    if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                                    {
                                                        // corrected on 28/02/2022 : //////////////
                                                        if (targetTableName.ToLower() == "timetabrems" && fields_array[index] == "dline" && values_array[index].Contains(OLD_CODE_COL))
                                                            new_value = Convert.ToInt32(reader[fields_array[index]]);
                                                        else
                                                            // end corrected on 28/02/2022 ////////////
                                                            new_value = DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]);
                                                        if (new_value > 0)
                                                        {
                                                            // condition added on 29/05/2022 : ////////////////////////////////////////////////////////
                                                            if (targetTableName.ToLower() == "timetabrems" && fields_array[index] == "dline" &&
                                                                IsPrimaryKeyDuplication(TgtIniCatalog, targetTableName, fields_array[index], new_value))
                                                            {
                                                                errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName,
                                                                    "Primary Key Duplication Error:",
                                                                    string.Format("dline {0} already exists in the table", new_value));
                                                                DataLayer.Update_Error_File(errorMsg);
                                                                skip = true;
                                                                break;
                                                            }
                                                            else
                                                                // end condition added on 29/05/2022 //////////////////////////////////////////////////////
                                                                cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                        }
                                                        else
                                                        {
                                                            if (colExists)
                                                            {
                                                                string pTabpKeyName = fields_array[index];
                                                                string primaryTable = DataLayer.GetPrimaryTableName(targetTableName, fields_array[index], ref pTabpKeyName);
                                                                new_value = GetNewCodeFromTable(primaryTable, Convert.ToInt32(reader[fields_array[index]]), pTabpKeyName);
                                                                if (new_value > 0)
                                                                {
                                                                    // condition added on 29/05/2022 : ////////////////////////////////////////////////////////
                                                                    if (targetTableName.ToLower() == "timetabrems" && fields_array[index] == "dline" &&
                                                                        IsPrimaryKeyDuplication(TgtIniCatalog, targetTableName, fields_array[index], new_value))
                                                                    {
                                                                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, 
                                                                            "Primary Key Duplication Error:",
                                                                            string.Format("dline {0} already exists in the table", new_value));
                                                                        DataLayer.Update_Error_File(errorMsg);
                                                                        skip = true;
                                                                        break;
                                                                    }
                                                                    else
                                                                    // end condition added on 29/05/2022 //////////////////////////////////////////////////////
                                                                        cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                                }
                                                            }
                                                            if (new_value <= 0)
                                                            {
                                                                skip = true;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    }
                                                    break;
                                                case "city_code":   // case corrected significantly on 09/06/2021
                                                    int param = (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                        DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) :
                                                        0;
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], (param > 0) ? param as object : DBNull.Value as object);
                                                    break;
                                                default:
                                                    cmdTgt.Parameters.AddWithValue(values_array[index],
                                                    (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                     DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) as object :
                                                     DataLayer.DEFAULT_FKEY_VALUE as object);
                                                    break;
                                            }
                                        } // end of params array of foreign key and special fields checkup block /////
                                        else if (added_fields.Length > 1 && fields_array[index] == added_fields[1])
                                        {
                                            switch (added_fields[1])
                                            {
                                                case "city_code":   // case corrected significantly on 09/06/2021
                                                    int param = (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                         DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) :
                                                         0;
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], (param > 0) ? param as object : DBNull.Value as object);
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            if (targetTableName.ToLower() == "clinics" && fields_array[index] == "city_code")
                                                continue;
                                            var param = (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field)) ?
                                                    DataLayer.GetAlterFieldValue(reader[alter_field], targetTableName, fields_array[index]) /*reader[alter_field]*/ :   // corrected on 24/06/2021
                                                    ((DataLayer.IsSpecialFieldType2(targetTableName, fields_array[index], ref default_value)) ?
                                                    default_value as object :
                                                    reader[fields_array[index]]);
                                            if (param != DBNull.Value && param != null)
                                            {
                                                string typeName = param.GetType().Name;
                                                string alt_fieldValue = null;   // added on 09/08/2021
                                                if (targetTableName.ToLower() == "opers" && fields_array[index] == "timepermit")
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], (int)Convert.ToDateTime(param.ToString()).TimeOfDay.TotalMinutes as object);
                                                else if (targetTableName.ToLower() == "insurers" && fields_array[index] == "selfpay")
                                                {
                                                    param = (param.ToString() == "1" ? "y" : "n");
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                }
                                                else if (targetTableName.ToLower() == "turnsurgs" && fields_array[index] == "licence")
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param.ToString().Trim() as object);
                                                }
                                                // condition added on 09/09/2021 ://///////////////
                                                else if (DataLayer.IsWrongNullableFieldValue(targetTableName, fields_array[index], param.ToString().Trim(), out alt_fieldValue))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], string.IsNullOrEmpty(alt_fieldValue) ? DBNull.Value as object : alt_fieldValue as object);
                                                // end condition added on 09/08/2021 //////////////
                                                else if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[fields_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], (targetTableName.ToLower() == "visits" && fields_array[index] == "visit_date") ? reader["date_actual"] : DateTime.Now);
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                else
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                if (targetTableName.ToLower() == "clinics" && fields_array[index] == "city")
                                                    cmdTgt.Parameters.AddWithValue("@city_code", DataLayer.GetCityCode(param.ToString()) as object);
                                            }
                                            else // if NULL
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], param.GetType().Name) as object);
                                                    if (targetTableName.ToLower() == "clinics" && fields_array[index] == "city")
                                                        cmdTgt.Parameters.AddWithValue("@city_code", DBNull.Value as object);
                                                }
                                            }
                                        }
                                    } // end for

                                    if (skip)
                                        continue;

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, targetTableName,
                                                rows, records <= 0 ? "rows " : "rows from ",
                                                records <= 0 ? string.Empty : records.ToString());
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                old_code = Convert.ToInt32(reader[primaryKeyName]);
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                }
                                            }
                                        }
                                    }
                                }   // end loop by reader.Read()
                            }
                            CloseConnection(targetConnection);
                        } // end condition block if reader.HasRows()
                        reader.Close();
                    }
                    if (needIndex && colExists)
                        Dummy();
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }

                    // PART ADDED FOR TEST PURPOSES ONLY : ///////////////
                    int count = 0;
                    count = DataLayer.InsurerCodes.Count;
                    count = DataLayer.DistrictCodes.Count;
                    count = DataLayer.BranchCodes.Count;
                    count = DataLayer.StatusCodes.Count;
                    count = DataLayer.EmployeeCodes.Count;

                    count = DataLayer.DepartmentCodes.Count;
                    count = DataLayer.SpecializationCodes.Count;
                    count = DataLayer.RoomCodes.Count;

                    count = DataLayer.ReasonVisitCodes.Count;
                    count = DataLayer.ArriveSourceCodes.Count;
                    count = DataLayer.TargetCodes.Count;
                    count = DataLayer.CustVerificatCodes.Count;
                    count = DataLayer.DelReasonCodes.Count;

                    count = DataLayer.CommonTableCodes.Count;
                    count = DataLayer.OperCodes.Count;
                    count = DataLayer.PriceGroupsCodes.Count;
                    count = DataLayer.BusinessBranchGroupsCodes.Count;
                    count = DataLayer.ScopeCodes.Count;
                    // END PART ADDED FOR TEST PURPOSES ONLY /////////////
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }

        // 2
        private bool Append_Table(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText, List<string> fkeysList)
        {
            bool needIndex = false, colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            string errorMsg, exception = null, innerException = null, typeName = string.Empty, // added on 20/01/2021
                alter_field = null, default_value = string.Empty, alter_value = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName);
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            // added on 26/05/2021 : ////////////
            if (targetTableName.ToLower() == "debits" && !is_acc_prime)
                values = values.Replace(string.Format(",@{0}", "acc_prime"), "");
            // end added on 26/05/2021 //////////
            string fields = values.Replace("@", "");

            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');

            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists && !string.IsNullOrEmpty(primaryKeyName))
                {
                    fields_array[fields_array.Length - 1] = primaryKeyName;
                    needIndex = true;
                }
            }

            // added on 28/01/2021 : ////////////
            if (targetTableName.ToLower() == "defaultdistrictforbusinessbranches")
            {
                fields_array.SetValue("business_branch_code", 0);
            }
            // end added on 28/01/2021 //////////

            int rows = 0, records = 0, old_code = 0, new_value = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021
            bool status = true, skip = false;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText ??
                    string.Format(DataLayer.SELECT_SOURCE_COMMON_FORMAT, sourceTableName) +
                        (string.IsNullOrEmpty(primaryKeyName) ? "" : DataLayer.ORDER_BY + primaryKeyName);

                //records = GetRecordsCount(cmdSrc, sourceTableName); // added on 05/01/2022; COMMENTED TEMPORARY

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader != null && reader.HasRows && !reader.IsClosed)
                        {
                            //records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    if (!string.IsNullOrEmpty(primaryKeyName) &&  // added on 28/01/2021
                                        IsSkipCondition(targetTableName, primaryKeyName, reader))
                                        continue;
                                    // added on 13/10/2019 to avoid records duplications in the "customers" table
                                    if (targetTableName.ToLower() == "customers" && reader["first_name"] != DBNull.Value && reader["last_name"] != DBNull.Value &&
                                        reader["id_num"] != DBNull.Value && reader["id_num"].ToString().Trim().Length != 0 && reader["pasport"] != DBNull.Value &&
                                        reader["pasport"].ToString().Trim().Length != 0)
                                    {
                                        if (!CheckCustomersDataRowDuplication(txtTgtCatalog.Text,
                                            reader["first_name"].ToString(), reader["last_name"].ToString(),
                                            reader["id_num"].ToString(), reader["pasport"].ToString()))
                                        {
                                            DataLayer.SkippedCustomersList.Add(Convert.ToInt32(reader[primaryKeyName]));
                                            continue;
                                        }
                                    }

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;
                                        if (targetTableName.ToLower() == "debits" &&
                                            fields_array[index] == "acc_prime" &&
                                            !is_acc_prime)
                                            continue;
                                        // condition added on 14/04/2022 : ////////////////
                                        if (targetTableName.ToLower() == "managelinerems" && (fields_array[index] == "TimeTable_dline" || fields_array[index] == OLD_CODE_COL))
                                        {
                                            // condition added on 10/05/2022 : ////////////////////
                                            if (fields_array[index] == "TimeTable_dline")
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            else
                                            // end condition added on 10/05/2022 //////////////////
                                                cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[0]] as object);
                                            continue;
                                        }
                                        // end condition added on 14/04/2022 //////////////
                                        string validated = null;
                                        // condition added on 22/03/2021: /////////////// 
                                        if (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field))
                                            typeName = reader[alter_field].GetType().Name;
                                        else
                                            // end condition added on 22/03/2021 ////////////
                                            typeName = (fields_array[index] == "acc_prime") ? "String" : reader[fields_array[index]].GetType().Name;  // added on 20/01/2021; corrected on 26/04/2021

                                        if (fkeysList.Contains(fields_array[index]))
                                        {
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                new_value = DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]);
                                                if (new_value > 0)
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                }
                                                else
                                                {
                                                    // added on 22/02/2022 to correct negative city code: //////// 
                                                    if (targetTableName.ToLower() == "customers" && fields_array[index] == "city_code")
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                        DataLayer.Update_Error_File(string.Format(DataLayer.CITY_CODE_ERROR,
                                                            sourceTableName, fields_array[index], reader[fields_array[index]].ToString()));
                                                    }
                                                    // end added on 22/02/2022 to correct negative city code /////
                                                    else if (colExists || targetTableName.ToLower() == "defaultdistrictforbusinessbranches")  // 2nd condition added on 28/12/2021
                                                    {
                                                        string pTabpKeyName = fields_array[index];
                                                        string primaryTable = DataLayer.GetPrimaryTableName(targetTableName, fields_array[index], ref pTabpKeyName);
                                                        // condition added on 28/12/2021 : ////////
                                                        if (primaryTable.ToLower() == "businessbranches" && pTabpKeyName == "business_branch_code")
                                                        {
                                                            pTabpKeyName = "branch_code";
                                                        }
                                                        // end condition added on 28/12/2021 //////
                                                        new_value = GetNewCodeFromTable(primaryTable, Convert.ToInt32(reader[fields_array[index]]), pTabpKeyName);
                                                        if (new_value > 0)
                                                        {
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                        }
                                                        // condition added on 12/04/2022 : ////////
                                                        else
                                                        {
                                                            if (targetTableName.ToLower() == "timetable" && fields_array[index] != "diarynum")
                                                            {
                                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                                DataLayer.Update_Error_File(DataLayer.GetErrorMessage(TgtDataSource, targetTableName, primaryKeyName, reader[primaryKeyName].ToString(), fields_array[index], reader[fields_array[index]].ToString()));
                                                                continue;
                                                            }
                                                        }
                                                        // end condition added
                                                    }
                                                    if (new_value <= 0 ||  // condition extended on 16/05/2022
                                                        (targetTableName.ToLower() == "managelinerems"  &&
                                                        fields_array[index] == "dline"  &&
                                                        IsPrimaryKeyDuplication(TgtIniCatalog, targetTableName, fields_array[index], new_value))
                                                        ) // end condition extended on 16/05/2022
                                                    {
                                                        skip = true;
                                                        break;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                        else if (targetTableName.ToLower() == "debits" && fields_array[index] == "acc_prime")
                                        {
                                            string param = GetAccPrimeForDebit(int.Parse(reader["line_code"].ToString()), (reader["acc_add"].ToString() ?? string.Empty).Trim());
                                            cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                        }
                                        else if ((targetTableName.ToLower() == "customers" || targetTableName.ToLower() == "debits") && DataLayer.IsSpecialFieldType(targetTableName, fields_array[index], reader[fields_array[index]].ToString(), ref alter_value))
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index], alter_value as object);
                                        }
                                        else if (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field))
                                        {
                                            if (reader[alter_field] != DBNull.Value && reader[alter_field] != null)
                                                cmdTgt.Parameters.AddWithValue(values_array[index], reader[alter_field] as object);
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                        else if (DataLayer.IsSpecialFieldType2(targetTableName, fields_array[index], ref default_value))
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index], default_value as object);
                                        }
                                        else
                                        {
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                //typeName = reader[fields_array[index]].GetType().Name;
                                                string alt_fieldValue = null;   // added on 09/08/2021
                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[fields_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                    {
                                                        // condition added on 23/05/2021 : ////////
                                                        if (targetTableName.ToLower() == "visits" && fields_array[index] == "placement_date")
                                                        {
                                                            DateTime placement_date = DateTime.Parse(reader[fields_array[index]].ToString()).Date;
                                                            TimeSpan placement_time = TimeSpan.Parse(reader["placement_time"].ToString());
                                                            DateTime combinedDT = placement_date.Add(placement_time);
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], combinedDT as object);
                                                        }
                                                        else
                                                            // end condition added on 23/05/2021 //////
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                    }
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                        {
                                                            if (targetTableName.ToLower() == "timetable" && fields_array[index] == "ddate")
                                                            {
                                                                skip = true;
                                                                break;
                                                            }
                                                            // added on 25/04/2022 : //////////////////////////////////
                                                            else if (targetTableName.ToLower() == "visits" && (
                                                                fields_array[index] == "visit_date" ||
                                                                fields_array[index] == "date_actual"))
                                                            {
                                                                object corrected_date = DataLayer.GetCorrectedDate(reader[fields_array[index]].ToString());
                                                                if (corrected_date != null)
                                                                {
                                                                    cmdTgt.Parameters.AddWithValue(values_array[index], corrected_date/* as object*/);
                                                                }
                                                                else
                                                                {
                                                                    skip = true;
                                                                    break;
                                                                }
                                                            }
                                                            // end added on 25/04/2022 ////////////////////////////////
                                                            else if (targetTableName.ToLower() == "delappointments" && fields_array[index] == "ddate")
                                                            {
                                                                StringBuilder sb = new StringBuilder(reader[fields_array[index]].ToString());
                                                                string sdate = sb.Replace("/50", "/20").Replace("/40", "/20").Replace("/30", "/20").ToString();
                                                                //DateTime ddate = DateTime.Parse(sdate).Date;
                                                                //DateTime ddate = Convert.ToDateTime(sdate).Date;
                                                                DateTime ddate = new DateTime();
                                                                if (!DateTime.TryParse(sdate, out ddate))
                                                                {
                                                                    skip = true;
                                                                    break;
                                                                }
                                                                else
                                                                    cmdTgt.Parameters.AddWithValue(values_array[index], ddate as object);
                                                            }
                                                            else
                                                                cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now as object);  // corrected on 13/01/2022
                                                        }
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                // condition added on 09/08/2021 : ////////////////
                                                else if (DataLayer.IsWrongNullableFieldValue(targetTableName, fields_array[index], reader[fields_array[index]].ToString().Trim(), out alt_fieldValue))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], string.IsNullOrEmpty(alt_fieldValue) ? DBNull.Value as object : alt_fieldValue as object);
                                                // end condition added on 09/08/2021 //////////////
                                                else if (targetTableName.ToLower() == "customers" && typeName == "String" &&
                                                    IsCustomersSpecialFields(targetTableName, fields_array[index], reader[fields_array[index]].ToString().Trim(), ref validated))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], string.IsNullOrEmpty(validated) ? DBNull.Value as object : validated as object);
                                                // corrected on 24/02/2022 : //
                                                else if (targetTableName.ToLower() == "visits" && fields_array[index] == "licence")
                                                {
                                                    string param = reader[fields_array[index]].ToString().Trim();
                                                    if (CheckExistsAsForeignKey(param, "licence", "TurnSurgs"))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                }
                                                // added on 24/02/2022 :  /////
                                                else if (targetTableName.ToLower() == "visits" && fields_array[index] == "clinic_code")
                                                {
                                                    int param = Convert.ToInt32(reader[fields_array[index]]);
                                                    if (CheckExistsAsForeignKey(param, "clinic_code", "Clinics"))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                }
                                                // end added on 24/02/2022 ////
                                                else if (targetTableName.ToLower() == "diarys" && fields_array[index] == "form_code")
                                                {
                                                    if (reader[fields_array[index]].ToString().Trim() == string.Empty ||
                                                        reader[fields_array[index]].ToString().Trim() == "0")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    else
                                                    {
                                                        int old_form_code = Convert.ToInt32(reader[fields_array[index]].ToString().Trim());
                                                        int new_form_code = GetNewFormCodeByOldOne(old_form_code);
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], (new_form_code > 0) ? new_form_code as object : DBNull.Value as object);
                                                    }
                                                }
                                                else
                                                {
                                                    if (fields_array[index] == "branch_code" && targetTableName.ToLower() == "visits" && BusinessBranchRecords == 0)
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    else if (fields_array[index] == "isRemoted" && targetTableName.ToLower() == "diarys" &&
                                                        reader[fields_array[index]].ToString() != "y" && reader[fields_array[index]].ToString() != "n")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], "n" as object);
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                }
                                            }
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                {
                                                    if (DataLayer.IsNullableForeignKeyValue(targetTableName, fields_array[index]) ||
                                                        DataLayer.IsNullableSpecialFieldValue(targetTableName, fields_array[index]))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    else
                                                    {   // additions and corrections since 13/06/2021 : /////
                                                        string defaultValue = DataLayer.GetDefaultValue(targetTableName, fields_array[index], typeName);
                                                        //cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], typeName) as object); // corrected on 19/01/2021
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], defaultValue == null ? DBNull.Value as object : defaultValue as Object); // changeded on 13/06/2021
                                                        // end additions and corrections since 13/06/2021 ///
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    // condition added on 28/12/2021 : ////////
                                    if (targetTableName.ToLower() == "defaultdistrictforbusinessbranches" &&
                                        cmdTgt.Parameters.Count > 0 &&
                                        IsRecordDuplicated(targetTableName, fields, values, cmdTgt.Parameters))
                                        skip = true;
                                    // end condition added on 28/12/2021 //////
                                    if (skip)
                                        continue;

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, targetTableName,
                                                rows, records <= 0 ? "rows " : "rows from ",
                                                records <= 0 ? string.Empty : records.ToString());
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                old_code = Convert.ToInt32(reader[primaryKeyName]);
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                    // added on 30/08/2022 : //////////////////////
                                                    if (targetTableName.ToLower() == "visits" && new_code > 0)
                                                    {
                                                        if (reader["firstdebit"] != DBNull.Value && reader["firstdebit"] != null)
                                                        {
                                                            int firstdebit = Convert.ToInt32(reader["firstdebit"]);
                                                            DataLayer.FirstDebitInfo.Add(new_code, firstdebit);
                                                        }
                                                    }
                                                    // end added on 30/08/2022 ////////////////////
                                                }
                                            }
                                        }
                                    }
                                }   // loop by reader.Read()
                                CloseConnection(targetConnection);
                            } // SQL INSERT
                            reader.Close();
                        }   // condition block if reader
                    }

                    if (needIndex && colExists)
                        Dummy();
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }

                    // PART ADDED FOR TEST PURPOSES ONLY : /////
                    int count = DataLayer.CustomerCodes.Count;
                    count = DataLayer.DiaryCodes.Count;
                    count = DataLayer.VisitCodes.Count;
                    count = DataLayer.DebitCodes.Count;
                    count = DataLayer.TimetableCodes.Count;
                    count = DataLayer.DelAppointmentCodes.Count;

                    count = DataLayer.SkippedCustomersList.Count;
                    count = DataLayer.SkippedVisitsList.Count;
                    count = DataLayer.SkippedDebitsList.Count;
                    count = DataLayer.SkippedTimetableList.Count;
                    // END PART ADDED FOR TEST PURPOSES ONLY ///
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }

        // 3
        private bool Append_Table(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText, List<string> foreignKeys, Dictionary<string, string> fieldsMatch)
        {
            bool needIndex = false, colExists = CheckColumnExsistance(/*targetConnection, transaction,*/ targetTableName, OLD_CODE_COL);
            string errorMsg, exception = null, innerException = null,
                default_value = string.Empty, alter_field = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName);
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            string fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists)
                {
                    fields_array[fields_array.Length - 1] = primaryKeyName;
                    needIndex = true;
                }
            }

            int rows = 0, records = 0, old_code = 0, new_value = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021
            bool status = true, skip = false; // added on 31/10/2021
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType  = CommandType.Text;
                cmdSrc.Connection   = sourceConnection;
                cmdSrc.CommandText  = srcCommandText ??
                    string.Format(DataLayer.SELECT_SOURCE_COMMON_FORMAT, sourceTableName) +
                        (string.IsNullOrEmpty(primaryKeyName) ? "" : DataLayer.ORDER_BY + primaryKeyName);

                records = GetRecordsCount(cmdSrc, sourceTableName); // added on 05/01/2022

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader != null && reader.HasRows && !reader.IsClosed)
                        {
                            //records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType  = CommandType.Text;
                                cmdTgt.Connection   = targetConnection;
                                cmdTgt.CommandText  = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;   // added on 31/10/2021

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;
                                        var param = (fieldsMatch.Count > 0 && fieldsMatch.ContainsKey(fields_array[index]) && fieldsMatch.TryGetValue(fields_array[index], out alter_field)) ?
                                                reader[alter_field] : reader[fields_array[index]] as object;
                                        if (foreignKeys.Contains(fields_array[index]))
                                        {
                                            // commented on 31/10/2021 : ////////////////////////////////////
                                            //cmdTgt.Parameters.AddWithValue(values_array[index],
                                            //    (param != DBNull.Value && param != null) ?
                                            //     DataLayer.GetNewCode(Convert.ToInt32(param), targetTableName, fields_array[index]) as object :
                                            //     /*DataLayer.DEFAULT_FKEY_VALUE*/ DBNull.Value as object);
                                            // corrected on 31/10/2021 : ////////////////////////////////////
                                            if (param != DBNull.Value && param != null)
                                            {
                                                new_value = DataLayer.GetNewCode(Convert.ToInt32(param), targetTableName, fields_array[index]);
                                                if (new_value > 0)
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                }
                                                else
                                                {
                                                    if (colExists)
                                                    {
                                                        string pTabpKeyName = fields_array[index];
                                                        string primaryTable = DataLayer.GetPrimaryTableName(targetTableName, fields_array[index], ref pTabpKeyName);
                                                        new_value = GetNewCodeFromTable(primaryTable, Convert.ToInt32(param), pTabpKeyName);
                                                        if (new_value > 0)
                                                        {
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                        }
                                                    }
                                                    if (new_value <= 0)
                                                    {
                                                        skip = true;
                                                        break;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                            // end corrected on 31/10/2021 //////////////////////////////////
                                        }
                                        else
                                        {
                                            if (param != DBNull.Value && param != null)
                                            {
                                                string typeName = param.GetType().Name;

                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(param.ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now);
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                else
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                }
                                            }
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], param.GetType().Name) as object);
                                            }
                                        }
                                    }
                                    // condition added on 31/10/2021 : ////////
                                    if (skip)
                                        continue;
                                    // end condition added on 31/10/2021 //////
                                    //cmdTgt.Transaction = transaction; // commented here on 13/08/2020
                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++; // added here
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, targetTableName,
                                                rows, records <= 0 ? "rows " : "rows from ",
                                                records <= 0 ? string.Empty : records.ToString());
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                old_code = Convert.ToInt32(reader[primaryKeyName]);
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                }
                                            }
                                        }
                                    }
                                }   // end loop by reader.Read()
                                CloseConnection(targetConnection);
                            }
                            reader.Close();
                        } // end condition block if reader
                    }
                    if (needIndex && colExists)
                        Dummy();
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }

        // overloaded function added on 21/01/2021 : ////////////
        // 4
        private bool Append_Table(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText, List<string> auxiliarList, params string[] added_fields)
        {
            bool needIndex = false, colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            string errorMsg, exception = null, innerException = null, typeName = string.Empty,
                default_value = string.Empty, alter_value = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName);   // alter_field = null, 
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            string fields = values.Replace("@", "");
            //string[] fields_array = fields.Split(',');    // commented on 22/04/2021
            // corrected on 22/04/2021 : /////////////
            string[] fields_array = (targetTableName.ToLower() == "surgpay") ?
                fields.Replace("aun", "oun").Split(',') :
                fields.Split(',');
            // end corrected on 22/04/2021 ///////////
            string[] values_array = values.Split(',');

            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists)
                {
                    fields_array[fields_array.Length - 1] = primaryKeyName;
                    needIndex = true;
                }
            }

            int rows = 0, records = 0, aux_code = 0, old_code = 0, new_value = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021
            bool status = true, skip = false;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType  = CommandType.Text;
                cmdSrc.Connection   = sourceConnection;
                cmdSrc.CommandText  = srcCommandText ?? 
                    string.Format(DataLayer.SELECT_SOURCE_COMMON_FORMAT, sourceTableName) +
                        (string.IsNullOrEmpty(primaryKeyName) ? "" : DataLayer.ORDER_BY + primaryKeyName);

                records = GetRecordsCount(cmdSrc, sourceTableName); // added on 05/01/2022

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader != null && reader.HasRows && !reader.IsClosed)
                        {
                            //records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);
                                if (targetTableName.ToLower() == "surgpay")
                                {
                                    int index = cmdTgt.CommandText.IndexOf("percent");
                                    if (index >= 0)
                                    {
                                        cmdTgt.CommandText = cmdTgt.CommandText.Insert(index, "[").Insert(index + "percent".Length + 1, "]");
                                    }
                                }

                                while (reader.Read())
                                {
                                    if (IsSkipCondition(targetTableName, primaryKeyName, reader))
                                        continue;

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;

                                        typeName = reader[fields_array[index]].GetType().Name;  // added on 19/01/2021

                                        if (auxiliarList.Contains(fields_array[index]))
                                        {
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                aux_code = Convert.ToInt32(reader[fields_array[index]]);
                                                new_value = (aux_code == 0) ?
                                                    aux_code :
                                                    DataLayer.GetNewCode(aux_code, targetTableName, fields_array[index]);
                                                cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                        else if (added_fields.Length == 1 && fields_array[index] == added_fields[0])
                                        {
                                            switch (added_fields[0])
                                            {
                                                case "surg_code":
                                                    if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                                    {
                                                        new_value = DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]);
                                                        if (new_value > 0)
                                                        {
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                        }
                                                        else
                                                        {
                                                            if (colExists)
                                                            {
                                                                string pTabpKeyName = fields_array[index];
                                                                string primaryTable = DataLayer.GetPrimaryTableName(targetTableName, fields_array[index], ref pTabpKeyName);
                                                                new_value = GetNewCodeFromTable(primaryTable, Convert.ToInt32(reader[fields_array[index]]), pTabpKeyName);
                                                                if (new_value > 0)
                                                                {
                                                                    cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                                }
                                                            }
                                                            if (new_value <= 0)
                                                            {
                                                                skip = true;
                                                                break;
                                                            }
                                                        }
                                                    }
                                                    else
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    }
                                                    break;
                                            }
                                        } // end of params array of foreign key and special fields checkup block /////
                                        //else if (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field))
                                        //{
                                        //    if (reader[alter_field] != DBNull.Value && reader[alter_field] != null)
                                        //        cmdTgt.Parameters.AddWithValue(values_array[index], reader[alter_field] as object);
                                        //    else
                                        //    {
                                        //        if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                        //            cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                        //        else
                                        //            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                        //    }
                                        //}
                                        //else if (DataLayer.IsSpecialFieldType2(targetTableName, fields_array[index], ref default_value))
                                        //{
                                        //    cmdTgt.Parameters.AddWithValue(values_array[index], default_value as object);
                                        //}
                                        else
                                        {
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[fields_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                        {
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now as object);
                                                        }
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                else
                                                {
                                                    // ADDITIONS AND CORRECTIONS SINCE 07/07/2021 : /////////////////////////////////////////////////
                                                    var param = reader[fields_array[index]];
                                                    if (targetTableName.ToLower() == "surgpay" && fields_array[index] == "level")
                                                        param = DataLayer.GetNewLevel(param.ToString());
                                                    //cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);   // commented on 07/07/2021
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    // END ADDITIONS AND CORRECTIONS SINCE 07/07/2021
                                                }
                                            }
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                // condition added on 08/07/2021 : ///////////////////////////////////////////////////////////// 
                                                else if (targetTableName.ToLower() == "surgpay" && fields_array[index] == "date_actual")
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now as object);
                                                // end condition added on 08/07/2021 ///////////////////////////////////////////////////////////
                                                else
                                                {
                                                    if (DataLayer.IsNullableForeignKeyValue(targetTableName, fields_array[index]) ||
                                                        DataLayer.IsNullableSpecialFieldValue(targetTableName, fields_array[index]))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], typeName) as object);   // corrected on 19/01/2021
                                                }
                                            }
                                        }
                                    }

                                    if (skip)
                                        continue;

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, targetTableName,
                                                rows, records <= 0 ? "rows " : "rows from ",
                                                records <= 0 ? string.Empty : records.ToString());
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                old_code = Convert.ToInt32(reader[primaryKeyName]);
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                }
                                            }
                                        }
                                    }
                                }   // loop by reader.Read()
                                CloseConnection(targetConnection);
                            } // SQL INSERT
                            reader.Close();
                        }   // condition block if reader
                    }
                    if (needIndex && colExists)
                        Dummy();
                    //  AddTemporaryIndex(cmdTgt, targetTableName);
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }

                    // PART ADDED FOR TEST PURPOSES ONLY : /////
                    int count = DataLayer.SurgPayCodes.Count;
                    // END PART ADDED FOR TEST PURPOSES ONLY ///
                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }
        // end overloaded function added on 21/01/2021 //////////
        #endregion _BLOCK_OF_APPENDING_DATA

        #region _BLOCK_OF_UPDATING_DATA
        // 1
        private bool Update_Table(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText, params string[] added_fields)
        {
            // condition added on 28/10/2021 : /////////////////
            if (!CheckUpdateColumnExsistance(sourceTableName))
                return true;
            // end condition added on 28/10/2021 ///////////////
            bool status = true, skip = false, needIndex = false,
                colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            string errorMsg, exception = null, innerException = null, alter_field = null, default_value = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName),
                update = DataLayer.GetUpdatedParametersSet(targetTableName);
            if (!colExists)
            {
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            }
            string fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists)
                {
                    fields_array[fields_array.Length - 1] = string.IsNullOrEmpty(primaryKeyName) ? DataLayer.GetPrimaryKeyColNameByTable(targetTableName) : primaryKeyName;
                    needIndex = true;
                }
            }

            int rows = 0, records = 0, new_value = 0 /*,old_code = 0, new_code = 0*/;
            uint Qty = 0;   // added on 26/01/2021
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText ??
                    string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, primaryKeyName);

                //if (sourceTableName == "timetabrem" && added_fields != null && !string.IsNullOrEmpty(added_fields[0]))
                //    cmdSrc.CommandText += added_fields[0];  // corrected on 25/11/2020

                records = GetRecordsCount(cmdSrc, sourceTableName); // added on 05/01/2022

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader != null && reader.HasRows && !reader.IsClosed)
                        {
                            //records = reader.RecordsAffected;
                            if (targetTableName.ToLower() == "businessbranches")
                                BusinessBranchRecords = records;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                // added on 25/11/2020 ; ////////////////////////////////
                                if (needIndex && !CheckIndexExists(targetTableName, targetTableName) &&
                                    targetTableName.ToLower() != "turnsurgs")   // condition added on 17/02/2022
                                    AddTemporaryIndex(cmdTgt, targetTableName);
                                // end added on 25/11/2020 //////////////////////////////
                                cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, targetTableName, update);

                                while (reader.Read())
                                {
                                    if (targetTableName.ToLower() == "clinics" && reader["clinic_code"] != DBNull.Value)
                                    {
                                        int primary_key_code = Convert.ToInt32(reader["clinic_code"]);
                                        if (IsPrimaryKeyDuplication(txtTgtCatalog.Text, targetTableName, "clinic_code", primary_key_code))
                                            continue;
                                    }
                                    //if (targetTableName.ToLower() == "businessbranches" && reader["branch_code"] != DBNull.Value)
                                    //{
                                    //    int primary_key_code = Convert.ToInt32(reader["branch_code"]);
                                    //    if (IsPrimaryKeyDuplication(txtTgtCatalog.Text, targetTableName, "branch_code", primary_key_code))
                                    //        continue;
                                    //}
                                    if (targetTableName.ToLower() == "turnsurgs" && reader["licence"] != DBNull.Value)
                                    {
                                        string primary_key_code = reader["licence"].ToString().Trim();
                                        if (DataLayer.LicensesList.Contains(primary_key_code))
                                        {
                                            DataLayer.Update_Error_File(string.Format(DataLayer.PKEY_DUPLICATION_ERROR_MSG_FRMT, "licence",
                                                "surgname", (reader["surgname"] == DBNull.Value) ? "" : reader["surgname"].ToString(),
                                                "id_num", (reader["id_num"] == DBNull.Value) ? "NULL" : reader["id_num"].ToString(),
                                                "licence", reader["licence"].ToString(), targetTableName));
                                            continue;
                                        }
                                        else
                                            DataLayer.LicensesList.Add(primary_key_code);
                                        if (IsPrimaryKeyDuplication(txtTgtCatalog.Text, targetTableName, "licence", primary_key_code))
                                            continue;
                                    }

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;
                                        // params array of foreign key and special fields checkup block: /////////////
                                        if (added_fields.Length == 1 && fields_array[index] == added_fields[0])
                                        {
                                            switch (added_fields[0])
                                            {
                                                case "default_district_code":
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value /*null*/);
                                                    break;
                                                case "insur_code":
                                                case "district_code":
                                                case "agent_code":
                                                case "branch_group_code":
                                                case "scope_code":
                                                case "oper_grouprepnum":
                                                case "demographic_code":
                                                case "dline":
                                                    if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                                    {
                                                        // corrected on 28/02/2022 : //////////////
                                                        if (targetTableName.ToLower() == "timetabrems" && fields_array[index] == "dline" && values_array[index].Contains(OLD_CODE_COL))
                                                            new_value = Convert.ToInt32(reader[fields_array[index]]);
                                                        else
                                                        // end corrected on 28/02/2022 ////////////
                                                        // IMPORTANT CORRECTIONS ON 24/07/2022 ////
                                                        {
                                                            new_value = 0;  // reset
                                                            if (colExists)
                                                            {
                                                                string pTabpKeyName = fields_array[index];
                                                                string primaryTable = DataLayer.GetPrimaryTableName(targetTableName, fields_array[index], ref pTabpKeyName);
                                                                new_value = GetNewCodeFromTable(primaryTable, Convert.ToInt32(reader[fields_array[index]]), pTabpKeyName);
                                                                if (new_value > 0)
                                                                {
                                                                    cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                                }
                                                            }
                                                            if (new_value <= 0)
                                                            {
                                                                skip = true;
                                                                break;
                                                            }
                                                        } // end else block
                                                    }
                                                    else
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    }
                                                    break;
                                                case "city_code":   // case corrected significantly on 09/06/2021
                                                    int param = (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                        DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) :
                                                        0;
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], (param > 0) ? param as object : DBNull.Value as object);
                                                    break;
                                                default:
                                                    cmdTgt.Parameters.AddWithValue(values_array[index],
                                                    (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                     GetNewCodeFromTable(targetTableName, Convert.ToInt32(reader[fields_array[index]]), fields_array[index]) as object :
                                                     DataLayer.DEFAULT_FKEY_VALUE as object);
                                                    break;
                                            }
                                        } // end of params array of foreign key and special fields checkup block /////
                                        else if (added_fields.Length > 1 && fields_array[index] == added_fields[1])
                                        {
                                            switch (added_fields[1])
                                            {
                                                case "city_code":   // case corrected significantly on 09/06/2021
                                                    int param = (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null) ?
                                                        DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]) :
                                                        0;
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], (param > 0) ? param as object : DBNull.Value as object);
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            if (targetTableName.ToLower() == "clinics" && fields_array[index] == "city_code")
                                                continue;
                                            var param = (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field)) ?
                                                    DataLayer.GetAlterFieldValue(reader[alter_field], targetTableName, fields_array[index]) /*reader[alter_field]*/ :   // corrected on 24/06/2021
                                                    ((DataLayer.IsSpecialFieldType2(targetTableName, fields_array[index], ref default_value)) ?
                                                    default_value as object :
                                                    reader[fields_array[index]]);
                                            if (param != DBNull.Value && param != null)
                                            {
                                                string typeName = param.GetType().Name;
                                                string alt_fieldValue = null;   // added on 09/08/2021
                                                if (targetTableName.ToLower() == "opers" && fields_array[index] == "timepermit")
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], (int)Convert.ToDateTime(param.ToString()).TimeOfDay.TotalMinutes as object);
                                                else if (targetTableName.ToLower() == "insurers" && fields_array[index] == "selfpay")
                                                {
                                                    param = (param.ToString() == "1" ? "y" : "n");
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                }
                                                else if (targetTableName.ToLower() == "turnsurgs" && fields_array[index] == "licence")
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param.ToString().Trim() as object);
                                                }
                                                // condition added on 09/08/2021 : ////////////////
                                                else if (DataLayer.IsWrongNullableFieldValue(targetTableName, fields_array[index], param.ToString().Trim(), out alt_fieldValue))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], string.IsNullOrEmpty(alt_fieldValue) ? DBNull.Value as object : alt_fieldValue as object);
                                                // end condition added on 09/08/2021 //////////////
                                                else if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[fields_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], (targetTableName.ToLower() == "visits" && fields_array[index] == "visit_date") ? reader["date_actual"] : DateTime.Now);
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                else
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                if (targetTableName.ToLower() == "clinics" && fields_array[index] == "city")
                                                    cmdTgt.Parameters.AddWithValue("@city_code", DataLayer.GetCityCode(param.ToString()) as object);
                                            }
                                            else // if NULL
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], param.GetType().Name) as object);
                                                    if (targetTableName.ToLower() == "clinics" && fields_array[index] == "city")
                                                        cmdTgt.Parameters.AddWithValue("@city_code", DBNull.Value as object);
                                                }
                                            }
                                        }
                                    } // end for

                                    if (skip)
                                        continue;

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {

                                            txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, targetTableName,
                                                rows, records <= 0 ? "rows " : "rows from ",
                                                records <= 0 ? string.Empty : records.ToString()).Replace("Processing", "Updating");
                                            UpdateStatusMonitor();
                                        }
                                        //
                                        // NO NEED TO SAVE RELATION BETWEEN OLD AND NEW CODE
                                        //
                                    }
                                }   // end loop by reader.Read()
                            }
                            CloseConnection(targetConnection);
                        } // end condition block if reader.HasRows()
                        reader.Close();
                    }
                    if (needIndex && colExists)
                        Dummy();
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(2, TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }

                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty, 1); // added on 26/01/2021

            return status;
        }

        // 2
        private bool Update_Table(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText, List<string> fkeysList)
        {
            // condition added on 28/10/2021 : /////////////////
            if (!CheckUpdateColumnExsistance(sourceTableName))
                return true;
            // end condition added on 28/10/2021 ///////////////
            bool status = true, skip = false, needIndex = false,
                colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            string errorMsg, exception = null, innerException = null,
                alter_field = null, default_value = string.Empty, alter_value = string.Empty, typeName = string.Empty, // added on 20/01/2021
                values = DataLayer.GetParametersSet(targetTableName),
                update = DataLayer.GetUpdatedParametersSet(targetTableName);
            if (!colExists)
            {
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            }
            // added on 26/05/2021 : ////////////
            if (targetTableName.ToLower() == "debits" && !is_acc_prime)
                values = values.Replace(string.Format(",@{0}", "acc_prime"), "");
            // end added on 26/05/2021 //////////
            string fields = values.Replace("@", "");

            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');

            if (fields_array[fields_array.Length - 1] == OLD_CODE_COL)
            {
                if (colExists)
                {
                    fields_array[fields_array.Length - 1] = primaryKeyName;
                    needIndex = true;
                }
            }


            int rows = 0, records = 0, new_value = 0;   //old_code, new_code
            uint Qty = 0;   // added on 26/01/2021

            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText ??
                    string.Format(DataLayer.SELECT_SOURCE_COMMON_FORMAT, sourceTableName);

                //records = GetRecordsCount(cmdSrc, sourceTableName); // added on 05/01/2022; TEMPORARY COMMENTED FOR TEST

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader != null && reader.HasRows && !reader.IsClosed)
                        {
                            //records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                // added on 25/11/2020 ; ////////////////////////////////
                                if (needIndex && !CheckIndexExists(targetTableName, targetTableName))
                                    AddTemporaryIndex(cmdTgt, targetTableName);
                                // end added on n25/11/2020 //////////////////////////////
                                cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC, TgtIniCatalog, targetTableName, update);

                                while (reader.Read())
                                {
                                    if (IsSkipCondition(targetTableName, primaryKeyName, reader))
                                        continue;
                                    // added on 13/10/2019 to avoid records duplications in the "customers" table
                                    if (targetTableName.ToLower() == "customers" && reader["first_name"] != DBNull.Value && reader["last_name"] != DBNull.Value &&
                                        reader["id_num"] != DBNull.Value && reader["id_num"].ToString().Trim().Length != 0 && reader["pasport"] != DBNull.Value &&
                                        reader["pasport"].ToString().Trim().Length != 0)
                                    {
                                        if (!CheckCustomersDataRowDuplication(txtTgtCatalog.Text,
                                            reader["first_name"].ToString(), reader["last_name"].ToString(),
                                            reader["id_num"].ToString(), reader["pasport"].ToString()))
                                        {
                                            DataLayer.SkippedCustomersList.Add(Convert.ToInt32(reader[primaryKeyName]));
                                            continue;
                                        }
                                    }

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;
                                        if (targetTableName.ToLower() == "debits" &&
                                            fields_array[index] == "acc_prime" &&
                                            !is_acc_prime)
                                            continue;
                                        string validated = null;
                                        // condition added on 22/03/2021: ///////////////
                                        if (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field))
                                            typeName = reader[alter_field].GetType().Name;
                                        else
                                            // end condition added on 22/03/2021 ////////////
                                            typeName = (fields_array[index] == "acc_prime") ? "String" : reader[fields_array[index]].GetType().Name;    // added on 20/01/2021; corrected on 03/11/2021

                                        if (fkeysList.Contains(fields_array[index]))
                                        {
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                // IMPORTANT CORRECTIONS ON 24/07/2022 : //////////
                                                // condition added on 09/06/2021 :
                                                if (fields_array[index] == "city_code")
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    DataLayer.Update_Error_File(string.Format(DataLayer.CITY_CODE_ERROR,
                                                        sourceTableName, fields_array[index], reader[fields_array[index]].ToString())); // added on 22/02/2022
                                                }
                                                else // condition corrected and extended on 31/10/2021
                                                {
                                                    new_value = 0;  // reset
                                                    if (colExists)
                                                    {
                                                        string pTabpKeyName = fields_array[index];
                                                        string primaryTable = DataLayer.GetPrimaryTableName(targetTableName, fields_array[index], ref pTabpKeyName);
                                                        new_value = GetNewCodeFromTable(primaryTable, Convert.ToInt32(reader[fields_array[index]]), pTabpKeyName);
                                                        if (new_value > 0)
                                                        {
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                        }
                                                    }
                                                    if (new_value <= 0)
                                                    {
                                                        skip = true;
                                                        break;
                                                    }
                                                }   // end else block
                                                // END IMPORTANT CORRECTIONS ON 24/07/2022 ////////
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                        else if (targetTableName.ToLower() == "debits" && fields_array[index] == "acc_prime")
                                        {
                                            string param = GetAccPrimeForDebit(int.Parse(reader["line_code"].ToString()), (reader["acc_add"].ToString() ?? string.Empty).Trim());
                                            cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                        }
                                        else if ((targetTableName.ToLower() == "customers" || targetTableName.ToLower() == "debits") && DataLayer.IsSpecialFieldType(targetTableName, fields_array[index], reader[fields_array[index]].ToString(), ref alter_value))
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index], alter_value as object);
                                        }
                                        else if (DataLayer.IsSpecialFieldType1(targetTableName, fields_array[index], ref alter_field))
                                        {
                                            if (reader[alter_field] != DBNull.Value && reader[alter_field] != null)
                                                cmdTgt.Parameters.AddWithValue(values_array[index], reader[alter_field] as object);
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                        else if (DataLayer.IsSpecialFieldType2(targetTableName, fields_array[index], ref default_value))
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index], default_value as object);
                                        }
                                        else
                                        {
                                            if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                            {
                                                //typeName = reader[fields_array[index]].GetType().Name;
                                                string alt_fieldValue = null;   // added on 09/08/2021
                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[fields_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                    {
                                                        // condition added on 23/05/2021 : ////////
                                                        if (targetTableName.ToLower() == "visits" && fields_array[index] == "placement_date")
                                                        {
                                                            DateTime placement_date = DateTime.Parse(reader[fields_array[index]].ToString()).Date;
                                                            TimeSpan placement_time = TimeSpan.Parse(reader["placement_time"].ToString());
                                                            DateTime combinedDT = placement_date.Add(placement_time);
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], combinedDT as object);
                                                        }
                                                        else
                                                            // end condition added on 23/05/2021 //////
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                    }
                                                    else
                                                    {
                                                        if (!DataLayer.IsNullableDateTimeField(targetTableName, fields_array[index]))
                                                        {
                                                            if (targetTableName.ToLower() == "timetable" && fields_array[index] == "ddate")
                                                            {
                                                                skip = true;
                                                                break;
                                                            }
                                                            // added on 25/04/2022 : //////////////////////////////////
                                                            else if (targetTableName.ToLower() == "visits" && (
                                                                fields_array[index] == "visit_date" ||
                                                                fields_array[index] == "date_actual"))
                                                            {
                                                                object corrected_date = DataLayer.GetCorrectedDate(reader[fields_array[index]].ToString());
                                                                if (corrected_date != null)
                                                                {
                                                                    cmdTgt.Parameters.AddWithValue(values_array[index], corrected_date/* as object*/);
                                                                }
                                                                else
                                                                {
                                                                    skip = true;
                                                                    break;
                                                                }
                                                            }
                                                            // end added on 25/04/2022 ////////////////////////////////
                                                            else if (targetTableName.ToLower() == "delappointments" && fields_array[index] == "ddate")
                                                            {
                                                                StringBuilder sb = new StringBuilder(reader[fields_array[index]].ToString());
                                                                string sdate = sb.Replace("/50", "/20").Replace("/40", "/20").Replace("/30", "/20").ToString();
                                                                DateTime ddate = new DateTime();
                                                                if (!DateTime.TryParse(sdate, out ddate))
                                                                {
                                                                    skip = true;
                                                                    break;
                                                                }
                                                                else
                                                                    cmdTgt.Parameters.AddWithValue(values_array[index], ddate as object);
                                                            }
                                                            else
                                                                cmdTgt.Parameters.AddWithValue(values_array[index], DateTime.Now as object);  // corrected on 13/01/2022
                                                        }
                                                        else
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                // condition added on 09/08/2021 : ////////////////
                                                else if (DataLayer.IsWrongNullableFieldValue(targetTableName, fields_array[index], reader[fields_array[index]].ToString().Trim(), out alt_fieldValue))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], string.IsNullOrEmpty(alt_fieldValue) ? DBNull.Value as object : alt_fieldValue as object);
                                                // end condition added on 09/08/2021 //////////////
                                                else if (targetTableName.ToLower() == "customers" && typeName == "String" &&
                                                    IsCustomersSpecialFields(targetTableName, fields_array[index], reader[fields_array[index]].ToString().Trim(), ref validated))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], string.IsNullOrEmpty(validated) ? DBNull.Value as object : validated as object);
                                                // corrected on 24/02/2022 : //
                                                else if (targetTableName.ToLower() == "visits" && fields_array[index] == "licence")
                                                {
                                                    string param = reader[fields_array[index]].ToString().Trim();
                                                    if (CheckExistsAsForeignKey(param, "licence", "TurnSurgs"))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                }
                                                // added on 24/02/2022 :  /////
                                                else if (targetTableName.ToLower() == "visits" && fields_array[index] == "clinic_code")
                                                {
                                                    int param = Convert.ToInt32(reader[fields_array[index]]);
                                                    if (CheckExistsAsForeignKey(param, "clinic_code", "Clinics"))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                }
                                                // end added on 24/02/2022 ////
                                                else if (targetTableName.ToLower() == "diarys" && fields_array[index] == "form_code")
                                                {
                                                    if (reader[fields_array[index]].ToString().Trim() == string.Empty ||
                                                        reader[fields_array[index]].ToString().Trim() == "0")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    else
                                                    {
                                                        int old_form_code = Convert.ToInt32(reader[fields_array[index]].ToString().Trim());
                                                        int new_form_code = GetNewFormCodeByOldOne(old_form_code);
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], (new_form_code > 0) ? new_form_code as object : DBNull.Value as object);
                                                    }
                                                }
                                                else
                                                {
                                                    if (fields_array[index] == "branch_code" && targetTableName.ToLower() == "visits" && BusinessBranchRecords == 0)
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    else if (fields_array[index] == "isRemoted" && targetTableName.ToLower() == "diarys" &&
                                                        reader[fields_array[index]].ToString() != "y" && reader[fields_array[index]].ToString() != "n")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], "n" as object);
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[fields_array[index]] as object);
                                                }
                                            }
                                            else
                                            {
                                                if (DataLayer.IsNullableNumericField(fields_array[index], targetTableName))
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], 0.00);
                                                else
                                                {
                                                    if (DataLayer.IsNullableForeignKeyValue(targetTableName, fields_array[index]) ||
                                                        DataLayer.IsNullableSpecialFieldValue(targetTableName, fields_array[index]))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                    else
                                                    {   // additions and corrections since 13/06/2021 : /////
                                                        string defaultValue = DataLayer.GetDefaultValue(targetTableName, fields_array[index], typeName);
                                                        //cmdTgt.Parameters.AddWithValue(values_array[index], DataLayer.GetDefaultValue(targetTableName, fields_array[index], typeName) as object); // corrected on 19/01/2021
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], defaultValue == null ? DBNull.Value as object : defaultValue as Object); // changeded on 13/06/2021
                                                        // end additions and corrections since 13/06/2021 ///
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    if (skip)
                                        continue;

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++; // added here
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, targetTableName,
                                                rows, records <= 0 ? "rows " : "rows from ",
                                                records <= 0 ? string.Empty : records.ToString()).Replace("Processing", "Updating");
                                            UpdateStatusMonitor();
                                        }
                                        //
                                        // NO NEED TO SAVE RELATION BETWEEN OLD AND NEW CODE
                                        //
                                    }
                                }   // loop by reader.Read()
                                CloseConnection(targetConnection);
                            } // SQL INSERT
                            reader.Close();
                        }   // condition block if reader
                    }
                    if (needIndex && colExists)
                        Dummy();
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(2, TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }

                    CloseConnection(sourceConnection);
                }
            }
            DataLayer.SetRecordsCount(targetTableName, Qty, 1); // added on 26/01/2021

            return status;
        }

        #endregion _BLOCK_OF_UPDATING_DATA

        // function corrected on 06/09/2022 : /////////////////////////////////////////////////////
        private bool Delete_Table(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText)
        {
            bool status = true,  needIndex = false, skip = false,
                colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            if (!colExists)
                return status;
            // condition added on 23/03/2022 : ///////
            else
                needIndex = true;
            // end condition added on 23/03/2022 /////

            string errorMsg, exception = null, innerException = null;
            int rows = 0, records = 0;  //old_code = 0;    // new_value = 0, new_code
            uint Qty = 0;   // added on 26/01/2021

            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText;

                records = GetRecordsCount(cmdSrc, sourceTableName); // added on 05/01/2022

                //try
                //{
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader != null && reader.HasRows && !reader.IsClosed)
                        {
                            //records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                //cmdTgt.Transaction = transaction;  // moved here on 13/08/2020
                                // ADDED ON 21/03/2022 : /////////////////
                                if (needIndex && !CheckIndexExists(targetTableName, targetTableName) &&
                                   targetTableName.ToLower() != "turnsurgs")
                                    AddTemporaryIndex(cmdTgt, targetTableName);
                                // END ADDED ON 21/03/2022 ///////////////

                                while (reader.Read())
                                {
                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    cmdTgt.CommandText = (targetTableName.ToLower() == "customers") ?
                                    string.Format(DataLayer.GENERIC_SELECT_QUERY,
                                        "cust_num", TgtIniCatalog, targetTableName) :
                                    string.Format(DataLayer.GENERIC_DELETE_QUERY,
                                        TgtIniCatalog, targetTableName);

                                    cmdTgt.Parameters.AddWithValue(OLD_CODE_COL, reader[0] as object);  // corrected on 03/11/2021
                                    if (targetTableName.ToLower() == "customers")
                                    {
                                        int cust_num = GetNewCodeByOldOne(cmdTgt);
                                        if (cust_num == 0 ||
                                            CheckExistsAsForeignKey(cust_num, "cust_num", "Visits") ||
                                            CheckExistsAsForeignKey(cust_num, "cust_num", "TimeTable") ||
                                            CheckExistsAsForeignKey(cust_num, "cust_num", "DelAppointments"))   // added on 27/02/2022
                                        {
                                            skip = true;
                                        }
                                        else
                                        {
                                            cmdTgt.CommandText = string.Format(DataLayer.GENERIC_DELETE_QUERY,
                                                TgtIniCatalog, targetTableName);
                                        }
                                    }

                                    rows++; // moved here on 23/02/2022
                                    if (skip)
                                        continue;

                                    try
                                    {
                                        if (cmdTgt.ExecuteNonQuery() > 0)
                                        {
                                            //rows++; // added here
                                            Qty++;  // added on 26/01/2021
                                                    // added on 30/08/2022 : /////////
                                            if (targetTableName.ToLower() == "debits")
                                            {
                                                DataLayer.DeletedDebits.Add(Convert.ToInt32(reader[0]));
                                            }
                                            // end added on 30/08/2022 ///////
                                            if (rows % 100 == 0)
                                            {
                                                txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, targetTableName,
                                                    rows, records <= 0 ? "rows " : "rows from ",
                                                    records <= 0 ? string.Empty : records.ToString()).Replace("Processing", "Deletion from");
                                                UpdateStatusMonitor();
                                            }
                                            //
                                            // NO NEED TO SAVE RELATION BETWEEN OLD AND NEW CODE
                                            //
                                        }
                                    } // end new try block
                                    catch (OdbcException ex)
                                    {
                                        exception = ex.Message;
                                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                                    }
                                    catch (SqlException ex)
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
                                            errorMsg = DataLayer.GetErrorMessage(3, TgtDataSource, targetTableName, exception, innerException, rows + 1);
                                            //MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                                            DataLayer.Update_Error_File(errorMsg);
                                        }
                                    } // end new catch - finally block
                                }   // end loop by reader.Read()
                            }
                            CloseConnection(targetConnection);
                        } // end condition block if reader.HasRows()
                        reader.Close();
                    }

                    if (needIndex && colExists)
                        Dummy();
                //} // old end try block
                //catch (OdbcException ex)
                //{
                //    exception = ex.Message;
                //    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                //}
                //catch (SqlException ex)
                //{
                //    exception = ex.Message;
                //    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                //}
                //catch (InvalidCastException ex)
                //{
                //    exception = ex.Message;
                //    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                //}
                //catch (Win32Exception ex)
                //{
                //    exception = ex.Message;
                //    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                //}
                //catch (IndexOutOfRangeException ex)
                //{
                //    exception = ex.Message;
                //    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                //}
                //catch (Exception ex)
                //{
                //    exception = ex.Message;
                //    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                //}
                //finally
                //{
                //    if (!string.IsNullOrEmpty(exception))
                //    {
                //        errorMsg = DataLayer.GetErrorMessage(3, TgtDataSource, targetTableName, exception, innerException, rows + 1);
                //        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                //        DataLayer.Update_Error_File(errorMsg);
                //        //CloseConnection(targetConnection);
                //        //CloseConnection(sourceConnection);
                //        status = false;
                //    }
                //    CloseConnection(sourceConnection);
                //}
                CloseConnection(sourceConnection);  // added here on 06/09/2022
            }
            DataLayer.SetRecordsCount(targetTableName, Qty, 2); // added on 26/01/2021

            return status;
        }
        #region _FILE_PROCESSING_BLOCK
        private bool AppendTo_DocumentsStoresTable(string sourceTableName, string targetTableName, string srcPrimaryKey, string primaryKeyName, string srcCommandText, List<string> fkeysList)
        {
            bool status = true, skip = false;
            string errorMsg, exception = null, innerException = null,
                source = DataLayer.GetParametersSet(sourceTableName),
                values = DataLayer.GetParametersSet(targetTableName),
                fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            string[] source_array = source.Split(',');
            byte[] bytData = null;

            int rows = 0, records = 0, new_value = 0, new_code;
            uint Qty = 0;   // added on 26/01/2021

            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText;
                //string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT,
                //(sourceTableName.ToLower() == "answer") ? DataLayer.TAB_ANSWER_FIELDS : DataLayer.TAB_FORM_OUTER_DOC_FIELDS,
                //sourceTableName, DataLayer.ORDER_BY, srcPrimaryKey);
                // added on 25/01/2022 : ///////////////////////
                records = GetRecordsCount(sourceTableName,
                    (sourceTableName.ToLower() == "answer") ?
                        DataLayer.ANSWER_BLOB_RESTRICT :
                        DataLayer.OUTDOC_NAME_RESTRICT);
                // end added on 25/01/2022 /////////////////////

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            if (reader.RecordsAffected != -1)   // condition added on 25/01/2022
                                records = reader.RecordsAffected;

                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    if (IsSkipCondition(sourceTableName, reader))
                                        continue;

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        if (fields_array[index] == "doc_desc" || fields_array[index] == "active")
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index],
                                                (fields_array[index] == "doc_desc") ?
                                                    DocDescriptionCode as object :
                                                    'y' as object);
                                            continue;
                                        }
                                        else if (fields_array[index] == "agree_email")
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index],
                                                (sourceTableName.ToLower() == "form_outer_doc") ?
                                                    reader[source_array[index]] as object :
                                                    'n' as object);
                                            continue;
                                        }
                                        else if (fields_array[index] == "file_extension" && sourceTableName == "answer")
                                        {
                                            cmdTgt.Parameters.AddWithValue(values_array[index], DOC_EXTENSION as object);
                                            continue;
                                        }

                                        if (fkeysList.Contains(fields_array[index]))
                                        {
                                            if (reader[source_array[index]] != DBNull.Value && reader[source_array[index]] != null)
                                            {
                                                new_value = DataLayer.GetNewCode(Convert.ToInt32(reader[source_array[index]]), targetTableName, fields_array[index]);
                                                // condition added on 25/01/2022 : //////////////////////////////////////////////////////////////////////////////////////
                                                if (new_value <= 0)
                                                {
                                                    string refTargetTable = fields_array[index] == "visit_code" ? "Visits" : "Customers";
                                                    new_value = GetNewCodeFromTable(refTargetTable, Convert.ToInt32(reader[source_array[index]]), source_array[index]);
                                                }
                                                // end condition added on 25/01/2022 ////////////////////////////////////////////////////////////////////////////////////
                                                if (new_value > 0)
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                }
                                                else
                                                {
                                                    skip = true;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                        else
                                        {
                                            if (reader[source_array[index]] != DBNull.Value && reader[source_array[index]] != null)
                                            {
                                                string typeName = reader[source_array[index]].GetType().Name;

                                                if (typeName == "DateTime" || typeName == "Date")
                                                {
                                                    if (DataLayer.CheckDateTimeColValue(reader[source_array[index]].ToString(), fields_array[index], sourceTableName, rows + 1))
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[source_array[index]] as object);
                                                    else
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value);
                                                    }
                                                }
                                                else
                                                {
                                                    if (fields_array[index] == "agree_email" && sourceTableName.ToLower() == "answer")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], 'n' as object);
                                                    else if (fields_array[index] == "file_extension" && sourceTableName == "form_outer_doc")
                                                        cmdTgt.Parameters.AddWithValue(values_array[index],
                                                            Path.GetExtension(reader["doc_name"].ToString()).TrimStart(DOT) as object);
                                                    else
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], reader[source_array[index]] as object);
                                                }
                                            }
                                            else
                                            {
                                                cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                            }
                                        }
                                    }

                                    if (skip)
                                        continue;

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++; // added here
                                        Qty++;  // added on 26/01/2021
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, sourceTableName, rows, "rows", "");
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                //SqlConnection auxTargetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;   //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                //cmdAux.Transaction = transaction;
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    // Transfer File, Define Library name
                                                    if (sourceTableName.ToLower() == "answer")
                                                    {
                                                        bytData = (byte[])reader["answer_blob"];
                                                        DocFileTransfer.WriteBinaryFile(new_code, bytData);
                                                    }
                                                    else
                                                    {
                                                        string docName = reader["doc_name"].ToString();
                                                        DocFileTransfer.CopyDocumentFile(new_code, docName);
                                                    }
                                                }
                                                //CloseConnection(auxTargetConnection);
                                            }
                                        }
                                    }
                                }   // end loop by reader.Read()
                                CloseConnection(targetConnection);
                            }
                            reader.Close();
                        }   // end condition block if reader...
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        //CloseConnection(targetConnection);
                        //CloseConnection(sourceConnection);
                        status = false;
                    }
                    //CloseConnection(sourceConnection);
                }
            }
            CloseConnection(sourceConnection);
            DataLayer.SetRecordsCount(targetTableName, Qty);    // added on 26/01/2021

            return status;
        }
        #endregion _FILE_PROCESSING_BLOCK

        #endregion _ADDNEW_UPDATE_DELETE
        #region _ADDITIONAL_DOCUMENT_COPY_BLOCK
        private void txtEmployeesDestinationDirectory_TextChanged(object sender, EventArgs e)
        {
            lblEmployeesDestibationDirError.Visible = string.IsNullOrEmpty(((TextBox)sender).Text) && !optTransferRecords.Checked;   // condition added on 06/04/2021
        }

        private string GetEmployeesPictureSourceDirectory()
        {
            string directory = null, exception = null, errorMsg;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = DataLayer.SELECT_EMPLOYEE_PICTURE_QUERY;
                try
                {
                    var obj = cmdSrc.ExecuteScalar();
                    if (obj != DBNull.Value && obj != null)
                        directory = obj.ToString();
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = string.Format("Failed to read source picture directory:\n {0}", exception);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                    }

                    CloseConnection(sourceConnection);
                }
            }

            return directory;
        }

        // added on 11/07/2021 : ////////////////
        private string GetExternalDocumentsDirectory()
        {
            string directory = null, exception = null, errorMsg;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = DataLayer.SELECT_EXTERNAL_DIRECTORY_QUERY;
                try
                {
                    var obj = cmdSrc.ExecuteScalar();
                    if (obj != DBNull.Value && obj != null)
                        directory = obj.ToString();
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = string.Format("Failed to read source picture directory:\n {0}", exception);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                    }

                    CloseConnection(sourceConnection);
                }
            }

            return directory;
        }
        // end added on 11/07/2021 //////////////

        private bool CopyEmployeesPictures(string sourceTableName = "demographic", string targetTableName = "Employees", string fields = "code, pic_file_name", string primaryKey = "code")
        {
            bool status = true, colExists = CheckColumnExsistance(/*targetConnection, transaction,*/ targetTableName, OLD_CODE_COL);
            if (!Directory.Exists(PicSourceDirectory))
                return false;
            if (!Directory.Exists(PicTargetDirectory))
            {
                Directory.CreateDirectory(PicTargetDirectory);
                if (!Directory.Exists(PicTargetDirectory))
                    return false;
            }

            string errorMsg, exception = null;
            string[] fields_array = fields.Split(',');
            int rows = 0, records = 0, old_code = 0, new_code = 0;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, fields, sourceTableName,
                    " WHERE pic_file_name IS NOT NULL AND length(trim(pic_file_name)) > 0" + DataLayer.ORDER_BY, primaryKey);

                // added on 25/01/2022 : ///////////////////////
                records = GetRecordsCount(sourceTableName, "pic_file_name IS NOT NULL AND length(trim(pic_file_name)) > 0");
                // end added on 25/01/2022 /////////////////////

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            if (reader.RecordsAffected != -1)   // condition added on 25/01/2022
                                records = reader.RecordsAffected;

                            while (reader.Read())
                            {
                                old_code = Convert.ToInt32(reader[fields_array[0].Trim()]);
                                if (DataLayer.EmployeeCodes == null || DataLayer.EmployeeCodes.Count == 0 ||
                                    !DataLayer.EmployeeCodes.ContainsKey(old_code) ||
                                    !DataLayer.EmployeeCodes.TryGetValue(old_code, out new_code) ||
                                    new_code == 0)
                                    new_code = (!colExists) ? 0 : GetNewCodeFromTable(targetTableName, old_code, GEN_CODE_COL);
                                if (new_code <= 0)
                                    continue;
                                string srcFileName = reader[fields_array[1].Trim()].ToString().Trim();
                                if (!string.IsNullOrEmpty(srcFileName))
                                {
                                    string fullSrcFileName = Path.Combine(PicSourceDirectory, srcFileName);
                                    if (File.Exists(fullSrcFileName))
                                    {
                                        string fileExt = Path.GetExtension(srcFileName);
                                        string tgtFileName = string.Format("{0}{1}", new_code, fileExt);
                                        string subfolder = DocFileTransfer.GetNumeratedSubfolderName(new_code);
                                        string fullTgtFileName = Path.Combine(PicTargetDirectory, subfolder, tgtFileName);
                                        if (!Directory.Exists(Path.Combine(PicTargetDirectory, subfolder)))
                                            Directory.CreateDirectory(Path.Combine(PicTargetDirectory, subfolder));
                                        if (DocFileTransfer.CopyDocumentFile(fullSrcFileName, fullTgtFileName))
                                            rows++;
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = (records > 0) ?
                                                string.Format(DataLayer.FILE_PROCESS_STAGE, "Employees Pictures", rows, "files from", records) :
                                                string.Format(DataLayer.FILE_PROCESS_STAGE, "Employees Pictures", rows, "files", "");
                                            UpdateStatusMonitor();
                                        }
                                    }
                                }
                            } // end while block
                        } // end if block
                    } // end using block
                } // end try block
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = string.Format("Failed to copy employee picture file for code {0} in row {1}:\n{2}", old_code, rows + 1, exception);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            } // end using block

            return status;
        }

        private bool ProcessEmployeesPictures(string sourceTableName = "demographic", string targetTableName = "VisitsImages", string fields = "code, pic_file_name", string primaryKeyName = "code")
        {
            bool status = true;
            string srcCommandText;
            LastIndexData lastIndexData;

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
            LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (primaryKeyName == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_PRECISE_QUERY, fields,
                        sourceTableName, primaryKeyName, lastIndexData.last_index,
                        "AND pic_file_name IS NOT NULL AND length(trim(pic_file_name)) > 0", primaryKeyName);
                    status = ProcessEmployeesPictures(sourceTableName, targetTableName, fields, primaryKeyName, srcCommandText);
                }
            }

            return status;
        }

        private bool ProcessEmployeesPictures(string sourceTableName, string targetTableName, string fields, string primaryKeyName, string srcCommandText)
        {
            bool status = true, colExists = CheckColumnExsistance(/*targetConnection, transaction,*/ targetTableName, OLD_CODE_COL);
            if (!Directory.Exists(PicSourceDirectory) || !Directory.Exists(PicTargetDirectory))
                return false;
            if (!DocFileTransfer.CreateDirectory(PicTargetDirectory))
                return false;

            string errorMsg, exception = null;
            string[] fields_array = fields.Split(',');
            int rows = 0, records = 0, old_code = 0, new_code = 0;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = srcCommandText;
                records = GetRecordsCount(cmdSrc, sourceTableName); // added on 25/01/2022

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;

                            while (reader.Read())
                            {
                                old_code = Convert.ToInt32(reader[fields_array[0].Trim()]);
                                if (DataLayer.EmployeeCodes == null || DataLayer.EmployeeCodes.Count == 0 ||
                                    !DataLayer.EmployeeCodes.ContainsKey(old_code) ||
                                    !DataLayer.EmployeeCodes.TryGetValue(old_code, out new_code) ||
                                    new_code == 0)
                                    new_code = (!colExists) ? 0 : GetNewCodeFromTable(targetTableName, old_code, GEN_CODE_COL);
                                if (new_code <= 0)
                                    continue;
                                string srcFileName = reader[fields_array[1].Trim()].ToString().Trim();
                                if (!string.IsNullOrEmpty(srcFileName))
                                {
                                    string fullSrcFileName = Path.Combine(PicSourceDirectory, srcFileName);
                                    if (File.Exists(fullSrcFileName))
                                    {
                                        string fileExt = Path.GetExtension(srcFileName);
                                        string tgtFileName = string.Format("{0}.{1}", new_code, fileExt);
                                        string subfolder = DocFileTransfer.GetNumeratedSubfolderName(new_code);
                                        string fullTgtFileName = Path.Combine(PicTargetDirectory, subfolder, tgtFileName);
                                        if (DocFileTransfer.CopyDocumentFile(fullSrcFileName, fullTgtFileName))
                                            rows++;
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = (records > 0) ?
                                               string.Format(DataLayer.FILE_PROCESS_STAGE, "Employees Pictures", rows, "files from", records) :
                                               string.Format(DataLayer.FILE_PROCESS_STAGE, "Employees Pictures", rows, "files", "");
                                            UpdateStatusMonitor();
                                        }
                                    }
                                }
                            } // end while block
                        } // end if block
                    } // end using block
                } // end try block
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = string.Format("Failed to copy employee picture file for code {0} in row {1}:\n{2}", old_code, rows + 1, exception);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            } // end using block

            return status;
        }

        private bool GetAnswerFlagAndDateParameters(ref string outer_answer, ref DateTime from_date)
        {
            bool status = true;
            string exception = null, errorMsg;
            int records = 0;
            DateTime date = new DateTime();
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = DataLayer.SELECT_GLOBAL_ANSWER_PAR;

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            while (reader.Read())
                            {
                                string par_val =
                                    (reader["par_val"] == DBNull.Value || reader["par_val"] == null) ?
                                    null : reader["par_val"].ToString();

                                if (reader["par_name"].ToString() == "g_out_ans_from")
                                {
                                    if (string.IsNullOrEmpty(par_val) || !DateTime.TryParse(par_val, out date) || date == null)
                                        from_date = new DateTime(1900, 1, 1);
                                    else
                                        from_date = date;
                                }
                                else if (reader["par_name"].ToString() == "g_outer_answer")
                                {
                                    outer_answer = string.IsNullOrEmpty(par_val) ? "n" : par_val;
                                }
                            }
                        }
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = string.Format("Failed to read global parameter data for anwer:\t{0}", exception);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                }
                CloseConnection(sourceConnection);
            }

            return status;
        }

        private bool CopyTo_DocumentsStoresTableByDate(string sourceTableName, string targetTableName, string sourcePrimaryKey, string primaryKeyName, List<string> foreignKeys, DateTime from_date)
        {
            bool status = true;
            string exception = null, errorMsg, remark = null,
                values = DataLayer.GetParametersSet(targetTableName),
                fields = values.Replace("@", ""),
                source = "visit_code,cust_num,remark,createdate";
            int records = 0, rows = 0, answer_code = 0, document_code;
            int? new_visit_code = 0, new_cust_num = 0, new_code = 0;
            uint Qty = 0;
            bool skip;
            string[] source_array = source.Split(',');
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            byte[] bytData = null;
            DateTime create_date = new DateTime();
            object objValue = null;

            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = DataLayer.SELECT_GENERIC_ANSWER_QRY.Replace("\r\n", "");
                // added on 25/01/2022 : ///////////////////////
                records = GetRecordsCount(sourceTableName,
                    (sourceTableName.ToLower() == "answer") ?
                        DataLayer.ANSWER_BLOB_RESTRICT :
                        DataLayer.OUTDOC_NAME_RESTRICT);
                // end added on 25/01/2022 /////////////////////

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            if (reader.RecordsAffected != -1)   // condition added on 25/01/2022
                                records = reader.RecordsAffected;

                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    answer_code = int.Parse((reader[sourcePrimaryKey] as object).ToString());
                                    if (answer_code <= 0)
                                        continue;

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    foreach (string item in source_array)
                                    {
                                        objValue = reader[item] as object;
                                        string parValue = (objValue == DBNull.Value || objValue == null) ?
                                            null : (reader[item] as object).ToString().Trim();
                                        string typeName = reader[item].GetType().Name;
                                        if (foreignKeys.Contains(item))
                                        {
                                            if (!string.IsNullOrEmpty(parValue))
                                            {
                                                new_code = DataLayer.GetNewCode(int.Parse(parValue), targetTableName, item);
                                                if (new_code <= 0)
                                                {
                                                    skip = true;
                                                    break;
                                                }
                                            }
                                            else
                                            {
                                                new_code = null;
                                            }
                                            switch (item)
                                            {
                                                case "visit_code":
                                                    new_visit_code = new_code;
                                                    break;
                                                case "cust_num":
                                                    new_cust_num = new_code;
                                                    break;
                                            }
                                        } // end if by foreingKey
                                        else
                                        {
                                            switch (item)
                                            {
                                                case "createdate":
                                                    if (typeName == "DateTime" || typeName == "Date")
                                                    {
                                                        if (!DataLayer.CheckDateTimeColValue(parValue, item, sourceTableName, rows + 1))
                                                        {
                                                            skip = true;
                                                            break;
                                                        }
                                                        else
                                                            create_date = DateTime.Parse(parValue);
                                                    }
                                                    break;
                                                case "remark":
                                                    remark = (parValue ?? "").Length > 200 ? parValue.Substring(0, 200) : parValue;
                                                    break;
                                            }
                                        }

                                    } // end loop foreach
                                    
                                    if (skip || !GetAnswerBlob(answer_code, sourcePrimaryKey, from_date, create_date, ref bytData) || bytData == null)
                                        continue;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {
                                        switch (fields_array[index])
                                        {
                                            case "visit_code":
                                                objValue = new_visit_code == null ?
                                                    DBNull.Value as object :
                                                    new_visit_code as object;
                                                break;
                                            case "cust_num:":
                                                objValue = new_cust_num == null ?
                                                    DBNull.Value as object :
                                                    new_cust_num as object;
                                                break;
                                            case "remark":
                                                objValue = string.IsNullOrEmpty(remark) ?
                                                    DBNull.Value as object :
                                                    remark as object;
                                                break;
                                            case "addate":
                                                objValue = create_date == null ?
                                                    DBNull.Value as object :
                                                    create_date as object;
                                                break;
                                            case "agree_email":
                                                objValue = 'n' as object;
                                                break;
                                            case "file_extension":
                                                objValue = DOC_EXTENSION as object;
                                                break;
                                            case "doc_desc":
                                                objValue = DocDescriptionCode as object;
                                                break;
                                            case "active":
                                                objValue = 'y' as object;
                                                break;
                                        }
                                        cmdTgt.Parameters.AddWithValue(values_array[index], objValue);
                                    }

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        Qty++;
                                        if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = (records > 0) ?
                                                string.Format(DataLayer.PROCESS_STAGE, sourceTableName, rows, "rows from", records) :
                                                string.Format(DataLayer.PROCESS_STAGE, sourceTableName, rows, "rows", "");
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                document_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out document_code))
                                                {
                                                    // Transfer File, Define Library name
                                                    DocFileTransfer.WriteBinaryFile(document_code, bytData);
                                                }
                                            }
                                        }
                                    }
                                } // end loop while by data reader
                                CloseConnection(targetConnection);
                            } // end using sql command block
                            reader.Close();
                        } // end if by breader.HasRows
                    } // end using data reader block
                } // end try block
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                }
                catch (IndexOutOfRangeException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, string.Empty, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                }
            }
            CloseConnection(sourceConnection);
            DataLayer.SetRecordsCount(targetTableName, Qty);

            return status;
        }

        private bool GetAnswerBlob(int answer_code, string primaryKey, DateTime from_date, DateTime create_date, ref byte[] bytData, string sourceTable = "answer", string fieldName = "answer_blob")
        {
            bool status = true;
            string alterDSN = GetAlterDsnByDate(from_date, create_date);
            string alterConnectionString = string.Format(DataLayer.SRCALT_CONNECTION_STRING_FORMAT, alterDSN);
            string errorMsg, exception = null;

            try
            {
                OdbcConnection alterSourceConnection = GetOpenedOdbcConnection(alterConnectionString, true);
                if (alterSourceConnection == null || alterSourceConnection.State != ConnectionState.Open)
                {
                    status = false;
                    errorMsg = string.Format("Failed to open connection to DSN {0}.", alterDSN);
                    //MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);  // COMMENTED ACCORDING DEMAND OF SHAHAR ON 31/08/2021
                    DataLayer.Update_Error_File(errorMsg);
                    return status;
                }

                using (OdbcCommand cmdSrc = new OdbcCommand())
                {
                    cmdSrc.CommandType = CommandType.Text;
                    cmdSrc.Connection = alterSourceConnection;
                    cmdSrc.CommandText = string.Format(DataLayer.SELECT_GENERIC_SOURCE_QUERY, fieldName, sourceTable, primaryKey, answer_code);

                    object objAnswerBlob = cmdSrc.ExecuteScalar();
                    if (objAnswerBlob == DBNull.Value || objAnswerBlob == null)
                    {
                        bytData = null;
                        status = false;
                    }
                    else
                        bytData = (byte[])objAnswerBlob;
                }
                CloseConnection(alterSourceConnection);
            }
            catch (OdbcException ex)
            {
                exception = ex.Message;
            }
            catch (Exception ex)
            {
                exception = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    errorMsg = string.Format("Failed to read value of answer_blob for answer_code = {0}:\r\n", answer_code);
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }

        private string GetAlterDsnByDate(DateTime from_date, DateTime create_date)
        {
            string Dsn = null;
            if (create_date.Date <= DateTime.MinValue.Date)
                create_date = new DateTime(1900, 1, 1);
            if (create_date.Date >= from_date.Date)
            {
                Dsn = "ANSWER" + create_date.Year.ToString().Trim();
            }
            else
            {
                Dsn = "OLDANSWER";
            }

            return Dsn;
        }
        #endregion _ADDITIONAL_DOCUMENT_COPY_BLOCK

        private void btnDestinationDirectory_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dirDialog = new FolderBrowserDialog())
            {
                dirDialog.Description = "Select destination directory for files transfering";
                dirDialog.ShowNewFolderButton = false;
                if (dirDialog.ShowDialog() == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(dirDialog.SelectedPath))
                        txtDestinationDirectory.Text = dirDialog.SelectedPath;
                }
            }
        }

        private void btnEmployeesDestinationDirectory_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dirDialog = new FolderBrowserDialog())
            {
                dirDialog.Description = "Select destination directory for employees' pictures transfering";
                dirDialog.ShowNewFolderButton = false;
                if (dirDialog.ShowDialog() == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(dirDialog.SelectedPath))
                        txtEmployeesDestinationDirectory.Text = dirDialog.SelectedPath;
                }
            }
        }

        private void btnSourceDirectory_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dirDialog = new FolderBrowserDialog())
            {
                dirDialog.Description = "Select source directory for scanned files transfering";
                dirDialog.ShowNewFolderButton = false;
                if (dirDialog.ShowDialog() == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(dirDialog.SelectedPath))
                        txtSourceDirectory.Text = dirDialog.SelectedPath;
                }
            }
        }

        // added on 24/01/2022 : //////////////////////////////////////////////
        private void btnExtSourceDirectory_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dirDialog = new FolderBrowserDialog())
            {
                dirDialog.Description = "Select source directory for external documents files transfering";
                dirDialog.ShowNewFolderButton = false;
                if (dirDialog.ShowDialog() == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(dirDialog.SelectedPath))
                        txtExtSourceDirectory.Text = dirDialog.SelectedPath;
                }
            }
        }
        // end added on 24/01/2022 /////////////////////////////////////////////
        #region _AUXILIAR_CHECK_BLOCK
        private bool CheckTablesPresence()
        {
            bool status = true;
            string error = null, errorMsg;
            List<string> sourceDbTablesList = new List<string>();
            List<string> targetDbTablesList = new List<string>();
            List<string> sourceTablesList = new List<string>();
            List<string> targetTablesList = new List<string>();
            DataRow[] sourceRows, targetRows;
            if (!GetTablesListFromFile(sourceTablesList, targetTablesList))
                return false;

            try
            {
                using (OdbcConnection srcConn = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    sourceRows = srcConn.GetSchema(OdbcMetaDataCollectionNames.Tables).Select("TABLE_SCHEM = 'Creator'");
                    foreach (DataRow row in sourceRows)
                    {
                        sourceDbTablesList.Add(row["TABLE_NAME"].ToString());
                    }
                    CloseConnection(srcConn);
                }

                using (SqlConnection tgtConn = GetOpenedSqlConnection(TgtConnectionString))
                {
                    targetRows = tgtConn.GetSchema(SqlClientMetaDataCollectionNames.Tables).Select("TABLE_SCHEMA = 'dbo'");
                    foreach (DataRow row in targetRows)
                    {
                        targetDbTablesList.Add(row["TABLE_NAME"].ToString());
                    }
                    CloseConnection(tgtConn);
                }

                status = OnCheckTablesPresence(sourceTablesList, sourceDbTablesList) &&
                            OnCheckTablesPresence(targetTablesList, targetDbTablesList, false);
            }
            catch (OdbcException ex)
            {
                error = ex.Message;
            }
            catch (SqlException ex)
            {
                error = ex.Message;
            }
            catch (IndexOutOfRangeException ex)
            {
                error = ex.Message;
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    errorMsg = string.Format("Failed to check tables presence in Data Base:\n{0}", error);
                    MessageBox.Show(errorMsg, "בדיקת טבלאות לפני הסבה");
                    status = false;
                }
            }

            return status;
        }

        private bool GetTablesListFromFile(List<string> srcTableList, List<string> tgtTableList)
        {
            bool status = true;
            if (File.Exists(TABLE_LIST_FILE))
            {
                string line, error = null, errorMsg;
                int row = 0, srcIndex = LB_ERR, tgtIndex = LB_ERR;
                try
                {
                    using (StreamReader reader = new StreamReader(TABLE_LIST_FILE))
                    {
                        while ((line = reader.ReadLine()) != null)
                        {
                            string[] arr = line.Split(COMMA);
                            if (row == 0)
                            {
                                srcIndex = arr[0].Contains("מקור") ? 0 : 1;
                                tgtIndex = 1 - srcIndex;
                            }
                            else
                            {
                                if (srcIndex != LB_ERR && tgtIndex != LB_ERR)
                                {
                                    srcTableList.Add(arr[srcIndex]);
                                    if (!string.IsNullOrEmpty(arr[tgtIndex]))
                                        tgtTableList.Add(arr[tgtIndex]);
                                }
                            }
                            row++;
                        }
                    }
                }
                catch (FileNotFoundException ex)
                {
                    error = ex.Message;
                }
                catch (IOException ex)
                {
                    error = ex.Message;
                }
                catch (IndexOutOfRangeException ex)
                {
                    error = ex.Message;
                }
                catch (Exception ex)
                {
                    error = ex.Message;
                }
                finally
                {

                    if (!string.IsNullOrEmpty(error))
                    {
                        errorMsg = string.Format("Failed to read file with tables list:\n{0}", error);
                        MessageBox.Show(errorMsg, "בדיקת טבלאות לפני הסבה");
                        status = false;
                    }
                }
            }

            return status;
        }

        private bool OnCheckTablesPresence(List<string> whatToFindList, List<string> whereToFindLoist, bool sourceDb = true)
        {
            bool status = true;
            string errorMsg;

            if (whatToFindList.Count == 0)
            {
                errorMsg = string.Format("Failed to retrieve the list of {0} Data Base Tables",
                    sourceDb ? "Source" : "Target");
                DataLayer.Update_Error_File(errorMsg);
                return false;
            }
            if (whereToFindLoist.Count == 0)
            {
                errorMsg = string.Format("There are no relevant tables in {0} Data Base",
                    sourceDb ? "Source" : "Target");
                DataLayer.Update_Error_File(errorMsg);
                return false;
            }

            int counter = 0;
            StringBuilder sbErrors = new StringBuilder();
            foreach (string item in whatToFindList)
            {
                if (!whereToFindLoist.Contains(item))
                {
                    DataLayer.Update_Error_File(string.Format("Table \"{0}\" does not exist in {1} Data Base", item, sourceDb ? "Source" : "Target"));
                    sbErrors.Append(item).AppendLine();
                    counter++;
                }
            }

            if (sbErrors.Length > 0)
            {
                status = false;
                errorMsg = string.Format("Following table{0} do{1} not exist in {2} Data Base:\n{3}",
                    counter > 1 ? "s" : "",
                    counter > 1 ? "" : "es",
                    sourceDb ? "source" : "target",
                    sbErrors.ToString());
                MessageBox.Show(errorMsg, "בדיקת טבלאות לפני הסבה");
            }

            return status;
        }

        private void Test()
        {
            OdbcConnection testConn = GetOpenedOdbcConnection(SrcConnectionString);
            DataTable testTable = testConn.GetSchema("Tables");
            //EnumerableRowCollection dataRows = testTable.AsEnumerable().Where(r => r.Field<string>("TABLE_TYPE") == "TABLE");
            DataTable tableschema = testConn.GetSchema(OdbcMetaDataCollectionNames.Tables);
            //testTable = testConn.GetSchema(/*OdbcMetaDataCollectionNames.Indexes*/ "Indexes");
            DataRow[] rows = testTable.Select("TABLE_SCHEM = 'Creator'");
            foreach (DataRow row in rows)
            {
                Console.WriteLine(string.Format("TableName: {0}\tTableScema: {1}",
                    row["TABLE_NAME"].ToString(),
                    row["TABLE_SCHEM"].ToString()
                     ));
            }
            Console.WriteLine("TABLES");
            //foreach (DataRow row in testTable.Rows)
            //{
            //    Console.WriteLine(string.Format("TableName: {0}\tTableScema: {1}", 
            //        row["TABLE_NAME"].ToString(),
            //        row["TABLE_SCHEM"].ToString()
            //         ));      
            //}
            EnumerableRowCollection dataRows = testTable.AsEnumerable().Where(r => r.Field<string>("TABLE_TYPE") == "TABLE" && r.Field<string>("TABLE_SCHEM") == "Creator");
            Console.WriteLine("\n******************************\nDATA TABLES");
            foreach (DataRow row in dataRows)
            {
                Console.WriteLine(string.Format("TableName: {0}\tTableScema: {1}",
                    row["TABLE_NAME"].ToString(),
                    row["TABLE_SCHEM"].ToString()
                     ));
            }

            testTable = testConn.GetSchema(OdbcMetaDataCollectionNames.Columns);
            Console.WriteLine("\nCOLUMNS");
            DataRow[] crows = testTable.Select("TABLE_SCHEM = 'Creator'");
            foreach (DataRow row in crows)
            {
                Console.WriteLine(string.Format("TableName: {0}\tColumnName: {1}\tTypeName: {2}\tNullable: {3}\tColumnDef: {4}\tIsNullable: {5}",
                   row["TABLE_NAME"].ToString(),
                   row["COLUMN_NAME"].ToString(),
                   row["TYPE_NAME"].ToString(),
                   row["NULLABLE"].ToString(),
                   row["COLUMN_DEF"].ToString(),
                   row["IS_NULLABLE"].ToString()
                    ));
            }

            //DataTable indexTable = testConn.GetSchema("Indexes");
            Console.WriteLine("\n******************************\nCOLUMNS");
            //foreach (DataRow row in testTable.Rows)
            //{
            //    Console.WriteLine(string.Format("TableName: {0}\tColumnName: {1}\tTypeName: {2}\tNullable: {3}\tColumnDef: {4}\tIsNullable: {5}",
            //        row["TABLE_NAME"].ToString(),
            //        row["COLUMN_NAME"].ToString(),
            //        row["TYPE_NAME"].ToString(),       
            //        row["NULLABLE"].ToString(),
            //        row["COLUMN_DEF"].ToString(),
            //        row["IS_NULLABLE"].ToString()
            //         ));
            //}
            Console.Read();
        }
        #endregion _AUXILIAR_CHECK_BLOCK

        #region _ADDITIONS_AND_UPDATES_OF_INITIAL_CONVERSION
        private bool UpdateDebitsTable(long last_index = 0)
        {
            bool status = true;
            string sourceTableName = "debit", targetTableName = "Debits", primaryKeyName = "line_code",
                   foreignKeyName = "code", answer_status = "answer_status", decoding_type = "decoding_type",
                   progress_status = "progress_status",
                   codeSourceFields = string.Format("{0}, {1}", primaryKeyName, foreignKeyName),
                   dataSourceFields = string.Format("{0}, {1}", answer_status, decoding_type),
                   errorMsg, exception = null;
            int rows = 0, records = 0, line_code = 0, new_line_code, visit_code = 0,
                prev_code = 0, decodingType = 0, progressStatus = 0;
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = (last_index == 0) ?
                    string.Format(DataLayer.GENERIC_SOURCE_SELECTION,
                        codeSourceFields, sourceTableName, DataLayer.ORDER_BY, codeSourceFields) :
                    string.Format(DataLayer.SELECT_NEWADDED_SPECREC_QUERY,
                        codeSourceFields, sourceTableName, primaryKeyName, last_index, codeSourceFields);

                // records = GetRecordsCount(cmdSrc, sourceTableName); // added on 16/02/2022; commented on 28/02/2022

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            if (reader.RecordsAffected != -1)   // condition added on 16/02/2022
                                records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;

                                while (reader.Read())
                                {
                                    line_code = int.Parse(reader[primaryKeyName].ToString());
                                    visit_code = int.Parse(reader[foreignKeyName].ToString());
                                    if (visit_code == prev_code)
                                        continue;
                                    new_line_code = DataLayer.GetNewCode(line_code, targetTableName, primaryKeyName);
                                    if (!GetProgressStatusAndDecodingType(sourceConnection, visit_code, foreignKeyName, dataSourceFields, ref progressStatus, ref decodingType))
                                        continue;

                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();

                                    StringBuilder sbQry = new StringBuilder("SET");
                                    if (progressStatus > 0)
                                    {
                                        sbQry.Append(" progress_status = @progress_status,");
                                        cmdTgt.Parameters.AddWithValue(progress_status, progressStatus as object);
                                    }
                                    if (decodingType > 0)
                                    {
                                        sbQry.Append(" decoding_type = @decoding_type,");
                                        cmdTgt.Parameters.AddWithValue(decoding_type, decodingType as object);
                                    }
                                    if (new_line_code > 0)
                                        cmdTgt.Parameters.AddWithValue(primaryKeyName, new_line_code as object);
                                    else
                                        cmdTgt.Parameters.AddWithValue(OLD_CODE_COL, line_code as object);

                                    cmdTgt.CommandText = string.Format(DataLayer.UPDATE_TARGET_TAB_GENERIC,
                                    TgtIniCatalog, targetTableName, sbQry.ToString().TrimEnd(COMMA) +
                                        ((new_line_code > 0) ?
                                        string.Format(DataLayer.WHERE_GENERIC_FORMAT, primaryKeyName, primaryKeyName) :
                                        string.Format(DataLayer.WHERE_GENERIC_FORMAT, OLD_CODE_COL, OLD_CODE_COL))
                                    );

                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++;
                                        if (rows % 100 == 0)
                                        {
                                            // txtStatus.Text = string.Format(DataLayer.UPDATE_PROCESS_STAGE, targetTableName, rows, "rows from", records);
                                            txtStatus.Text = string.Format(DataLayer.UPDATE_PROCESS_STAGE, targetTableName,
                                                rows, records <= 0 ? "rows " : "rows from ",
                                                records <= 0 ? string.Empty : records.ToString());
                                            UpdateStatusMonitor();
                                        }
                                    }
                                    prev_code = visit_code;
                                }   // end loop by reader.Read()
                            }
                            CloseConnection(targetConnection);
                        } // end condition block if reader.HasRows()
                        reader.Close();
                    }
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                }
                catch (IndexOutOfRangeException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, "", rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                }
            }// end using block
            return status;
        }

        private bool GetProgressStatusAndDecodingType(OdbcConnection sourceConnection, int code, string PKey, string sourceFields, ref int progressStatus, ref int decodingType)
        {
            bool status = true;
            string sourceTableName = "visits", decoding_type, errorMsg, exception = null;
            int records = 0, answer_status = 0;

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType = CommandType.Text;
                cmdSrc.Connection = sourceConnection;
                cmdSrc.CommandText = string.Format(DataLayer.SELECT_GENERIC_SOURCE_QUERY, sourceFields, sourceTableName, PKey, code);

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            while (reader.Read())
                            {
                                answer_status = (reader[0] == DBNull.Value) ? 0 : int.Parse(reader[0].ToString());
                                decoding_type = (reader[1] == DBNull.Value) ? null : reader[1].ToString();
                                if (answer_status == 0 && string.IsNullOrEmpty(decoding_type))
                                    status = false;
                                else
                                {
                                    progressStatus  = DataLayer.GetDebitsProgressStatus(answer_status);
                                    decodingType    = DataLayer.GetDebitsDecodingType(decoding_type);
                                    if (progressStatus == 0 && decodingType == 0)
                                        status = false;
                                }
                            }   // end loop by reader.Read()
                        }
                        reader.Close();
                    } // end condition block if reader.HasRows()
                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                }
                catch (IndexOutOfRangeException ex)
                {
                    exception = ex.Message;
                }
                catch (Exception ex)
                {
                    exception = ex.Message;
                }
                finally
                {
                    if (!string.IsNullOrEmpty(exception))
                    {
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, sourceTableName, exception, "");
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                }
            } // end using block
            return status;
        }

        // ADDED ON 09/06/2021 : //////////////////////////////////////////////////////////////////
        private int GetCityCodeFromTargetDbTable(string cityName, string tableName = "Cities", string field1Name = "city_code", string field2Name = "city_name")
        {
            int code = 0;
            string errorMsg, exception = null;
            // added for correction purposes on 15/06/2021 : ////
            if (cityName.Contains('\''))
                cityName = cityName.Replace('\'', '\"');
            // end added for correction purposes on 15/06/2021 //
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
            try
            {
                using (SqlCommand cmdTgt = new SqlCommand())
                {
                    cmdTgt.CommandType = CommandType.Text;
                    cmdTgt.Connection = targetConnection;
                    cmdTgt.CommandText = string.Format(DataLayer.SPECIAL_TARGET_SELECTION, field1Name, TgtIniCatalog, tableName, field2Name, cityName/*, field2Name, cityName*/);   // extended for test on 13/06/2021
                    object objCode = cmdTgt.ExecuteScalar();
                    code = (objCode == DBNull.Value || objCode == null) ? 0 : Convert.ToInt32(objCode);
                    // added on 10/06/2021 for test purposes only : ///////////
                    if (code != 0 && !DataLayer.DbFoundCityCodesList.ContainsKey(cityName))
                        DataLayer.DbFoundCityCodesList.Add(cityName, code);
                    // end added on 10/06/2021 for test purposes only /////////
                    CloseConnection(targetConnection);
                }
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
            }
            catch (InvalidCastException ex)
            {
                exception = ex.Message;
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
            }
            catch (Exception ex)
            {
                exception = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    errorMsg = DataLayer.GetErrorMessage(TgtDataSource, tableName, exception, "");
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);

                    code = 0;
                }
            }

            return code;
        }
        // END ADDED ON 09/06/2021 ////////////////////////////////////////////////////////////////
        // ADDED ON 22/06/2021 : //////////////////////////////////////////////////////////////////
        private bool CheckCpt4CodesTable()
        {
            bool status = true;
            Cpt4CodesList = new List<int>();
            string errorMsg, exception = null;
            string targetTableName = "Cpt4Codes", fieldName = "cpt4_code";
            int code = 0;
            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);

            try
            {
                using (SqlCommand cmdTgt = new SqlCommand())
                {
                    cmdTgt.CommandType = CommandType.Text;
                    cmdTgt.Connection = targetConnection;
                    cmdTgt.CommandText = string.Format(DataLayer.SELECT_TARGET_SPECIF_FORMAT, fieldName, TgtIniCatalog, targetTableName, string.Empty);
                    using (SqlDataReader reader = cmdTgt.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            while (reader.Read())
                            {
                                if (reader[fieldName] != DBNull.Value && reader[fieldName] != null)
                                {
                                    code = Convert.ToInt32(reader[fieldName]);
                                    if (code > 0 && !Cpt4CodesList.Contains(code))
                                    {
                                        Cpt4CodesList.Add(code);
                                    }
                                }
                            }
                        }
                        reader.Close();
                    }
                    CloseConnection(targetConnection);
                }
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
            }
            catch (InvalidCastException ex)
            {
                exception = ex.Message;
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
            }
            catch (Exception ex)
            {
                exception = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(exception))
                {
                    errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, "");
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }

        private bool OnCopyTableItemsTable(string sourceTableName, string targetTableName, string primaryKeyName, string srcCommandText = "")
        {
            bool status = true, skip = false,
                colExists = CheckColumnExsistance(targetTableName, OLD_CODE_COL);
            string errorMsg, exception = null, innerException = null,
                srcPrimaryKeyName = "completion_code", srcFormItemName = "completion_name",
                values = DataLayer.GetParametersSet(targetTableName);
            if (!colExists)
                values = values.Replace(string.Format(",@{0}", OLD_CODE_COL), "");
            string fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');

            int rows = 0, records = 0, old_code = 0, new_code;
            uint Qty = 0;
            var param = new object();
            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);

            using (OdbcCommand cmdSrc = new OdbcCommand())
            {
                cmdSrc.CommandType  = CommandType.Text;
                cmdSrc.Connection   = sourceConnection;
                cmdSrc.CommandText  = (!string.IsNullOrEmpty(srcCommandText)) ? srcCommandText : 
                    string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, 
                        sourceTableName, DataLayer.ORDER_BY, srcPrimaryKeyName);

                try
                {
                    using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                    {
                        if (reader.HasRows && !reader.IsClosed)
                        {
                            records = reader.RecordsAffected;
                            SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                            using (SqlCommand cmdTgt = new SqlCommand())
                            {
                                cmdTgt.CommandType = CommandType.Text;
                                cmdTgt.Connection = targetConnection;
                                cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                while (reader.Read())
                                {
                                    if (cmdTgt.Parameters.Count > 0)
                                        cmdTgt.Parameters.Clear();
                                    skip = false;

                                    for (int index = 0; index < fields_array.Length; index++)
                                    {   // added on 13/08/2020 : /////////////
                                        if (values_array[index].Contains(OLD_CODE_COL) && !colExists)
                                            continue;
                                        switch (fields_array[index])
                                        {
                                            case "active":
                                                param = "y";
                                                break;
                                            case "formItemName":
                                                param = reader[srcFormItemName].ToString();
                                                break;
                                            case "tableCode":
                                                param = GetTableCode(reader[srcFormItemName].ToString());  // ???
                                                break;
                                            case "old_code":
                                                old_code = Convert.ToInt32(reader[srcPrimaryKeyName]);
                                                param = old_code;
                                                break;
                                        }
                                        cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                    } // end for

                                    // added on 18/12/2019 : //
                                    if (skip)
                                        continue;
                                    // end added on 18/12/2019

                                    //cmdTgt.Transaction = transaction; //commented here on 13/08/2020
                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                    {
                                        rows++; // added here
                                        Qty++;    // added on 26/01/2021
                                                      if (rows % 100 == 0)
                                        {
                                            txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, targetTableName, rows, "rows from", records);
                                            UpdateStatusMonitor();
                                        }

                                        if (!string.IsNullOrEmpty(primaryKeyName))
                                        {
                                            using (SqlCommand cmdAux = new SqlCommand())
                                            {
                                                cmdAux.CommandType = CommandType.Text;
                                                cmdAux.Connection = targetConnection; //auxTargetConnection;
                                                cmdAux.CommandText = DataLayer.SELECT_IDENTITY;
                                                new_code = 0;
                                                if (int.TryParse(cmdAux.ExecuteScalar().ToString(), out new_code))
                                                {
                                                    DataLayer.SavePrimaryKeyRelation(old_code, new_code, targetTableName);
                                                }
                                            }
                                        }
                                    }
                                }   // end loop by reader.Read()
                            }
                            CloseConnection(targetConnection);
                        } // end condition block if reader.HasRows()
                        reader.Close();
                    }

                }
                catch (OdbcException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (SqlException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (InvalidCastException ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (Win32Exception ex)
                {
                    exception = ex.Message;
                    innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                }
                catch (IndexOutOfRangeException ex)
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
                        errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                        MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                        DataLayer.Update_Error_File(errorMsg);
                        status = false;
                    }
                    CloseConnection(sourceConnection);
                }
            }

            return status;
        }
        // END ADDED ON 22/06/2021 ////////////////////////////////////////////////////////////////
        // ADDED ON 22/09/2021 ////////////////////////////////////////////////////////////////////
        private bool AppendToEmployeeOpersTable()
        {
            string sourceTableName  = "t_worker_oper";
            string targetTableName  = "EmployeeOpers";
            string selectedFieldSet = "worker_code, oper_code";
            string srcCommandText   = string.Format("SELECT * FROM Creator.{0} WHERE worker_code > :worker_code OR oper_code > :oper_code ORDER BY {1}", sourceTableName, selectedFieldSet);
            
            List<string> foreignKeys = new List<string>()
            {
                "worker_code",
                "oper_code"
            };

            int max_worker_code = 0, max_oper_code = 0;
            foreach (string item in foreignKeys)
            {
                switch (item)
                {
                    case "worker_code":
                        max_worker_code = GetLastIndex("demographic", "code");
                        break;
                    case "oper_code":
                        max_oper_code   = GetLastIndex("toper", "oper_code");
                        break;
                }
            }

            return OnAppendToEmployeeOpersTable(sourceTableName, targetTableName, srcCommandText, foreignKeys, max_worker_code, max_oper_code);
        }

        private bool OnAppendToEmployeeOpersTable(string sourceTableName, string targetTableName, string srcCommandText, List<string> foreignKeys, int max_worker_code, int max_oper_code)
        {
            bool status = true, skip = false;
            string errorMsg, exception = null, innerException = null, typeName = string.Empty,
                values = DataLayer.GetParametersSet(targetTableName),
                fields = values.Replace("@", "");
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            int rows = 0, records = 0, new_value = 0;

            OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString);
            if (sourceConnection != null && sourceConnection.State == ConnectionState.Open)
            {
                using (OdbcCommand cmdSrc = new OdbcCommand())
                {
                    cmdSrc.CommandType = CommandType.Text;
                    cmdSrc.Connection = sourceConnection;
                    cmdSrc.CommandText = srcCommandText;
                    cmdSrc.Parameters.AddWithValue(foreignKeys.ToArray()[0], max_worker_code as object);
                    cmdSrc.Parameters.AddWithValue(foreignKeys.ToArray()[1], max_oper_code as object);

                    try
                    {
                        using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                        {
                            if (reader.HasRows && !reader.IsClosed)
                            {
                                records = reader.RecordsAffected;
                                SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                                using (SqlCommand cmdTgt = new SqlCommand())
                                {
                                    cmdTgt.CommandType = CommandType.Text;
                                    cmdTgt.Connection = targetConnection;
                                    cmdTgt.CommandText = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                    while (reader.Read())
                                    {
                                        if (cmdTgt.Parameters.Count > 0)
                                            cmdTgt.Parameters.Clear();
                                        skip = false;
                                        for (int index = 0; index < fields_array.Length; index++)
                                        {
                                            typeName = reader[fields_array[index]].GetType().Name;
                                            if (foreignKeys.Contains(fields_array[index]))
                                            {
                                                if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                                {
                                                    new_value = DataLayer.GetNewCode(Convert.ToInt32(reader[fields_array[index]]), targetTableName, fields_array[index]);
                                                    if (new_value > 0)
                                                    {
                                                        cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                    }
                                                    else // condition added on 03/01/2022
                                                    {
                                                        string pTabpKeyName = fields_array[index];
                                                        string primaryTable = DataLayer.GetPrimaryTableName(targetTableName, fields_array[index], ref pTabpKeyName);
                                                        new_value = GetNewCodeFromTable(primaryTable, Convert.ToInt32(reader[fields_array[index]]), pTabpKeyName);
                                                        if (new_value > 0)
                                                        {
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], new_value as object);
                                                        }
                                                        else
                                                        {
                                                            skip = true;
                                                            break;
                                                        }
                                                    }   // end condition added on 03/01/2022
                                                }
                                                else
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                }
                                            }
                                            else
                                            {
                                                if (reader[fields_array[index]] != DBNull.Value && reader[fields_array[index]] != null)
                                                {
                                                    if (typeName == "TimeSpan")
                                                    {
                                                        if (targetTableName.ToLower() == "employeeopers" && fields_array[index] == "timepermit")
                                                        {
                                                            TimeSpan time = TimeSpan.Parse(reader[fields_array[index]].ToString());
                                                            int param = Convert.ToInt32(time.TotalMinutes);
                                                            cmdTgt.Parameters.AddWithValue(values_array[index], param as object);
                                                        }
                                                    }
                                                }
                                                else
                                                {
                                                    cmdTgt.Parameters.AddWithValue(values_array[index], DBNull.Value as object);
                                                }
                                            } // end else
                                        } // end loop for
                                        if (skip)
                                            continue;
                                        if (cmdTgt.ExecuteNonQuery() > 0)
                                        {
                                            rows++;
                                            if (rows % 100 == 0)
                                            {
                                                txtStatus.Text = string.Format(DataLayer.PROCESS_STAGE, targetTableName, rows, "rows from", records);
                                                UpdateStatusMonitor();
                                            }
                                        }
                                    } // end loop while by reader
                                } // end SQL Command block
                                CloseConnection(targetConnection);
                            } // end if Reader has rows block
                        } // end of ODBC Data Reader block
                    } // try block
                    catch (OdbcException ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (SqlException ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (InvalidCastException ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (Win32Exception ex)
                    {
                        exception = ex.Message;
                        innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
                    }
                    catch (IndexOutOfRangeException ex)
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
                            errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                            MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                            DataLayer.Update_Error_File(errorMsg);
                            status = false;
                        }
                    } // end try/catch block
                } // end block ODBC Command
                CloseConnection(sourceConnection);
            } // end block IF by connection

            return status;
        }

        // added on 13/04/2022 : ////////////////
        private bool AppendToDiaryRemarks()
        {
            string sourceTableName = "diaryremark";
            string targetTableName = "DiaryRemarks";
            string selectedFieldSet = "diaryremark_diarynum, diaryremark_date";
            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, selectedFieldSet);

            return OnAppendToDiaryRemarks(sourceTableName, targetTableName, selectedFieldSet, srcCommandText);
        }

        private bool OnAppendToDiaryRemarks(string sourceTableName, string targetTableName, string selectedFieldSet, string srcCommandText)
        {
            bool status = true, skip = false;
            int diarynum = 0, diarynum_prev = 0, new_code = 0, records = 0, rows = 0;
            string errorMsg, exception = null, innerException = null,
                values = DataLayer.GetParametersSet(targetTableName),
                fields = values.Replace("@", ""), text = string.Empty, 
                primaryTable = "Diarys", pTabpKeyName = "diarynum";
            string[] fields_array = fields.Split(',');
            string[] values_array = values.Split(',');
            DateTime date = new DateTime();
            List<string> existedKeysList = GetExistedKeysList(targetTableName, selectedFieldSet);
            var param = new object();

            try
            {
                using (OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (sourceConnection != null && sourceConnection.State == ConnectionState.Open)
                    {
                        using (OdbcCommand cmdSrc = new OdbcCommand())
                        {
                            cmdSrc.CommandType = CommandType.Text;
                            cmdSrc.Connection = sourceConnection;
                            cmdSrc.CommandText = srcCommandText;

                            using (OdbcDataReader reader = cmdSrc.ExecuteReader())
                            {
                                if (reader.HasRows && !reader.IsClosed)
                                {
                                    records = reader.RecordsAffected;
                                    using (SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString))
                                    {
                                        if (targetConnection != null && targetConnection.State == ConnectionState.Open)
                                        {
                                            using (SqlCommand cmdTgt = new SqlCommand())
                                            {
                                                cmdTgt.CommandType  = CommandType.Text;
                                                cmdTgt.Connection   = targetConnection;
                                                cmdTgt.CommandText  = string.Format(DataLayer.INSERT_TARGET_COMMON_FORMAT, TgtIniCatalog, targetTableName, fields, values);

                                                while (reader.Read())
                                                {
                                                    if (cmdTgt.Parameters.Count > 0)
                                                        cmdTgt.Parameters.Clear();
                                                    skip = false;

                                                    foreach (string field in fields_array)
                                                    {
                                                        switch (field)
                                                        {
                                                            case "diaryremark_diarynum":
                                                                diarynum = Convert.ToInt32(reader[field]);
                                                                break;
                                                            case "diaryremark_date":
                                                                date = Convert.ToDateTime(reader[field]).Date;
                                                                break;
                                                            case "diaryremark_text":
                                                                text = reader[field].ToString();
                                                                break;
                                                        } // end swicth block
                                                    } // end foreach block #1

                                                    if (diarynum != diarynum_prev)
                                                    {
                                                        new_code = GetNewCodeFromTable(primaryTable, diarynum, pTabpKeyName);
                                                        if (new_code <= 0)
                                                        {
                                                            skip = true;
                                                            break;
                                                        }
                                                    }

                                                    diarynum_prev = diarynum;

                                                    if (existedKeysList.Contains(string.Format("{0};{1}", new_code.ToString(), date.ToShortDateString())))
                                                    {
                                                        continue;
                                                    }

                                                    foreach (string field in values_array)
                                                    {
                                                        switch (field)
                                                        {
                                                            case "@diaryremark_diarynum":
                                                                param = new_code;
                                                                break;
                                                            case "@diaryremark_date":
                                                                param = date;
                                                                break;
                                                            case "@diaryremark_text":
                                                                param = text;
                                                                break;
                                                            case "@old_code":
                                                                param = diarynum;
                                                                break;
                                                        } // end case block

                                                        cmdTgt.Parameters.AddWithValue(field, param as object);
                                                    } // end foreach block #2

                                                    //diarynum_prev = diarynum;

                                                    if (skip)
                                                        continue;
                                                    if (cmdTgt.ExecuteNonQuery() > 0)
                                                    {
                                                        rows++;
                                                        if (rows % 100 == 0)
                                                        {
                                                            txtStatus.Text = string.Format(DataLayer.UPDATES_STAGE, targetTableName, rows, "rows from", records);
                                                            UpdateStatusMonitor();
                                                        }
                                                    }
                                                } // end using while by reader block
                                            } // end using sql command block
                                            CloseConnection(targetConnection);
                                        } // end if by sql connection block
                                    } // end using sql connection block
                                } // end if by reader block
                            } // end using odbc data reader block
                        } // end using odbc command block
                        CloseConnection(sourceConnection);
                    } // end if by connection block
                } // end using odbc connection block
            } // end try block
            catch (OdbcException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (InvalidCastException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (IndexOutOfRangeException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows + 1);
                    MessageBox.Show(errorMsg, DataLayer.TRANSFER_ERROR);
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            } // end try/catch block

            return status;
        }

        private List<string> GetExistedKeysList(string targetTableName, string selectedFieldSet)
        {
            List<string> list = null; // new List<string>();
            string errorMsg, exception = null, innerException = null;
            string tgtCommandText = string.Format(DataLayer.GENERIC_TARGET_SELECTION, selectedFieldSet, TgtIniCatalog, targetTableName, DataLayer.ORDER_BY, selectedFieldSet);
            int rows = 0;

            try
            {
                using (SqlConnection conn = GetOpenedSqlConnection(TgtConnectionString))
                {
                    using (SqlCommand cmdTgt = new SqlCommand())
                    {
                        cmdTgt.CommandType  = CommandType.Text;
                        cmdTgt.Connection   = conn;
                        cmdTgt.CommandText  = tgtCommandText;

                        using (SqlDataReader reader = cmdTgt.ExecuteReader())
                        {
                            if (reader.HasRows && !reader.IsClosed)
                            {
                                list = new List<string>();
                                while (reader.Read())
                                {
                                    rows++;
                                    list.Add(string.Format("{0};{1}", 
                                        reader[0].ToString(), 
                                        Convert.ToDateTime(reader[1]).ToShortDateString()));
                                }
                            }
                        }
                    }
                    CloseConnection(conn);
                }
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (InvalidCastException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (Win32Exception ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (IndexOutOfRangeException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(TgtDataSource, targetTableName, exception, innerException, rows);
                    DataLayer.Update_Error_File(errorMsg);
                }
            } // end try/catch block

            return list;
        }

        private bool ProcessManageLineRems()
        {
            bool status = true;
            string sourceTableName  = "managelinerem";
            string targetTableName  = "ManageLineRems";
            string primaryKeyName   = "";
            LastIndexData lastIndexData;

            List<string> foreignKeys = new List<string>()
            {
                "dline",
                "diary_num"
            };

            string srcCommandText = string.Format(DataLayer.SELECT_SOURCE_SPECIF_FORMAT, DataLayer.ASTERISK, sourceTableName, DataLayer.ORDER_BY, foreignKeys[0]);

            if (LastIndexDataList.Count > 0 && LastIndexDataList.ContainsKey(sourceTableName) &&
                 LastIndexDataList.TryGetValue(sourceTableName, out lastIndexData))
            {
                if (foreignKeys[0] == lastIndexData.pk_field_name)
                {
                    srcCommandText = string.Format(DataLayer.SELECT_NEWADDED_RECORDS_QUERY,
                        sourceTableName, foreignKeys[0], lastIndexData.last_index, foreignKeys[0]);
                    status = Append_Table(sourceTableName, targetTableName, primaryKeyName, srcCommandText, foreignKeys);
                }
            }

            return status;
        }
        // end added on 13/04/2022 //////////////

        private int GetLastIndex(string table_name, string pk_field_name, string aux_table_name = "auxtab_last_indices", string last_index_field_name = "last_index")
        {
            int ret = 0;
            string errorMsg, exception = null, innerException = null;

            try
            {
                using (OdbcConnection conn = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        using (OdbcCommand cmd = new OdbcCommand())
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection  = conn;
                            cmd.CommandText = string.Format(
                                "SELECT {0} FROM Creator.{1} WHERE table_name = '{2}' AND pk_field_name = '{3}'",
                                last_index_field_name, aux_table_name, table_name, pk_field_name);

                            var result = cmd.ExecuteScalar();
                            ret = (result == null || result == DBNull.Value) ? 0 : Convert.ToInt32(result);
                        }
                        CloseConnection(conn);
                    }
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to extract last index {0} for table '{1}' ",
                        pk_field_name, table_name), exception, innerException);
                    MessageBox.Show(errorMsg, "Last index definition");
                    DataLayer.Update_Error_File(errorMsg);
                    ret = 0;
                }
            }

            return ret;
        }
        // END ADDED ON 22/09/2021 ////////////////////////////////////////////////////////////////
        // ADDED ON 27/09/2021 ////////////////////////////////////////////////////////////////////
        private int GetTableCode(string tableName, string searchInTableName = "TableLists", string searchInFieldName = "formTableName", string resultInFieldName = "formTableCode")
        {
            int ret = 0;
            if (tableName.Contains("השלמה"))
                tableName = "השלמת";
            string exception = null, innerException = null, errorMsg;

            try
            {
                using (SqlConnection tgtConn = GetOpenedSqlConnection(TgtConnectionString))
                {
                    if (tgtConn != null && tgtConn.State == ConnectionState.Open)
                    {
                        using (SqlCommand cmdTgt = new SqlCommand())
                        {
                            cmdTgt.CommandType = CommandType.Text;
                            cmdTgt.Connection = tgtConn;
                            cmdTgt.CommandText = string.Format(DataLayer.SPECIAL_TARGET_SELECTION, resultInFieldName, TgtIniCatalog, searchInTableName, searchInFieldName, tableName);

                            var result = cmdTgt.ExecuteScalar();
                            ret = (result == null || result == DBNull.Value) ?
                                0 : Convert.ToInt32(result);
                        }
                        CloseConnection(tgtConn);
                    }
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to extract data {0} for table '{1}' ",
                        resultInFieldName, searchInTableName), exception, innerException);
                    // MessageBox.Show(errorMsg, "Last index definition");
                    DataLayer.Update_Error_File(errorMsg);
                    ret = 0;
                }
            }

            if (ret == 0)
            {
                switch (tableName)
                {
                    case "סיבה להפסקת המאמץ":
                        ret = 71;
                        break;
                    case "Imaging":
                        ret = 72;
                        break;
                    case "Protocol":
                        ret = 73;
                        break;
                    case "Provocation":
                        ret = 74;
                        break;
                    case "Radioisotope":
                        ret = 75;
                        break;
                    case "א.ק.ג במנוחה":
                        ret = 76;
                        break;
                    case "אקג בסיום הבדיקה":
                        ret = 77;
                        break;
                    case "אבחנה מוקדמת":
                        ret = 78;
                        break;
                    case "טיפול תרופתי":
                        ret = 79;
                        break;
                    case "מאמץ":
                        ret = 80;
                        break;
                    case "מנוחה":
                        ret = 81;
                        break;
                    case "המלצות נוספות":
                        ret = 95;
                        break;
                    case "סיבת הפניה":
                        ret = 114;
                        break;
                    default:
                        ret = 4;
                        break;
                }
            }

            return ret;
        }
        // END ADDED ON 27/09/2021 ////////////////////////////////////////////////////////////////
        #endregion _ADDITIONS_AND_UPDATES_OF_INITIAL_CONVERSION
        // ADDED ON 28/12/2021 ///////////////////////////////////////////////////////////////////
        #region _ADDITIONS_FOR_DELTA
        private bool IsRecordDuplicated(string targetTableName, string fieldSet, string valueSet, SqlParameterCollection parameters)
        {
            bool status = false;
            int count = 0;
            string errorMsg, exception = null, innerException = null;
            string[] fields = fieldSet.Split(COMMA);
            string[] values = valueSet.Split(COMMA);
            StringBuilder sbQuery = new StringBuilder();
            sbQuery.AppendFormat(DataLayer.SQLSRVR_COUNT_SELECTION_QUERY,
                DataLayer.ASTERISK, TgtIniCatalog, targetTableName);
            sbQuery.Append(" WHERE ");
            for (int index = 0; index < fields.Length; index++)
            {
                sbQuery.AppendFormat("{0} = {1}", fields[index], values[index]);
                if (index == 0)
                    sbQuery.Append(" AND ");
            }
            try
            {
                SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString);
                using (SqlCommand cmdTgt = new SqlCommand())
                {
                    cmdTgt.CommandType = CommandType.Text;
                    cmdTgt.Connection = targetConnection;
                    cmdTgt.CommandText = sbQuery.ToString();
                    foreach (SqlParameter parameter in parameters)
                    {
                        cmdTgt.Parameters.AddWithValue(parameter.ParameterName, parameter.Value);
                    }
                    count = int.Parse(cmdTgt.ExecuteScalar().ToString());
                    if (count > 0)
                        status = true;
                }
                CloseConnection(targetConnection);
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to check duplicated record in the table '{0}'", targetTableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }

        // function added on 05/01/2022 : ////////////
        private int GetRecordsCount(OdbcCommand cmd, string tableName)
        {
            int recordsCount = -1;
            string errorMsg, exception = null, innerException = null;

            try
            {
                DataTable dataTable = new DataTable();
                if (dataTable != null)
                {
                    using (OdbcDataAdapter adapter = new OdbcDataAdapter(cmd))
                    {
                        if (adapter != null)
                        {
                            adapter.Fill(dataTable);
                            recordsCount = dataTable.Rows.Count;
                        }
                    }
                }
                else
                {
                    DataSet dataSet = new DataSet();
                    if (dataSet != null)
                    {
                        using (OdbcDataAdapter adapter = new OdbcDataAdapter(cmd))
                        {
                            if (adapter != null)
                            {
                                adapter.Fill(dataSet);
                                recordsCount = dataSet.Tables[0].Rows.Count;
                            }
                        }
                    }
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to get records count of affected rows in the table '{0}'", tableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    recordsCount = -1;
                }
            }

            return recordsCount;
        }
        // end function added on 05/01/2022 //////////

        // overloaded function added on 25/01/2022 ///
        private int GetRecordsCount(string tableName, string statement)
        {
            int recordsCount = -1;
            string errorMsg, exception = null, innerException = null;

            try
            {
                using (OdbcConnection connection = GetOpenedOdbcConnection(SrcConnectionString))
                {
                    if (connection != null && connection.State == ConnectionState.Open)
                    {
                        using (OdbcCommand cmd = new OdbcCommand())
                        {
                            cmd.CommandType = CommandType.Text;
                            cmd.Connection  = connection;
                            cmd.CommandText = string.Format(DataLayer.GENERIC_COUNT_QUERY, tableName, statement);

                            recordsCount = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                        CloseConnection(connection);
                    }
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to get records count of affected rows in the table '{0}'", tableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "FILES TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    recordsCount = -1;
                }
            }

            return recordsCount;
        }
        // end overloaded function added on 25/01/2022

            // overloaded function added on 12/01/2022 ///
        private int GetRecordsCount(SqlCommand cmd, string tableName)
        {
            int recordsCount = -1;
            string errorMsg, exception = null, innerException = null;

            try
            {
                DataTable dataTable = new DataTable();
                if (dataTable != null)
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        if (adapter != null)
                        {
                            adapter.Fill(dataTable);
                            recordsCount = dataTable.Rows.Count;
                        }
                    }
                }
                else
                {
                    DataSet dataSet = new DataSet();
                    if (dataSet != null)
                    {
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            if (adapter != null)
                            {
                                adapter.Fill(dataSet);
                                recordsCount = dataSet.Tables[0].Rows.Count;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to get records count of affected rows in the table '{0}'", tableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    recordsCount = -1;
                }
            }

            return recordsCount;
        }
        // end overloaded function added on 12/01/2022

        // function added on 11/01/2022 : /////////////////////////////////////////////////////////
        private bool SpecialDeleteTable(string sourceTableName, string targetTableName, string keyName)
        {
            bool status = true;
            List<int> CodesList = GetCodesList(sourceTableName, targetTableName, keyName);
            if (CodesList == null || CodesList.Count == 0)
                return status;

            status = OnSpecialDeleteTable(CodesList, targetTableName);
            CodesList.Clear();
            //CodesList = null;

            return status;
        }

        // OVERLOADED FUNCTION ADDED ON 30/05/2022 : ///////////////////////////////////////////////////
        private bool SpecialDeleteTable(string targetTableName, string keyName)
        {
            bool status = true;
            List<int> CodesList = GetCodesList(targetTableName, keyName);
            if (CodesList == null || CodesList.Count == 0)
                return status;

            status = OnSpecialDeleteTable(CodesList, targetTableName, keyName);
            CodesList.Clear();
            //CodesList = null;

            return status;
        }
        // END OVERLOADED FUNCTION ADDED ON 30/05/2022 /////////////////////////////////////////////////

        private List<int> GetCodesList(string sourceTableName, string targetTableName, string keyName, string old_code = OLD_CODE_COL)
        {
            List<int> codesList = new List<int>();
            string errorMsg, exception = null, innerException = null,
                where = string.Format(" WHERE {0} IS NOT NULL", old_code);  // added on 23/03/2022
            int count = 0, records = 0,  code = 0;
        
            try
            {
                using (SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString))
                {
                    using (SqlCommand cmdTgt = new SqlCommand())
                    {
                        cmdTgt.CommandType  = CommandType.Text;
                        cmdTgt.Connection   = targetConnection;
                        cmdTgt.CommandText  = string.Format(DataLayer.GENERIC_TARGET_SELECTION, old_code, TgtIniCatalog, targetTableName, where + DataLayer.ORDER_BY, old_code); // corrected on 23/03/2022


                        records = GetRecordsCount(cmdTgt, targetTableName); // reader.RecordsAffected;

                        using (SqlDataReader reader = cmdTgt.ExecuteReader())
                        {
                            if (reader.HasRows && !reader.IsClosed)
                            {
                                using (OdbcConnection sourceConnection = GetOpenedOdbcConnection(SrcConnectionString))
                                {
                                    using (OdbcCommand cmdSrc = new OdbcCommand())
                                    {
                                        cmdSrc.CommandType = CommandType.Text;
                                        cmdSrc.Connection = sourceConnection;
                                        cmdSrc.CommandText = string.Format(DataLayer.SPECIAL_COUNT_SELECTION_QUERY, DataLayer.ASTERISK, sourceTableName, keyName, keyName);

                                        while (reader.Read())
                                        {
                                            if (cmdSrc.Parameters.Count > 0)
                                                cmdSrc.Parameters.Clear();

                                            if (reader[OLD_CODE_COL] == DBNull.Value || reader[OLD_CODE_COL] == null)
                                                continue;
                                            code = int.Parse(reader[OLD_CODE_COL].ToString());
                                            cmdSrc.Parameters.AddWithValue(keyName, code as object);
                                            count = int.Parse(cmdSrc.ExecuteScalar().ToString());
                                            if (count == 0)
                                                codesList.Add(code);
                                        }
                                    }
                                    CloseConnection(sourceConnection);
                                }
                            }
                        }
                    }
                    CloseConnection(targetConnection);
                }
            }
            catch (SqlException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to delete records from the table '{0}'", targetTableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    codesList = null;
                }
            }

            return codesList;
        }

        // OVERLOADED FUNCTION ADDED ON 30/05/2022 : ///////////////////////////////////////////////////
        private List<int> GetCodesList(string targetTableName, string keyName)
        {
            List<int> codesList = new List<int>();
            string errorMsg, exception = null, innerException = null, mainTargetTable = null;
            int key_code = -1, records = 0, code = 0;

            switch (targetTableName.ToLower())
            {
                case "timetabrems":
                    mainTargetTable = "TimeTable";
                    break;
                default:
                    mainTargetTable = string.Empty;
                    break;
            }

            try
            {
                using (SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString))
                {
                    using (SqlCommand cmdTgt = new SqlCommand())
                    {
                        cmdTgt.CommandType  = CommandType.Text;
                        cmdTgt.Connection   = targetConnection;
                        cmdTgt.CommandText  = string.Format(DataLayer.GENERIC_TARGET_SELECTION, keyName, TgtIniCatalog, targetTableName, DataLayer.ORDER_BY, keyName);

                        records = GetRecordsCount(cmdTgt, targetTableName); // reader.RecordsAffected;

                        using (SqlDataReader reader = cmdTgt.ExecuteReader())
                        {
                            if (reader.HasRows && !reader.IsClosed)
                            {
                                using (SqlCommand cmdTgtAux = new SqlCommand())
                                {
                                    cmdTgtAux.CommandType   = CommandType.Text;
                                    cmdTgtAux.Connection    = targetConnection;
                                    cmdTgtAux.CommandText   = string.Format(DataLayer.SELECT_AUXILIARY_KEYDUP_QRY_FORMAT, keyName, TgtIniCatalog, mainTargetTable, keyName, keyName);

                                    while (reader.Read())
                                    {
                                        if (cmdTgtAux.Parameters.Count > 0)
                                            cmdTgtAux.Parameters.Clear();

                                        code = int.Parse(reader[keyName].ToString());
                                        cmdTgtAux.Parameters.AddWithValue(keyName, code as object);

                                        var column = cmdTgtAux.ExecuteScalar();
                                        key_code = -1;
                                        if (column == null || column == DBNull.Value || 
                                            !int.TryParse(column.ToString(), out key_code) || key_code <= 0)
                                        {
                                            codesList.Add(code);
                                        }
                                    } // end while by reader
                                } // end using by cmdTgtAux
                            } // end if by reader
                        } // end using by reader
                    } // end using by sqlCommand
                    CloseConnection(targetConnection);
                } // end using by SqlConnection
            } // end try block
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to delete records from the table '{0}'", targetTableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    codesList = null;
                }
            }

            return codesList;
        }
        // END OVERLOADED FUNCTION ADDED ON 30/05/2022 /////////////////////////////////////////////////

        private bool OnSpecialDeleteTable(List<int> CodesList, string targetTableName, string keyName = OLD_CODE_COL)
        {
            bool status = true;
            string errorMsg, exception = null, innerException = null;
            int rows = 0;

            try
            {
                using (SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString))
                {
                    using (SqlCommand cmdTgt = new SqlCommand())
                    {
                        cmdTgt.CommandType  = CommandType.Text;
                        cmdTgt.Connection   = targetConnection;
                        // extended / corrected on 30/05/2022 : ////////////////////////////////////////////////////////////
                        cmdTgt.CommandText  = (keyName == OLD_CODE_COL) ? 
                            string.Format(DataLayer.GENERIC_DELETE_QUERY, TgtIniCatalog, targetTableName) :
                            string.Format(DataLayer.SPECIAL_DELETE_QUERY, TgtIniCatalog, targetTableName, keyName, keyName);
                        // end extended / corrected on 30/05/2022 //////////////////////////////////////////////////////////
                        foreach (int code in CodesList)
                        {
                            if (cmdTgt.Parameters.Count > 0)
                                cmdTgt.Parameters.Clear();

                            cmdTgt.Parameters.AddWithValue(keyName, code as object);
                            rows = cmdTgt.ExecuteNonQuery();
                        }
                    }
                    CloseConnection(targetConnection);
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to delete records from the table '{0}'", targetTableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    status = false;
                }
            }

            return status;
        }
        // end function added on 11/01/2022 ///////////////////////////////////////////////////////
        // functions added on 22/02/2022 //////////////////////////////////////////////////////////
        private int GetNewCodeByOldOne(SqlCommand cmdTgt)
        {
            int new_code = 0;
            string errorMsg, exception = null, innerException = null;

            try
            {
                var value = cmdTgt.ExecuteScalar();
                new_code = (value == DBNull.Value || value == null) ? 0 : Convert.ToInt32(value);
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage("Failed to define new code by old code",
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                    new_code = 0;
                }
            }

            return new_code;
        }

        private bool CheckExistsAsForeignKey(int code, string fieldName, string targetTableName)
        {
            bool exist = false;
            int count = 0;
            string errorMsg, exception = null, innerException = null;

            try
            {
                using (SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString))
                {
                    using (SqlCommand cmdTgt = new SqlCommand())
                    {
                        cmdTgt.CommandType = CommandType.Text;
                        cmdTgt.Connection = targetConnection;
                        cmdTgt.CommandText = string.Format(DataLayer.SPECIAL_COUNT_QUERY, fieldName, TgtIniCatalog, targetTableName, fieldName, fieldName);

                        if (cmdTgt.Parameters.Count > 0)
                            cmdTgt.Parameters.Clear();

                        cmdTgt.Parameters.AddWithValue(fieldName, code as object);
                        var value = cmdTgt.ExecuteScalar();
                        count = (value == DBNull.Value || value == null) ? 0 : Convert.ToInt32(value);
                        exist = (count > 0);
                    }
                    CloseConnection(targetConnection);
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to find records in the table '{0}'", targetTableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                }
                if (exist)
                {
                    DataLayer.Update_Error_File(
                        string.Format("Failed to delete record with {0} = {1} from the table 'Customers' beacuse this value exists as foreign key in the table {2}",
                        fieldName, code, targetTableName));
                }
            }

            return exist;
        }
        // end function added on 22/02/2022 ///////////////////////////////////////////////////////
        // overloaded function added on 24/02/2022 : //////////////////////////////////////////////
        private bool CheckExistsAsForeignKey(string param, string fieldName, string targetTableName)
        {
            bool exist = false;
            int count = 0;
            string errorMsg, exception = null, innerException = null;

            try
            {
                using (SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString))
                {
                    using (SqlCommand cmdTgt = new SqlCommand())
                    {
                        cmdTgt.CommandType = CommandType.Text;
                        cmdTgt.Connection = targetConnection;
                        cmdTgt.CommandText = string.Format(DataLayer.SPECIAL_COUNT_QUERY, fieldName, TgtIniCatalog, targetTableName, fieldName, fieldName);

                        if (cmdTgt.Parameters.Count > 0)
                            cmdTgt.Parameters.Clear();

                        cmdTgt.Parameters.AddWithValue(fieldName, param as object);
                        var value = cmdTgt.ExecuteScalar();
                        count = (value == DBNull.Value || value == null) ? 0 : Convert.ToInt32(value);
                        exist = (count > 0);
                    }
                    CloseConnection(targetConnection);
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to find records in the table '{0}'", targetTableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                }
                if (exist)
                {
                    DataLayer.Update_Error_File(
                        string.Format("Failed to delete record with {0} = {1} from the table 'Customers' beacuse this value exists as foreign key in the table {2}",
                        fieldName, param, targetTableName));
                }
            }

            return exist;
        }
        // end overloaded function added on 24/02/2022 ////////////////////////////////////////////
        // added on 04/08/2020 : ////////////////
        ///<summary>
        /// Create Dictionary of correspondence between old and new code in Debits table 
        ///</summary>
        private void UpdateDebitCodesDict()
        {
            string targetTableName = "Debits", fieldset = "line_code,old_code";
            string exception = null, innerException = null, errorMsg;
            string[] fields = fieldset.Split(COMMA);
            string where = string.Format(" WHERE {0} IS NOT NULL", fields[1]);  // added on 30/08/2022
            int old_code, new_code;

            if (DataLayer.DebitCodes.Count > 0)
                DataLayer.DebitCodes.Clear();

            try
            {
                using (SqlConnection targetConnection = GetOpenedSqlConnection(TgtConnectionString))
                {
                    using (SqlCommand cmdTgt = new SqlCommand())
                    {
                        cmdTgt.CommandType = CommandType.Text;
                        cmdTgt.Connection = targetConnection;
                        cmdTgt.CommandText = string.Format(DataLayer.GENERIC_TARGET_SELECTION, fieldset, TgtIniCatalog, targetTableName, where + DataLayer.ORDER_BY, fields[0]);

                        using (SqlDataReader reader = cmdTgt.ExecuteReader())
                        {
                            if (reader.HasRows && !reader.IsClosed)
                            {
                                while (reader.Read())
                                {
                                    old_code = Convert.ToInt32(reader[fields[0]]);
                                    new_code = Convert.ToInt32(reader[fields[1]]);

                                    DataLayer.DebitCodes.Add(old_code, new_code);
                                }
                            }
                            reader.Close();
                        }
                    }
                    CloseConnection(targetConnection);
                }
            }
            catch (SqlException ex)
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
                    errorMsg = DataLayer.GetErrorMessage(string.Format("Failed to find records in the table '{0}'", targetTableName),
                        TgtDataSource, exception, innerException);
                    MessageBox.Show(errorMsg, "DELTA TRANSFER ERROR");
                    DataLayer.Update_Error_File(errorMsg);
                }
            }
        }
        // end added on 04/08/2020 ///////////////
        #endregion _ADDITIONS_FOR_DELTA
        // END ADDED ON 28/12/2021 ////////////////////////////////////////////////////////////////         
    }
}
