using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedToMedTranslator
{
    class TablesStatus
    {
        public static bool Insurers_Copied { get; set; }
        public static bool InsurerDistricts_Copied { get; set; }
        public static bool InsurerBranches_Copied { get; set; }
        public static bool Statuses_Copied { get; set; }
        public static bool Employees_Copied { get; set; }
        public static bool EmployeesOccupation_Copied { get; set; }   // added on 16/12/2019

        public static bool Customers_Copied { get; set; }
        public static bool MedicalSheets_Copied { get; set; }// added on 14/06/2021
        // added on 26/05/2021 : ////////////////
        public static bool SecurityQuestions_Copied { get; set; }
        public static bool CustSecurityAnswers_Copied { get; set; }
        // end added on 26/05/2021 //////////////

        public static bool Departments_Copied { get; set; }
        public static bool Specializations_Copied { get; set; }
        public static bool Rooms_Copied { get; set; }
        public static bool Diarys_Copied { get; set; }

        public static bool Clinics_Copied { get; set; }
        public static bool TurnSurgs_Copied { get; set; }
        public static bool ReasonVisits_Copied { get; set; }
        public static bool ArriveSources_Copied { get; set; }
        public static bool Targets_Copied { get; set; }
        public static bool CustVerification_Copied { get; set; }
        public static bool Visits_Copied { get; set; }

        public static bool CommonTables_Copied { get; set; }
        public static bool Opers_Copied { get; set; }
        public static bool PriceGroups_Copied { get; set; }

        public static bool Debits_Copied { get; set; }
        public static bool Timetable_Copied { get; set; }
        public static bool TimetabRem_Copied { get; set; }   // added on 17/12/2019
        public static bool DelAppointments_Copied { get; set; }
        public static bool DelReasons_Copied { get; set; }

        public static bool BusinessBranchGroupes_Copied { get; set; }
        public static bool BusinessBranches_Copied { get; set; }
        public static bool MainPriceList_Copied { get; set; }

        public static bool FreeOpers_Copied { get; set; }
        public static bool Scopes_Copied { get; set;  }
        public static bool Groups_Copied { get; set; }
        public static bool SelfPaymentForDebit_Copied { get; set; }

        public static bool ConvCodes_Copied { get; set; }

        public static bool Cities_Updated { get; set; }

      //public static bool CustomersTable_Corrected { get; set; }   // added on 26/05/2020; removed on 09/08/2021
      //public static bool BusinessBranches_Corrected { get; set; } // added on 24/06/2020; removed on 09/08/2021
      //public static bool Diarys_Corrected { get; set; }           // added on 08/07/2020; removed on 09/08/2021
      //public static bool Insurers_Corrected { get; set; }         // added on 09/07/2020; removed on 09/08/2021
      //public static bool TimeTable_Corrected { get; set; }        // added on 09/08/2020; removed on 09/08/2021
      //public static bool Employees_Corrected { get; set; }        // added on 29/12/2020; removed on 09/08/2021
        public static bool VisitsTable_Corrected { get; set; }      // added on 26/05/2020

        public static bool DocumentsStores_Copied { get; set; }     // added on 01/04/2020
        public static bool Doc_ReferObl_Copied { get; set; }        // added on 05/08/2020
        public static bool Doc_ScanPict_Copied { get; set; }        // added on 05/08/2020

        public static bool FormTypes_Copied { get; set; }           // added on 20/09/2020

        public static bool SurgPay_Copied { get; set; }             // added on 21/01/2021
        public static bool QuantitiesPriceList_Copied { get; set; } // added on 21/01/2021
        public static bool DefaultDistrictForBusinessBranches_Copied { get; set; }  // added on 28/01/2021
        public static bool Employees_Pictures_Copied { get; set; }  // added on 06/04/2021

        public static bool Cpt4Codes_Copied { get; set; }       // added on 17/06/2021
        public static bool TableItems_Copied { get; set; }      // added on 17/06/2021
        public static bool EmployeeOpers_Copied { get; set; }   // added on 20/09/2021
        public static bool SimpleTableListMammography_Copied { get; set; }  // added on 19/10/2021

        // added on 10/04/2022 : ///////////////////////////////
        public static bool DiaryRemarks_Copied { get; set; }
        public static bool ManageLineRems_Copied { get; set; }
        // added on 10/04/2022 /////////////////////////////////

        internal protected static void PreinitAuxiliaryParameters()
        {
            Insurers_Copied         = false;
            InsurerDistricts_Copied = false;
            InsurerBranches_Copied  = false;
            Statuses_Copied         = false;
            Employees_Copied        = false;
            EmployeesOccupation_Copied  = false;    // added on 16/12/2019       
            Customers_Copied        = false;
            MedicalSheets_Copied    = false;        // added on 14/06/2021
            // added on 26/05/2021 : ////////////
            SecurityQuestions_Copied    = false;
            CustSecurityAnswers_Copied  = false;
            // end added on 26/05/2021 //////////

            Departments_Copied      = false;
            Specializations_Copied  = false;
            Rooms_Copied            = false;
            Diarys_Copied           = false;

            Clinics_Copied          = false;
            TurnSurgs_Copied        = false;
            ReasonVisits_Copied     = false;
            ArriveSources_Copied    = false;
            Targets_Copied          = false;
            CustVerification_Copied = false;

            CommonTables_Copied     = false;
            Opers_Copied            = false;
            PriceGroups_Copied      = false;

            Debits_Copied           = false;
            Visits_Copied           = false;
            Timetable_Copied        = false;
            TimetabRem_Copied       = false;  // added on 17/12/2019

            DelAppointments_Copied  = false;
            DelReasons_Copied       = false;

            BusinessBranchGroupes_Copied    = false;
            BusinessBranches_Copied = false;
            MainPriceList_Copied    = false;

            FreeOpers_Copied        = false;
            Scopes_Copied           = false;
            Groups_Copied           = false;
            SelfPaymentForDebit_Copied  = false;
            ConvCodes_Copied        = false;

            //BusinessBranches_Corrected  = false;  // added on 24/06/2020; removed on 09/08/2021
            //Diarys_Corrected    = false;          // added on 08/07/2020; removed on 09/08/2021
            //Insurers_Corrected = false;           // added on 09/07/2020; removed on 09/08/2021
            //TimeTable_Corrected = false;          // added on 09/08/2020; removed on 09/08/2021
            //Employees_Corrected = false;          // added on 28/12/2020; removed on 09/08/2021
            VisitsTable_Corrected = false;        // added on 26/05/2020

            DocumentsStores_Copied = false;        // added on 01/04/2020
            Doc_ReferObl_Copied = false;            // added on 05/08/020
            Doc_ScanPict_Copied = false;            // added on 05/08/2020
            FormTypes_Copied    = false;            // added on 29/09/2020
            SurgPay_Copied      = false;            // added on 21/01/2021
            QuantitiesPriceList_Copied  = false;    // added on 21/01/2021
            DefaultDistrictForBusinessBranches_Copied = false;  // added on 28/01/2021
            Employees_Pictures_Copied   = false;    // added on 06/04/2021

            Cpt4Codes_Copied     = false;    // added on 17/06/2021
            TableItems_Copied    = false;    // added on 17/06/2021
            EmployeeOpers_Copied = false;   // added on 20/09/2021
            SimpleTableListMammography_Copied = false;      // added on 19/10/2021

            Cities_Updated       = false;

            // added on 10/04/2022 : ////////////
            DiaryRemarks_Copied = false;
            ManageLineRems_Copied = false;
            // end added on 10/04/2022 //////////
        }
    }
}
