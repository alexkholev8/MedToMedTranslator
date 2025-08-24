using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace MedToMedTranslator
{
    class DataLayer
    {
        #region _DEFINITIONS
        // constants definition:
        internal protected static readonly string PKEY_DUPLICATION_ERROR_MSG_FRMT   = "Primary key \"{0}\" duplication error for {1} = {2}, {3} = {4}, {5} = {6}: \nRecord with this primary key value number already exists in the table \"{7}\"";
        internal protected static readonly string PKEY_MINIMUM_SELECTION_QUERY      = "SELECT MIN({0}) FROM Creator.{1}";
        internal protected static readonly string PKEY_MAXIMUM_SELECTION_QUERY      = "SELECT MAX({0}) FROM {1}.dbo.{2}";   // added on 06/08/2020
        internal protected static readonly string TABLE_CHECK_UPDATE_ERROR_MESSAGE  = "Failed to check or/and update source table \"{0}\"";
        internal protected static readonly string GENERIC_COUNT_SELECTION_QUERY     = "SELECT COUNT({0}) FROM Creator.{1}";
        internal protected static readonly string SQLSRVR_COUNT_SELECTION_QUERY     = "SELECT COUNT({0}) FROM {1}.dbo.{2}"; // added on 01/07/2020
        internal protected static readonly string SELECT_VALUES_LIST_FORMAT         = "SELECT LIST (DISTINCT {0} ORDER BY {1}) FROM Creator.{2}";
        internal protected static readonly string SELECT_EMPLOYEE_PICTURE_QUERY     = "SELECT par_val FROM Creator.t_parameter WHERE par_name = 'picture' and par_group = 'system'";
        internal protected static readonly string SELECT_EXTERNAL_DIRECTORY_QUERY   = "SELECT par_val FROM Creator.t_parameter WHERE par_name = 'g_put_doc_lib' and par_group = 'system'";  // added on 11/07/2021
        // added on 04/01/2022 : //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        internal protected static readonly string SELECT_LAST_INDEX_QUERY           = "SELECT MAX({0}) FROM Creator.{1}";
        internal protected static readonly string UPDATE_LAST_INDEX_QUERY           = "UPDATE Creator.{0} SET {1} = :{2}, {3} = current timestamp WHERE table_name = :table_name AND pk_field_name = :pk_field_name";
        // end added on 04/01/2022 ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        internal protected static readonly string SPECIAL_COUNT_SELECTION_QUERY     = "SELECT COUNT({0}) FROM Creator.{1} WHERE {2} = :{3}";    // added on 11/01/2022
        internal protected static readonly string TARGET_CONNECTION_STRING_FORMAT   = @"data source={0};initial catalog={1};persist security info=True; user id={2};password={3}; MultipleActiveResultSets=True";  // ;Connection Timeout=30 ;App=EntityFramework
        internal protected static readonly string SOURCE_CONNECTION_STRING_FORMAT   = @"DSN={0};Automatic_Timestamp=ON;SuppressWarnings=YES";
        internal protected static readonly string SRCALT_CONNECTION_STRING_FORMAT   = @"DSN={0};SuppressWarnings=YES',ConnectOption='SQL_DRIVER_CONNECT,SQL_DRIVER_NOPROMPT'"; // added on 21/04/2021
        //internal protected static readonly string SQLSRV_DB_SOURCE_DEFAULT    = @"DEV115-PC\DEV";
        //internal protected static readonly string SQLSRV_DB_USERID_DEFAULT    = "sa";
        //internal protected static readonly string SQLSRV_DB_PASSWD_DEFAULT    = "Tgw@3366";
        //internal protected static readonly string SYBASE_DB_SOURCE_DEFAULT    = "hebetim";        //"medical";
        //internal protected static readonly string SQLSRV_DB_CATALOG_DEFAULT   = "hebetim";        //"forasava";
        //internal protected static readonly string SQLSRV_DB_SOURCE_DEFAULT    = @"DC-DMSSQLDEV";  // @"DEV115-PC\DEV";
        //internal protected static readonly string SQLSRV_DB_USERID_DEFAULT    = "rrmedical";      // "sa";
        //internal protected static readonly string SQLSRV_DB_PASSWD_DEFAULT    = "rrmedical93";    // "Tgw@3366";
        //internal protected static readonly string SYBASE_DB_SOURCE_DEFAULT    = "medical";        // "hebetim";
        //internal protected static readonly string SQLSRV_DB_CATALOG_DEFAULT   = "RR_WEB_TEST";    // "hebetim";

        internal protected static readonly string [] SQLSRV_DB_SOURCE_DEFAULT   = { @"DEV115-PC\DEV", @"DC-DMSSQLDEV", @"DEV115-PC\DEV" } ;
        internal protected static readonly string [] SQLSRV_DB_USERID_DEFAULT   = { "sa", "rrmedical", "sa" };
        internal protected static readonly string [] SQLSRV_DB_PASSWD_DEFAULT   = { "Tgw@3366", "rrmedical93", "Tgw@3366" };
        internal protected static readonly string [] SYBASE_DB_SOURCE_DEFAULT   = { "hebetim", "medical", "drhirsh" };
        internal protected static readonly string [] SQLSRV_DB_CATALOG_DEFAULT  = { "hebetim", "RR_WEB_TEST", "drhirshnew" };
        internal protected static readonly string [] DOCFILES_SOURCE_DIRECTORY  = { "F:/hebetim/", "O:/mar/", "F:/drhirsh/" };
        internal protected static readonly string [] DOCFILES_TARGET_DIRECTORY  = { "F:/hebetim/documents", "O:/mar/documents", "F:/drhirsh/documents" };

        //internal protected static readonly string DOCFILES_SOURCE_DIRECTORY = "F:/hebetim/";            // added on 01/04/2020
        //internal protected static readonly string DOCFILES_TARGET_DIRECTORY = "F:/hebetim/documents";   // added on 01/04/2020
        //internal protected static readonly string DOCFILES_SOURCE_DIRECTORY = "O:/hebetim/";
        //internal protected static readonly string DOCFILES_TARGET_DIRECTORY = "O:/hebetim/documents";


        internal protected static readonly string ERROR_LOG_FILE_NAME = "Data_Transfer_Error.txt";
        internal protected static readonly string ERRORS_LOG_FILE_NAME = "Data_Transfer_Error_Stat.txt";
        internal protected static readonly string PROCESS_LOG_FILE_NAME = "Transfer_Log.txt";   // added on 10/06/2020
        internal protected static readonly string PRESETS_FILE_NAME = "Presets.ini"; // added on 14/06/2020
        internal protected static readonly string[] TableTransferStatus = { "START", "END", "START", "END" };   // added on 10/06/2020
        internal protected static readonly string[] TableProcessingState = { "Transfer", "Transfer", "Update", "Update" };   // added on 10/06/2020
        internal protected static readonly string[] DbOriginType = { "source", "target" };
        internal protected static readonly string PROCESS_STAGE = "Copying table \"{0}\" data ... {1} {2} {3}";
        internal protected static readonly string UPDATES_STAGE = "Processing table \"{0}\" data ... {1} {2} {3}"; // added on 25/11/2020
        internal protected static readonly string PROCESS_FINISHED_MESSAGE = "data transfer process successfully completed";   // added on 28/11/2019
        internal protected static readonly string UPDATE_PROCESS_STAGE = "Updating table \"{0}\" data ... {1} {2} {3}";    // added on 04/04/2020
        //internal protected static readonly string UPDATE_VISITS_1DBT_FORMAT = "UPDATE {0}.dbo.Visits SET firstdebit = @new_firstdebit WHERE firstdebit = @old_firstdebit";  // added on 04/04/2020
        internal protected static readonly string UPDATE_VISITS_1DBT_FORMAT = "UPDATE {0}.dbo.Visits SET firstdebit = @new_firstdebit WHERE code = @code AND firstdebit = @old_firstdebit"; // corrected on 30/08/2022
        internal protected static readonly string POST_UPDATE_VISITS_1DBT_FORMAT = "UPDATE {0}.dbo.Visits SET firstdebit = NULL WHERE firstdebit = @new_firstdebit"; // added on 30/08/2022
        internal protected static readonly string CREATE_TEMPORARY_INDEX = "CREATE INDEX ind ON {0}.dbo.{1} ({2})";     // added on 14/06/2020
        internal protected static readonly string DELETE_TEMPORARY_INDEX = "DROP INDEX ind ON {0}.dbo.{1}";             // added on 14/06/2020
        internal protected static readonly string CREATE_TEMP_GENERIC_INDEX = "CREATE INDEX {0} ON {1}.dbo.{2} ({3})";  // added on 06/08/2020
        internal protected static readonly string DELETE_TEMP_GENERIC_INDEX = "DROP INDEX {0} ON {1}.dbo.{2}";          // added on 01/08/2020
        internal protected static readonly string CHECK_TEMP_GENERIC_INDEX  = "SELECT COUNT(*) FROM sys.indexes WHERE name = '{0}' AND object_id = OBJECT_ID('{1}')";   // added on 07/10/2020
        internal protected static readonly string GENERAL_DOC_DIR = "GENERALDOC";   // added on 30/03/2020
        internal protected static readonly string RECORDS_COUNT_INFO = "Table {0}: {1} Records {2}";    // added on 26/01/2021
        internal protected static readonly string[] TRANSFER_MODE = { "transfered", "updated", "deleted" };  // added on 26/01/2021

        internal protected static readonly string GENERIC_TARGET_SELECTION = "SELECT {0} FROM {1}.dbo.{2}{3}{4}";   // added since 05/04/2020
        internal protected static readonly string GENERIC_SOURCE_SELECTION = "SELECT {0} FROM Creator.{1}{2}{3}";   // added on 29/09/2020
        internal protected static readonly string DEST_DIR_CREATION_ERROR = "Destination Directory Error";
        internal protected static readonly string SELECT_GLOBAL_PAR_VALUE = "SELECT par_val FROM creator.t_parameter WHERE par_owner = 'global' AND par_name = '{0}'";   // added on 19/05/2020
        internal protected static readonly string SELECT_INFOSCHEMA_COLUMNS = "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{0}' AND COLUMN_NAME = '{1}'";  // added on 20/05/2020
        internal protected static readonly string SELECT_SISCOLUMNS_INFO    = "SELECT COUNT(*) FROM syscolumn join systable on systable.table_id = syscolumn.table_id where table_name = '{0}' and column_name = '{1}'";    // added on 28/10/2021
        internal protected static readonly string UPDATE_TARGET_TAB_GENERIC = "UPDATE {0}.dbo.{1} {2}";
        // ADDED ON 20/04/2021 FOR ANSWER DOCUMENTS TRANSFER (BLOBS): /////////////////////////////
        internal protected static readonly string SELECT_GLOBAL_ANSWER_PAR  = "SELECT * FROM Creator.t_parameter where par_group = 'system' AND (par_name = 'g_outer_answer' OR par_name = 'g_out_ans_from')";
        internal protected static readonly string SELECT_GENERIC_ANSWER_QRY = @"SELECT answer_code = creator.answer.answer_code,
 visit_code = creator.visits.code,
 visit_date = creator.visits.visit_date,
 cust_num = creator.cust.cust_num,
 cust_id = creator.cust.id_num,
 cust_pasp = creator.cust.pasport,
 cust_name = creator.cust.last_name + ' ' + creator.cust.first_name,
 remark = creator.answer.remark,
 createdate = creator.answer.createdate
 FROM creator.answer, creator.visits, creator.cust
 WHERE creator.answer.parent_form_num is null AND
 creator.visits.cust_num = creator.cust.cust_num AND
 creator.visits.code = creator.answer.code
 ORDER BY creator.visits.visit_date DESC";
        // END ADDED ON 20/04/2021 FOR ANSWER DOCUMENTS TRANSFER (BLOBS) //////////////////////////
        internal protected static readonly string SELECT_GENERIC_SOURCE_QUERY = "SELECT {0} FROM Creator.{1} WHERE {2} = {3}";  // added on 21/04/2021

        public const int SUBFOLDER_DIVIDER = 10000;
        public const int ID_LENGTH = 9; // added on 09/08/2021
        // added since 05/08/2020 : /////////////
        internal protected static readonly string REFER_DOC = "REF";
        internal protected static readonly string OBLIG_DOC = "OBL";
        internal protected static readonly string PICFORM   = "PICFORM";
        internal protected static readonly string SCANFORM  = "SCANFORM";
        internal protected static readonly string[] DOCUMENT_TYPES = {
            "מסמך חיצוני",
            "מסמך תשובה",
            "מסמך סרוק",
            "טופס תמונה"
            //,"test"
        };
        internal protected static readonly string FILE_PROCESS_STAGE = "Copying {0} files ... {1} {2} {3} records";
        // end added on 05/08/2020 //////////////
        // ADDED ON 20/10/2020 : ////////////////
        internal protected static readonly string COPY_REF_OBLIG_FILES_ERROR = "Copy Reference/Obligation Document Files Error for source visit code = {0} (target visit code = {1}):\n{2}";
        internal protected static readonly string COPY_SCAN_PICT_FILES_ERROR = "Copy {0} Files Error for source visit code = {1} and cust num = {2} (target visit code = {3} and  cust num = {4}:\n{5})";
        // END ADDED ON 20/10/2020 //////////////
        // ADDED ON 18/11/2020 : ////////////////
        private const string TRANSFER_FINISH_LOG = "TransferProcessFinish.log";
        private const string FINISHED = "Finished=";
        private const char EQUAL = '=';
        // END ADDED ON 18/11/2020 //////////////
        private const int MIN_DEFAULT_YEAR = 1902;  // 2022;    // ADDED ON 25/04/2022
        // ADDED SINCE 24/11/2020 : /////////////
        //internal protected static readonly string NEWRECORDS_COUNT_SELECT_QUERY = "SELECT COUNT(*) FROM Creator.auxtab_last_indices WHERE table_name = '{0}' AND date_time < current timestamp";
        internal protected static readonly string NEWRECORDS_TOTAL_SELECT_QUERY = "SELECT * FROM Creator.auxtab_last_indices WHERE date_time<current timestamp";
        internal protected static readonly string SELECT_NEWADDED_RECORDS_QUERY = "SELECT * FROM Creator.{0} WHERE {1} > {2} ORDER BY {3}";
        internal protected static readonly string SELECT_NEWADDED_SPECREC_QUERY = "SELECT {0} FROM Creator.{1} WHERE {2} > {3} ORDER BY {4}";
        internal protected static readonly string SELECT_NEWADDED_PRECISE_QUERY = "SELECT {0} FROM Creator.{1} WHERE {2} > {3} {4} ORDER BY {5}";   // added on 08/04/2021
        internal protected static readonly string SELECT_UPDATED_RECORDS_QUERY  = "SELECT * FROM Creator.{0} WHERE last_update > '{1}' AND {2} <= {3} ORDER BY {4}";
        internal protected static readonly string SELECT_DELETED_RECORDS_QUERY  = "SELECT deleted_index FROM Creator.auxtab_deleted_records WHERE table_name = '{0}' AND pk_field_name = '{1}' AND date_time > '{2}' ORDER BY deleted_index";
        // END ADDED SINCE 24/11/2020
        // ADDED ON 24/05/2021 : ////////////////
        internal protected static readonly string WHERE_GENERIC_FORMAT  = " WHERE {0} = @{1}";
        // END ADDED ON 24/05/2021 //////////////
        // ADDED ON 06/09/2021 : ////////////////
        internal protected static readonly string ANSWER_BLOB_RESTRICT = "(answer_blob IS NOT NULL AND length(trim(answer_blob)) > 0)";
        internal protected static readonly string OUTDOC_NAME_RESTRICT = "length(trim(doc_name)) > 0";
        // END ADDED ON 06/09/2021 //////////////
        // ADDED ON 09/09/2021 : ////////////////
        internal protected const string TMP_FILE_TRANSFER_TABLE = "tmp_file_transfer";
        internal protected static readonly string CHECK_TEMP_TABLE_QUERY    = "SELECT COUNT(*) FROM SYSOBJECTS WHERE name = '{0}' and type = 'U'";
        internal protected static readonly string CREATE_TEMP_TABLE_QUERY   = @"CREATE TABLE Creator.{0}(src_file_name CHAR(25) NOT NULL, src_dir_name CHAR (255) NOT NULL, tgt_file_name CHAR (25) NOT NULL, tgt_subfolder_name CHAR (25) NOT NULL, file_mark CHAR (10) NOT NULL, code INT DEFAULT 0 NOT NULL)";
        // END ADDED ON 09/09/2021 //////////////
        // ADDED ON 25/01/2025 : ////////////////
        internal protected static readonly string GENERIC_COUNT_QUERY = "SELECT COUNT(*) FROM Creator.{0} WHERE {1}";
        // END ADDED ON 25/01/2025 //////////////
        // ADDED ON 22/02/2022 //////////////////
        internal protected static readonly string CITY_CODE_ERROR   = "Value {0}.{1} = {2} is wrong! City name is not defined!";
        // END ADDED ON 22/02/2022
        #region _BLOCK_OF_CUSTOMERS_TABLES

        internal protected const string SELECT_AUXILIARY_CUSTOM_QRY_FORMAT  = "SELECT cust_num FROM {0}.dbo.Customers WHERE last_name = @last_name AND first_name = @first_name AND id_num = @id_num AND pasport = @pasport";
        internal protected const string SELECT_AUXILIARY_KEYDUP_QRY_FORMAT  = "SELECT {0} FROM {1}.dbo.{2} WHERE {3} = @{4}";
        // ADDED ON 09/06/2021 : ////////////////
        //internal protected static readonly string SPECIAL_TARGET_SELECTION  = "SELECT {0} FROM {1}.dbo.{2} WHERE {3} LIKE '{4}%'";
        internal protected static readonly string SPECIAL_TARGET_SELECTION = "SELECT {0} FROM {1}.dbo.{2} WHERE {3} LIKE '%{4}%'";  // CORRECTED ON 13/06/2021
        //internal protected static readonly string SPECIAL_TARGET_SELECTION = "SELECT {0} FROM {1}.dbo.{2} WHERE {3} LIKE '%{4} %' OR {5} LIKE '% {6}%'";   // CORRECTED FOR TEST ON 13/06/2021
        internal protected static readonly string CITY_NOT_FOUND_FILE_NAME  = "city_not_found.csv";
        // END ADDED ON 09/06/2021 //////////////
        // ADDED ON 19/10/2021 : ////////////////
        internal protected static readonly string SPECIAL_SOURCE_SELECT_QRY_FORMAT  = "SELECT * FROM Creator.{0}, Creator.{1} WHERE {2}.{3} = {4}.{5}{6}{7}";
        internal protected static readonly string [] MAMMOGRAPHY_SIMPLE_TABLE_SET   = {
            "t_simple_table_for_armpit",
            "t_simple_table_for_bone_density",
            "t_simple_table_for_calcification",
            "t_simple_table_for_cyst",
            "t_simple_table_for_lump",
            "t_simple_table_for_skin_and_pap",
            "t_simple_table_for_solid",
            "t_simple_table_for_tissue",
            "t_simple_table_for_us_find",
            "t_simple_table_for_mammo_impres",
            "t_simple_table_for_us_impres"
        };

        internal protected static readonly string [] MAMMOGRAPHY_TABLES_LIST_SET    = {
            "t_tables_list_for_armpit",
            "t_tables_list_for_bone_density",
            "t_tables_list_for_calcification",
            "t_tables_list_for_cyst",
            "t_tables_list_for_lump",
            "t_tables_list_for_skin_and_pap",
            "t_tables_list_for_solid",
            "t_tables_list_for_tissue",
            "t_tables_list_for_us_find",
            "t_tables_list_for_impres" 
        };
        // END ADDED ON 19/10/2021 //////////////

        internal protected static readonly string TAB_FORMTYPES_FIELDS = @"form_code, form_name"; 

        internal protected static readonly string TAB_INSURERS_FIELDS = @"@active, @answer_path, @ascii_path, @card, @charge,
            @code_health_minister, @display_price, @email, @ewave_code, @government_insur, @in_doc, @in_payment, @in_rrbs, 
            @inet_open, @insur_phone, @insurname, @interface_code, @invoice_per_cust, @invoice_per_scope, @need_clinic,
            @need_turn_agent, @need_turn_code, @need_turn_surg, @needdistrictindebit, @needoblig, @no_ref, @num_copy,
            @offer_price_permission, @oow_code, @oow_forms, @outer_code, @path_name, @pay_const, @per_quarter, @per_visit,
            @print_tosefet_without_price, @receiving_sms, @reminder_code, @selfpay, @set_pat_quan, @with_agreement_code,
            @withmaam, @default_district_code, @old_code";  // field 'old_code' added on 13/08/2020
        //@insur_code

        internal protected static readonly string TAB_INSDISTR_FIELDS = @"@answer_path, @districtname,
            @insur_code, @interface_code, @invoice_per_visit, @is_active, @ot_mahoz, @rrbs_code, @user_code, @withmaam, @old_code"; // field 'old_code' added on 13/08/2020
        // NOTE: field "@default_district," has been removed from 2-nd position

        // @city_code, field on the 2nd place of following table was temporary excluded 
        internal protected static readonly string TAB_INSBRANCH_FIELDS = @"@branchname, @city_code, @district_code, @fax,
            @home, @is_active, @phone, @street, @old_code"; // field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_STATUSES_FIELDS = "@status, @old_code";   // field 'old_code' added on 13/08/2020

        // @city_code, field on the 5th place of following table was temporary excluded
        internal protected static readonly string TAB_EMPLOYEES_FIELDS = @"@active, @all_dep, @azip, @born, @city_code, @d_password, 
            @dealer, @degree, @description, @discount_p, @dominant_discount, @email, @eshbal_file, @eshbal_name,
            @eshbal_password, @ewave_code, @expire_d, @f3_active_lines, @fin_file, @fin_name, @fin_password, @first_name,
            @hide_debit_price, @hlicence, @home, @id_num, @immediate_app, @interface_code, @interface_password, @last_name,
            @licence, @location_code, @mammo_upd_perm, @master_licence, @men_acc_key, @need_reduce, @need_ref_oper_rel,
            @nickname, @offset_commision, @p_o_b, @pay_by_session, @pay_by_visit, @payments, @percent_compensation,             
            @phone_beeper, @phone_home, @phone_mobile, @pic_file_name, @presence_code, @remark, @rrbs_emp, @sex,
            @signature_perm, @slevel, @specialty, @street, @subscriber_beeper, @sum, @sum_for_day, @sum_payment1, @sum_payment2,
            @tax, @tmr_emp, @work_num_rrbs, @old_code"; // field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_EMPLOYEES_OCCUPATION_FIELDS = @"@function_code, @demographic_code";   // added on 16/12/2019

        // @city_code, field on the 12th place of following table was temporary excluded
        internal protected static readonly string TAB_CUSTOMERS_FIELDS = @"@active, @addphone, @addphone_rem, @adviser_code,
            @apartment_num, @archive_num, @azip, @born, @branch_code, @brit_name, @brit_name_first, @city_code, @clalit_num, 
            @created_record, @creation_date, @district_code, @email, @father_name, @fax, @file_finish, @first_name, @get_reminder_sms,
            @home, @homephone, @id_num, @insur_code, @jump_sensitivity, @last_name, @mactokef, @mailing, @menahel_code, @mobilephone, 
            @old_cust_num, @oocust, @oow_code, @p_o_b, @palestinian, @pasport, @prefix, @remark, @sendmail_from, @sensitivity, @sex,
            @smoker, @status_code, @street, @updated_record, @with_password, @workphone, @old_code";    // field 'old_code' added on 05/08/2020

        // added on 14/06/2021 : //////////////////////////////////////////////////////////////////
        internal protected static readonly string TAB_MEDICAL_SHEETS_FIELDS = @"@active, @cust_num, @empl_code, @starttime, @stoptime,
            @text_sheet, @old_code";
        // end added on 14/06/2021/////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////////

        internal protected static readonly string TAB_SEQURITYQUESTIONS_FIELDS  = @"@sequrity_question";

        internal protected static readonly string TAB_CUST_SEQURANSWERS_FIELDS  = @"@cust_num, @quest_num, @sequrity_answer, @sequrity_question";


        #endregion _BLOCK_OF_CUSTOMERS_TABLES

        #region _BLOCK_OF_DIARYS_TABLES
        internal protected static readonly string TAB_DEPARTMENTS_FIELDS = "@dep_name, @old_code";          // field 'old_code' added on 13/08/2020
        internal protected static readonly string TAB_SPECIALIZAT_FIELDS = "@specdescription, @old_code";   // field 'old_code' added on 13/08/2020
        internal protected static readonly string TAB_ROOMS_FIELDS = "@roomdescription, @old_code";         // field 'old_code' added on 13/08/2020

        // on following fields definition has been important changes (removal and addition of fields): "@change_time_jump_msg_text" - removed, "@isRemoted" - added, etc...
        internal protected static readonly string TAB_DIARYS_FIELDS = @"@absorb, @active, @add_auto, @add_diary_num, @add_minutes, 
            @add_oper_code, @ans_ready, @auto_fsurg, @auto_remainder_time, @auto_remainder_time_h, @branch_code, @catch_by_need_surg,
            @change_time_jump_msg, @clicks_dos, @clicks_ftp, @cokod_rrbs, @cr_agfa, @dayorder, @dep_code, @description, @diaryname,
            @double_tor, @email_cust_tmr, @form_code, @from_date, @holterim, @imdsoft, @immediate_app, @inet_open, @insur_code_add,
            @is_remainder, @is_reminder_sms, @isRemoted, @jump_from_age, @jump_message, @jump_msg, @jump_sex, @jump_to_age, @jump_week,
            @kameleon, @modality_code, @modality_name, @need_pacs, @need_smoker, @need_verification, @permission_type, @print_label_quan,
            @printer_port, @rapid_acess_xml, @reminder_diary_code, @roomcode, @second_surg, @softov, @speccode, @surg_code, @surg_must,
            @thank_visit, @to_date, @type_diary, @with_cust_tor, @with_resources, @withtime, @old_code";    // field 'old_code' added on 13/08/2020

        #endregion _BLOCK_OF_DIARYS_TABLES

        #region _BLOCK_OF_VISITS_AUXILIARY_TABLES
        internal protected static readonly string TAB_CLINICS_FIELDS = @"@address, @city, @city_code, @clinic_code, @clinic_name, @code_mahoz, @code_type,
            @email, @fax, @full_name, @independent, @insur_code, @phone, @old_code";    // field 'old_code' added on 13/08/2020

        // @first_name, - field removed from 9-th place on 27/06/2021
        internal protected static readonly string TAB_TURNSURG_FIELDS = @"@active, @agent_code, @azip, @cd, @city_code, @degree, @email,
            @fax, @film, @home, @homephone, @id_num, @last_name, @licence, @mobilephone, @need_reduce, @num_copy, @specialty, @street, @old_code";  // field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_REASONVISIT_FIELDS = @"@reason_name, @old_code";  // field 'old_code' added on 13/08/2020
        internal protected static readonly string TAB_ARRIVESOURCE_FIELDS = @"@source_name, @old_code"; // field 'old_code' added on 13/08/2020
        internal protected static readonly string TAB_TARGET_FIELDS = @"@active, @add_data, @targetname, @old_code";    // field 'old_code' added on 13/08/2020
        internal protected static readonly string TAB_CUSTVERIFICATION_FIELDS = @"@verification_name, @old_code";

        internal protected static readonly string TAB_VISIT_FIELDS = @"@active, @adviser_code, @agent_code, @ans_delivery_date, 
            @ans_last_watch, @auto_date, @auto_remainder_time, @auto_time, @branch_code, @clerc2_code, @clerk_code, @clinic_code,
            @cust_num, @date_actual, @decoding_type, @demog_code_last_mark, @dep_code, @done, @drink_begin_time, @firstdebit, @from_inet,
            @fsurg_code, @ftech_code, @height, @interface_code, @is_email_tmr, @licence, @my_rem, @oblignum, @placement_clerk,
            @placement_date, @placement_time, @prime_adviser_code, @reasonvisit_code, @remainder_lang, @remark, @reminder_ret, @room_code,
            @send_reminder_sms, @signature_date, @signature_time, @source_code, @target_code, @time_actual, @treate_checked, @turn_agent,
            @turn_date, @turn_vnum, @user_oper_time, @verification_code, @visit_date, @weight, @with_password, @old_code";  // field 'old_code' added on 05/08/2020

        #endregion _BLOCK_OF_VISITS_AUXILIARY_TABLES

        #region _BLOCK_OF_DEBITS_AUXILIARY_TABLES
        internal protected static readonly string TAB_COMMONTABLES_FIELDS = @"@active, @interface_code, @old_code, @table_code, @table_text";   // field 'old_code' original

        internal protected static readonly string TAB_OPER_FIELDS = @"@active, @blocked_mac, @costaverage, @ctg, @discount_p,
            @english_name, @ewave_code, @for_pacs, @icd9, @icd9_new, @inet_instruction_code, @inet_open, @ins_diary_code,
            @instruction_out_code, @interface_code, @mabar_code, @makat, @menahel_code, @meuhedet_code, @need_decoding, @oper_disp,
            @oper_grouprepnum, @oper_shortname_sms, @oper_state, @oper_user_code, @opername, @pay_const, @pay_number, @per_quarter,
            @reminder_code, @reminder_send, @sale, @self_participation, @series_quan, @sex, @sum_time, @timepermit, @tosefet, @old_code";   // field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_PRICEGROUPS_FIELDS = @"@active, @group_name, @interface_code, @old_code";  // field 'old_code' added on 13/08/2020

        // field "@selfpay," has been removed from this fieldset
        //--------------------------------------------------------------------------------
        // field @decoding_type that placed between the fields @curr_series_quan and @discount
        //(@curr_series_quan, @decoding_type, @discount,) has been removed on 16/01/2020
        // field @progress_status that placed between the fields @price_group_code and @quantity
        // (@price_group_code, @progress_status, @quantity,) has been removed on 16/01/2020
        internal protected static readonly string TAB_DEBITS_FIELDS = @"@acc_add, @acc_prime, @add_from_line_code, @agreement_code, @ans_lock,
            @branch_code, @charge, @code, @curr_series_quan, @discount, @discount_demog, @discount_reason_code,
            @district_code, @external_an, @fencing, @fin_invoice, @in_rrbs, @insur_code, @interface_code, @invoice_insur_doc,
            @lawsuit_num, @meeting_price, @next_tor_date, @oblignum, @oper_code, @oper_to_pacs_code, @original_price, @paid,
            @parent_debit_line_code, @parent_form_num, @parent_oper_code, @pay_num_pr_adv, @pays, @price, @price_group_code,
            @quantity, @self_pay_price, @self_type, @sent_pacs, @series_last_standard, @series_quan, @series_stop_act_date,
            @series_stop_date, @series_stop_fsurg, @vat, @old_code";    // field 'old_code' added on 05/08/2020

        #endregion _BLOCK_OF_DEBITS_AUXILIARY_TABLES

        #region _BLOCK_OF_TIMETABLE_TABLES
        internal protected static readonly string TAB_TIMETABLE_FIELDS = @"@cust_num, @cust_tor_num, @ddate, @diarynum, @dtime,
            @from_inet, @insur_code, @lock_time, @mark, @parentdline, @status, @surg_code, @tech_code,
            @visit_code, @old_code";    //field 'old_code' added on 13/08/2020   //, @Visits_code";

        internal protected static readonly string TAB_TIMETABREM_FIELDS = @"@dline, @rem, @old_code";  // added on 17/12/2019; field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_DELAPPOINTMENT_FIELDS = @"@cust_num, @ddate, @deldate, @diarynum, @dline,
            @dtime, @mark, @reason_code, @rem, @staff_code, @status, @visit_code, @old_code";   // field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_DELREASON_FIELDS = @"@reason, @old_code"; // field 'old_code' added on 13/08/2020
        #endregion _BLOCK_OF_TIMETABLE_TABLES

        #region _BLOCK_OF_PRICELIST_TABLES
        internal protected static readonly string TAB_BUSINESSBRANCHGROUP_FIELDS = @"@branch_group_name, @old_code";    // field 'old_code' added on 13/08/2020
        internal protected static readonly string TAB_BUSINESSBRANCH_FIELDS = @"@active, @address, @address_sms, @app_code_klalit,
            @bituah_leumy_code, @branch_code, @branch_group_code, @branch_name, @branch_name_sms, @call_cust_place, @code_health_minister,
            @code_meuhedet, @company_code, @decoding_branch, @docname, @email, @fax, @give_service_code, @header_code, @header_text,
            @inet_open, @klalit_code_xml, @klalit_root_xml, @leumit_report_name, @leumit_report_type, @mac_file_prefix, @macorgnum,
            @mahon_code_klalit, @manager, @meuhedet_sapak, @mobile, @ot_mahoz_klalit, @outer_code, @pacs_place, @phone1, @phone2,
            @reminder_code, @rrbs_code, @supmeuhedet, @zipcode, @old_code"; //field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_MAINPRICELIST_FIELDS  = @"@business_branch_code, @price, @date_actual,
            @change_date, @district_code, @insur_code, @oper_code, @price_group_code, @surg_code";

        internal protected static readonly string TAB_MAINPRICELIST_PKEYS   = "oper_code, insur_code, dateactual, district_code, branch_code, price_groupe_code, surg_code"; // corrected on 31/10/2021
        internal protected static readonly string TABLE_CONV_CODES_PKEYS    = "insur_code, oper_code"; // added on 31/10/2021

        internal protected static readonly string TAB_FREEOPERS_FIELDS = @"@business_branch_code, @discount_business_branch_code,
            @discount_oper_code, @insur_code, @oper_code, @period, @time_back, @old_code";  // field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_SCOPE_FIELDS = @"@scope_name, @old_code"; // field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_GROUP_FIELDS = @"@add_by_group, @applay_vat, @branch_by_close, @check_code,
            @check_name, @clinic_code, @clinic_type, @close_target_percent, @color, @divnum, @fname_str, @frequency, @gr_password,
            @gr_type, @groups_name, @identification, @in_offer, @inet_open, @kod_mahon, @leumit_ftype, @meuhedet_code, @meuhedet_sap,
            @min_add_buy_days, @need_clinic, @need_fidings, @need_oblignum, @need_turn_code, @need_turn_surg, @needlawsuit,
            @new_mac_interface, @next_by_discount, @old_mac_interface, @reminder_code, @scope_code, @second_surg, @seif_hahnasa,
            @sync_oper_ref_surg, @ver_cust_by_tech, @old_code"; // field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_SELFPAYFORDEBIT_FIELDS = @"@price, @decline, @district_code, @group_code,
            @insur_code, @new_district_code, @new_insur_code, @new_oper_code, @offer_price, @oper_code, @date_actual,
            @price_group_code, @surg_code, @old_code";  // field 'old_code' added on 13/08/2020

        internal protected static readonly string TAB_CONVCODES_FIELDS = @"@conv_code, @conv_name, @insur_code, @oper_code";
        #endregion _BLOCK_OF_PRICELIST_TABLES

        #region _BLOCK_OF_ADDITIONAL_TABLES
        internal protected static readonly string TAB_SURGPAY_FIELDS = @"@branch_code, @date_actual, @description, @discaunt_group,
            @district_code, @groups_num, @insur_code, @level, @oper_user_code1, @oper_user_code2, @percent, @percentadd, @staff_type,
            @sumadd, @sumshekel, @surg_code, @old_code";

        internal protected static readonly string TAB_QUANTITIESPRICELIST_FIELDS = @"@keycode, @price, @to_quan, @old_code";

        internal protected static readonly string TAB_DEFDISTRICTFORBUSIBRANCHES_FIELDS = @"@branch_code, @district_code";

        internal protected static readonly string TAB_CPT4CODES_FIELDS  = @"@cpt4_code, @cpt4_text";
        internal protected static readonly string TAB_TABLEITEMS_FIELDS = @"@active, @formItemName, @tableCode, @old_code";
        internal protected static readonly string TAB_WORK_OPERS_FIELDS = @"@worker_code, @oper_code, @timepermit";
        internal protected static readonly string TAB_MAMMOGRAPH_FIELDS = @"@active, @table_code, @table_value"; // added on 19/10/2021
        // added on 10/04/2022 : //////////////////////////////////////////////////////////////////
        internal protected static readonly string TAB_DIARYREMARKS_FIELDS   = @"@diaryremark_date, @diaryremark_diarynum, @diaryremark_text, @old_code";
        internal protected static readonly string TAB_MANAGELINEREMS_FIELDS = @"@dline, @diary_num, @locked, @managerem, @TimeTable_dline, @old_code";
        // end added on 10/04/2022 ////////////////////////////////////////////////////////////////
        #endregion _BLOCK_OF_ADDITIONAL_TABLES
        #region _BLOCK_OF_DOCUMENTS_STORES_TABLE
        internal protected static readonly string TAB_DOCUMENTS_STORES_FIELDS = @"@visit_code, @cust_num, @remark, @addate, @agree_email,
            @file_extension, @doc_desc, @active";

        internal protected static readonly string TAB_ANSWER_FIELDS = @"code, cust_num, remark, createdate, answer_blob";

        internal protected static readonly string TAB_FORM_OUTER_DOC_FIELDS = @"code, cust_num, doc_rem, auto_date, agree_email, doc_name";

        // ADDED ON 05/08/2020 : ////////////////
        internal protected static readonly string TAB_VISITIMAGES_FIELDS = @"@visit_code, @unique_code, @image_type, @file_extension,
            @addate, @oblignum";

        internal protected static readonly string TAB_SCAN_FORM_FIELDS = @"scan_code, visit_code, cust_num, debit_line_code, createdate, agree_email, description";

        internal protected static readonly string TAB_PICT_FORM_FIELDS = @"scan_code, visit_code, cust_num, debit_line_code, createdate, file_finish, rem";

        // END ADDED ON 05/08/2020 //////////////

        #endregion _BLOCK_OF_DOCUMENTS_STORES_TABLE

        internal protected static readonly string TRANSFER_ERROR = "TRANSFER ERROR";
        internal protected static readonly string SELECT_SOURCE_COMMON_FORMAT = "SELECT * FROM Creator.{0}";
        internal protected static readonly string INSERT_TARGET_COMMON_FORMAT = "INSERT INTO {0}.dbo.{1} ({2}) VALUES ({3})";
        internal protected static readonly string INSERT_SOURCE_COMMON_FORMAT = "INSERT INTO Creator.{0} ({1}) VALUES ({2})";
        internal protected static readonly string SELECT_SOURCE_SPECIF_FORMAT = "SELECT {0} FROM Creator.{1}{2}{3}";
        internal protected static readonly string SELECT_OUTDOC_SOURCE_FORMAT = "SELECT {0} FROM Creator.{1} WHERE {2} ORDER BY {3}";   // added on 06/09/2021
        internal protected static readonly string SELECT_SOURCE_CHECKUP_FORMAT = "SELECT TOP 10000 {0} FROM Creator.{1}{2}{3}";    //FOR TEST PURPOSES ONLY!!!
        internal protected static readonly string SELECT_SOURCE_CHECKUP_FORMAT1 = "SELECT TOP 100000 {0} FROM Creator.{1}{2}{3}";   //FOR TEST PURPOSES ONLY!!!
        internal protected static readonly string SELECT_TARGET_SPECIF_FORMAT = "SELECT {0} FROM {1}.dbo.{2}{3}";


        private static readonly string DATETIME_ERROR_FORMAT = "The date '{0}' is not correct! Source table: \"{1}\", column: \"{2}\", data row: {3}";

        internal protected const string SELECT_IDENTITY = "SELECT @@IDENTITY";
        internal protected const string ASTERISK    = "*";
        internal protected const string ORDER_BY    = " ORDER BY ";
        internal protected const string UNION       = " UNION ";    // added on 19/10/2021
        internal protected const int DEFAULT_FKEY_VALUE = 1;

        private static readonly string[] ERROR_MESSAGE_FORMAT = {
            "{0} {1}: {2}. {3}",                                    // 0
            "Copying data into {0}.dbo.{1} table {2}{3}: {4}. {5}", // 1
            // added on 28/02/2022 : ////////////////////////////////
            "Updating data in {0}.dbo.{1} table {2}{3}: {4}. {5}",  // 2
            "Deleting data from {0}.dbo.{1} table {2}{3}: {4}. {5}" // 3
            // end added on 28/02/2022 //////////////////////////////
        };

        private static readonly string ERROR_MESSAGE_DELTA_FORMAT = "Adding new record to {0}.{1} table for {2} = {3}: new value for parameter {4} = {5} is not defined.";  // added on 13/04/2022

        internal protected static readonly string GENERIC_DELETE_QUERY  = "DELETE FROM {0}.dbo.{1} WHERE old_code = @old_code";     // ADDED ON 10/12/2020
        internal protected static readonly string SPECIAL_DELETE_QUERY  = "DELETE FROM {0}.dbo.{1} WHERE {2} = @{3}";               // added on 30/05/2022
        internal protected static readonly string GENERIC_SELECT_QUERY  = "SELECT {0} FROM {1}.dbo.{2} WHERE old_code = @old_code"; // ADDED ON 22/02/2022
        internal protected static readonly string SPECIAL_COUNT_QUERY   = "SELECT COUNT ({0}) FROM {1}.dbo.{2} WHERE {3} = @{4}";   // ADDED ON 22/02/2022

        #region _UPDATE_TABLES_DEFINITIONS
        #region _BLOCK_OF_CUSTOMERS_UPD_TABLES
        internal protected static readonly string TAB_INSURERS_UPD_FIELDS = @"SET active = @active, answer_path = @answer_path, 
ascii_path = @ascii_path, card = @card, charge = @charge, code_health_minister = @code_health_minister, display_price = @display_price, 
email = @email, ewave_code = @ewave_code, government_insur = @government_insur, in_doc = @in_doc, in_payment = @in_payment, 
in_rrbs = @in_rrbs, inet_open = @inet_open, insur_phone = @insur_phone, insurname = @insurname, interface_code = @interface_code, 
invoice_per_cust = @invoice_per_cust, invoice_per_scope = @invoice_per_scope, need_clinic = @need_clinic, need_turn_agent = @need_turn_agent, 
need_turn_code = @need_turn_code, need_turn_surg = @need_turn_surg, needdistrictindebit = @needdistrictindebit, needoblig = @needoblig, 
no_ref = @no_ref, num_copy = @num_copy, offer_price_permission = @offer_price_permission, oow_code = @oow_code, oow_forms = @oow_forms, 
outer_code = @outer_code, path_name = @path_name, pay_const = @pay_const, per_quarter = @per_quarter, per_visit = @per_visit, 
print_tosefet_without_price = @print_tosefet_without_price, receiving_sms = @receiving_sms, reminder_code = @reminder_code, 
selfpay = @selfpay, set_pat_quan = @set_pat_quan, with_agreement_code = @with_agreement_code, withmaam = @withmaam, 
default_district_code = @default_district_code WHERE old_code = @old_code";

        internal protected static readonly string TAB_INSDISTR_UPD_FIELDS = @"SET answer_path = @answer_path, 
districtname = @districtname,insur_code = @insur_code, interface_code = @interface_code, 
invoice_per_visit = @invoice_per_visit, is_active = @is_active, ot_mahoz = @ot_mahoz, rrbs_code = @rrbs_code, 
user_code = @user_code, withmaam = @withmaam WHERE old_code = @old_code";

        internal protected static readonly string TAB_INSBRANCH_UPD_FIELDS = @"SET branchname = @branchname,
city_code = @city_code, district_code = @district_code, fax = @fax, home = @home, is_active = @is_active,
phone = @phone, street = @street WHERE old_code = @old_code";

        internal protected static readonly string TAB_STATUSES_UPD_FIELDS = "SET status = @status WHERE old_code = @old_code";

        internal protected static readonly string TAB_EMPLOYEES_UPD_FIELDS = @"SET active = @active, all_dep = @all_dep, 
azip = @azip, born = @born, city_code = @city_code, d_password = @d_password, dealer = @dealer, degree = @degree, description = @description, 
discount_p = @discount_p, dominant_discount = @dominant_discount, email = @email, eshbal_file = @eshbal_file, 
eshbal_name = @eshbal_name, eshbal_password = @eshbal_password, ewave_code = @ewave_code, expire_d = @expire_d, 
f3_active_lines = @f3_active_lines, fin_file = @fin_file, fin_name = @fin_name, fin_password = @fin_password, 
first_name = @first_name, hide_debit_price = @hide_debit_price, hlicence = @hlicence, home = @home, id_num = @id_num, 
immediate_app = @immediate_app, interface_code = @interface_code, interface_password = @interface_password, 
last_name = @last_name, licence = @licence, location_code = @location_code, mammo_upd_perm = @mammo_upd_perm, 
master_licence = @master_licence, men_acc_key = @men_acc_key, need_reduce = @need_reduce, need_ref_oper_rel = @need_ref_oper_rel, 
offset_commision = @offset_commision, p_o_b = @p_o_b, pay_by_session = @pay_by_session, 
pay_by_visit = @pay_by_visit, payments = @payments, percent_compensation = @percent_compensation, phone_beeper = @phone_beeper, 
phone_home = @phone_home, phone_mobile = @phone_mobile, pic_file_name = @pic_file_name, presence_code = @presence_code, 
remark = @remark, rrbs_emp = @rrbs_emp, sex = @sex, signature_perm = @signature_perm, slevel = @slevel, specialty = @specialty, 
street = @street, subscriber_beeper = @subscriber_beeper, sum = @sum, sum_for_day = @sum_for_day, sum_payment1 = @sum_payment1, 
sum_payment2 = @sum_payment2, tax = @tax, tmr_emp = @tmr_emp, work_num_rrbs = @work_num_rrbs WHERE old_code = @old_code";

        internal protected static readonly string TAB_CUSTOMERS_UPD_FIELDS = @"SET active = @active, addphone = @addphone, 
addphone_rem = @addphone_rem, adviser_code = @adviser_code, apartment_num = @apartment_num, archive_num = @archive_num, 
azip = @azip, born = @born, branch_code = @branch_code, brit_name = @brit_name, brit_name_first = @brit_name_first, city_code = @city_code,
clalit_num = @clalit_num, created_record = @created_record, creation_date = @creation_date, district_code = @district_code, 
email = @email, father_name = @father_name, fax = @fax, file_finish = @file_finish, first_name = @first_name, 
get_reminder_sms = @get_reminder_sms, home = @home, homephone = @homephone, id_num = @id_num, insur_code = @insur_code, 
jump_sensitivity = @jump_sensitivity, last_name = @last_name, mactokef = @mactokef, mailing = @mailing, 
menahel_code = @menahel_code, mobilephone = @mobilephone, old_cust_num = @old_cust_num, oocust = @oocust, oow_code = @oow_code, 
p_o_b = @p_o_b, palestinian = @palestinian, pasport = @pasport, prefix = @prefix, remark = @remark, sendmail_from = @sendmail_from, 
sensitivity = @sensitivity, sex = @sex, smoker = @smoker, status_code = @status_code, street = @street, 
updated_record = @updated_record, with_password = @with_password, workphone = @workphone WHERE old_code = @old_code";
        #endregion _BLOCK_OF_CUSTOMERS_UPD_TABLES

        #region _BLOCK_OF_DIARYS_UPD_TABLES
        internal protected static readonly string TAB_DEPARTMENTS_UPD_FIELDS = "SET dep_name = @dep_name WHERE old_code = @old_code";

        internal protected static readonly string TAB_SPECIALIZAT_UPD_FIELDS = "SET specdescription = @specdescription WHERE old_code = @old_code";

        internal protected static readonly string TAB_ROOMS_UPD_FIELDS = "SET roomdescription = @roomdescription WHERE old_code = @old_code";

        internal protected static readonly string TAB_DIARYS_UPD_FIELDS = @"SET absorb = @absorb, active = @active, add_auto = @add_auto, 
add_diary_num = @add_diary_num, add_minutes = @add_minutes, add_oper_code = @add_oper_code, ans_ready = @ans_ready, auto_fsurg = @auto_fsurg, 
auto_remainder_time = @auto_remainder_time, auto_remainder_time_h = @auto_remainder_time_h, branch_code = @branch_code, 
catch_by_need_surg = @catch_by_need_surg, change_time_jump_msg = @change_time_jump_msg, clicks_dos = @clicks_dos, clicks_ftp = @clicks_ftp, 
cokod_rrbs = @cokod_rrbs, cr_agfa = @cr_agfa, dayorder = @dayorder, dep_code = @dep_code, description = @description, diaryname = @diaryname, 
double_tor = @double_tor, email_cust_tmr = @email_cust_tmr, form_code = @form_code, from_date = @from_date, holterim = @holterim, 
imdsoft = @imdsoft, immediate_app = @immediate_app, inet_open = @inet_open, insur_code_add = @insur_code_add, is_remainder = @is_remainder, 
is_reminder_sms = @is_reminder_sms, isRemoted = @isRemoted, jump_from_age = @jump_from_age, jump_message = @jump_message, jump_msg = @jump_msg, 
jump_sex = @jump_sex, jump_to_age = @jump_to_age, jump_week = @jump_week, kameleon = @kameleon, modality_code = @modality_code, 
modality_name = @modality_name, need_pacs = @need_pacs, need_smoker = @need_smoker, need_verification = @need_verification, 
permission_type = @permission_type, print_label_quan = @print_label_quan, printer_port = @printer_port, rapid_acess_xml = @rapid_acess_xml, 
reminder_diary_code = @reminder_diary_code, roomcode = @roomcode, second_surg = @second_surg, softov = @softov, speccode = @speccode, 
surg_code = @surg_code, surg_must = @surg_must, thank_visit = @thank_visit, to_date = @to_date, type_diary = @type_diary, 
with_cust_tor = @with_cust_tor, with_resources = @with_resources, withtime = @withtime WHERE old_code = @old_code";
        #endregion _BLOCK_OF_DIARYS_UPD_TABLES

        #region _BLOCK_OF_VISITS_AUXILIARY_UPD_TABLES
        internal protected static readonly string TAB_CLINICS_UPD_FIELDS = @"SET address = @address, city = @city, city_code = @city_code, 
clinic_code = @clinic_code, clinic_name = @clinic_name, code_mahoz = @code_mahoz, code_type = @code_type, email = @email, fax = @fax, 
full_name = @full_name, independent = @independent, insur_code = @insur_code, phone = @phone WHERE old_code = @old_code";

        // first_name = @first_name, - field removed from 9-th place on 27/06/2021
        internal protected static readonly string TAB_TURNSURG_UPD_FIELDS = @"SET active = @active, agent_code = @agent_code, azip = @azip, 
cd = @cd, city_code = @city_code, degree = @degree, email = @email, fax = @fax, film = @film, home = @home, homephone = @homephone, 
id_num = @id_num, last_name = @last_name, licence = @licence, mobilephone = @mobilephone, need_reduce = @need_reduce, num_copy = @num_copy, 
specialty = @specialty, street = @street WHERE old_code = @old_code";

        internal protected static readonly string TAB_REASONVISIT_UPD_FIELDS = @"SET reason_name = @reason_name WHERE old_code = @old_code";

        internal protected static readonly string TAB_ARRIVESOURCE_UPD_FIELDS = @"SET source_name = @source_name WHERE old_code = @old_code";

        internal protected static readonly string TAB_TARGET_UPD_FIELDS = @"SET active = @active, add_data = @add_data, targetname = @targetname, 
WHERE old_code = @old_code";

        internal protected static readonly string TAB_VISIT_UPD_FIELDS = @"SET active = @active, adviser_code = @adviser_code, 
agent_code = @agent_code, ans_delivery_date = @ans_delivery_date, ans_last_watch = @ans_last_watch, auto_date = @auto_date, 
auto_remainder_time = @auto_remainder_time, auto_time = @auto_time, branch_code = @branch_code, clerc2_code = @clerc2_code, 
clerk_code = @clerk_code, clinic_code = @clinic_code, cust_num = @cust_num, date_actual = @date_actual, decoding_type = @decoding_type, 
demog_code_last_mark = @demog_code_last_mark, dep_code = @dep_code, done = @done, drink_begin_time = @drink_begin_time, 
firstdebit = @firstdebit, from_inet = @from_inet, fsurg_code = @fsurg_code, ftech_code = @ftech_code, height = @height, 
interface_code = @interface_code, is_email_tmr = @is_email_tmr, licence = @licence, my_rem = @my_rem, oblignum = @oblignum, 
placement_clerk = @placement_clerk, placement_date = @placement_date, placement_time = @placement_time, prime_adviser_code = @prime_adviser_code, 
reasonvisit_code = @reasonvisit_code, remainder_lang = @remainder_lang, remark = @remark, reminder_ret = @reminder_ret, 
room_code = @room_code, send_reminder_sms = @send_reminder_sms, signature_date = @signature_date, signature_time = @signature_time, 
source_code = @source_code, target_code = @target_code, time_actual = @time_actual, treate_checked = @treate_checked, 
turn_agent = @turn_agent, turn_date = @turn_date, turn_vnum = @turn_vnum, user_oper_time = @user_oper_time, verification_code = @verification_code, 
visit_date = @visit_date, weight = @weight, with_password = @with_password WHERE old_code = @old_code";
        #endregion _BLOCK_OF_VISITS_AUXILIARY_UPD_TABLES

        #region _BLOCK_OF_DEBITS_AUXILIARY_UPD_TABLES
        internal protected static readonly string TAB_COMMONTABLES_UPD_FIELDS = @"SET active = @active, interface_code = @interface_code, 
table_code = @table_code, table_text = @table_text WHERE old_code = @old_code";

        internal protected static readonly string TAB_OPER_UPD_FIELDS = @"SET active = @active, blocked_mac = @blocked_mac, 
costaverage = @costaverage, ctg = @ctg, discount_p = @discount_p, english_name = @english_name, ewave_code = @ewave_code, for_pacs = @for_pacs, 
icd9 = @icd9, icd9_new = @icd9_new, inet_instruction_code = @inet_instruction_code, inet_open = @inet_open, ins_diary_code = @ins_diary_code, 
instruction_out_code = @instruction_out_code, interface_code = @interface_code, mabar_code = @mabar_code, makat = @makat, 
menahel_code = @menahel_code, meuhedet_code = @meuhedet_code, need_decoding = @need_decoding, oper_disp = @oper_disp, 
oper_grouprepnum = @oper_grouprepnum, oper_shortname_sms = @oper_shortname_sms, oper_state = @oper_state, oper_user_code = @oper_user_code,
opername = @opername, pay_const = @pay_const, pay_number = @pay_number, per_quarter = @per_quarter, reminder_code = @reminder_code, 
reminder_send = @reminder_send, sale = @sale, self_participation = @self_participation, series_quan = @series_quan, sex = @sex, 
sum_time = @sum_time, timepermit = @timepermit, tosefet = @tosefet WHERE old_code = @old_code";

        internal protected static readonly string TAB_PRICEGROUPS_UPD_FIELDS = @"SET active = @active, group_name = @group_name, 
interface_code = @interface_code WHERE old_code = @old_code";

        internal protected static readonly string TAB_DEBITS_UPD_FIELDS = @"SET acc_add = @acc_add, acc_prime = @acc_prime, add_from_line_code = @add_from_line_code, 
agreement_code = @agreement_code, ans_lock = @ans_lock, branch_code = @branch_code, charge = @charge, code = @code, 
curr_series_quan = @curr_series_quan, discount = @discount, discount_demog = @discount_demog, discount_reason_code = @discount_reason_code, 
district_code = @district_code, external_an = @external_an, fencing = @fencing, fin_invoice = @fin_invoice, in_rrbs = @in_rrbs, 
insur_code = @insur_code, interface_code = @interface_code, invoice_insur_doc = @invoice_insur_doc, lawsuit_num = @lawsuit_num, 
meeting_price = @meeting_price, next_tor_date = @next_tor_date, oblignum = @oblignum, oper_code = @oper_code, 
oper_to_pacs_code = @oper_to_pacs_code, original_price = @original_price, paid = @paid, parent_debit_line_code = @parent_debit_line_code, 
parent_form_num = @parent_form_num, parent_oper_code = @parent_oper_code, pay_num_pr_adv = @pay_num_pr_adv, pays = @pays, price = @price, 
price_group_code = @price_group_code, quantity = @quantity, self_pay_price = @self_pay_price, self_type = @self_type, sent_pacs = @sent_pacs, 
series_last_standard = @series_last_standard, series_quan = @series_quan, series_stop_act_date = @series_stop_act_date,
series_stop_date = @series_stop_date, series_stop_fsurg = @series_stop_fsurg, vat = @vat WHERE old_code = @old_code";
        #endregion _BLOCK_OF_DEBITS_AUXILIARY_UPD_TABLES

        #region _BLOCK_OF_TIMETABLE_UPD_TABLES
        internal protected static readonly string TAB_TIMETABLE_UPD_FIELDS = @"SET cust_num = @cust_num, cust_tor_num = @cust_tor_num, 
ddate = @ddate, diarynum = @diarynum, dtime = @dtime, from_inet = @from_inet, insur_code = @insur_code, 
lock_time = @lock_time, mark = @mark, parentdline = @parentdline, status = @status, surg_code = @surg_code, 
tech_code = @tech_code, visit_code = @visit_code WHERE old_code = @old_code";

        internal protected static readonly string TAB_TIMETABREM_UPD_FIELDS = @"SET dline = @dline, rem = @rem WHERE old_code = @old_code";

        internal protected static readonly string TAB_DELAPPOINTMENT_UPD_FIELDS = @"SET cust_num = @cust_num, ddate = @ddate, 
deldate = @deldate, diarynum = @diarynum, dline = @dline, dtime = @dtime, mark = @mark, reason_code = @reason_code, rem = @rem, 
staff_code = @staff_code, status = @status, visit_code = @visit_code WHERE old_code = @old_code";

        internal protected static readonly string TAB_DELREASON_UPD_FIELDS = @"SET reason = @reason WHERE old_code = @old_code";
        #endregion _BLOCK_OF_TIMETABLE_UPD_TABLES

        #region _BLOCK_OF_PRICELIST_UPD_TABLES
        internal protected static readonly string TAB_BUSINESSBRANCHGROUP_UPD_FIELDS = @"SET branch_group_name = @branch_group_name WHERE old_code = @old_code";
/*
        internal protected static readonly string TAB_BUSINESSBRANCH_UPD_FIELDS = @"SET active = @active, address = @address, 
address_sms = @address_sms, app_code_klalit = @app_code_klalit, bituah_leumy_code = @bituah_leumy_code, branch_code = @branch_code, 
branch_group_code = @branch_group_code, branch_name = @branch_name, branch_name_sms = @branch_name_sms, call_cust_place = @call_cust_place, 
code_health_minister = @code_health_minister, code_meuhedet = @code_meuhedet, company_code = @company_code, decoding_branch = @decoding_branch, 
docname = @docname, email = @email, fax = @fax, give_service_code = @give_service_code, header_code = @header_code, header_text = @header_text, 
inet_open = @inet_open, klalit_code_xml = @klalit_code_xml, klalit_root_xml = @klalit_root_xml, leumit_report_name = @leumit_report_name, 
leumit_report_type = @leumit_report_type, mac_file_prefix = @mac_file_prefix, macorgnum = @macorgnum, mahon_code_klalit = @mahon_code_klalit, 
manager = @manager, meuhedet_sapak = @meuhedet_sapak, mobile = @mobile, ot_mahoz_klalit = @ot_mahoz_klalit, outer_code = @outer_code, 
pacs_place = @pacs_place, phone1 = @phone1, phone2 = @phone2, reminder_code = @reminder_code, rrbs_code = @rrbs_code, supmeuhedet = @supmeuhedet, 
zipcode = @zipcode WHERE old_code = @old_code";
*/
        internal protected static readonly string TAB_BUSINESSBRANCH_UPD_FIELDS = @"SET active = @active, address = @address, 
address_sms = @address_sms, app_code_klalit = @app_code_klalit, bituah_leumy_code = @bituah_leumy_code, 
branch_group_code = @branch_group_code, branch_name = @branch_name, branch_name_sms = @branch_name_sms, call_cust_place = @call_cust_place, 
code_health_minister = @code_health_minister, code_meuhedet = @code_meuhedet, company_code = @company_code, decoding_branch = @decoding_branch, 
docname = @docname, email = @email, fax = @fax, give_service_code = @give_service_code, header_code = @header_code, header_text = @header_text, 
inet_open = @inet_open, klalit_code_xml = @klalit_code_xml, klalit_root_xml = @klalit_root_xml, leumit_report_name = @leumit_report_name, 
leumit_report_type = @leumit_report_type, mac_file_prefix = @mac_file_prefix, macorgnum = @macorgnum, mahon_code_klalit = @mahon_code_klalit, 
manager = @manager, meuhedet_sapak = @meuhedet_sapak, mobile = @mobile, ot_mahoz_klalit = @ot_mahoz_klalit, outer_code = @outer_code, 
pacs_place = @pacs_place, phone1 = @phone1, phone2 = @phone2, reminder_code = @reminder_code, rrbs_code = @rrbs_code, supmeuhedet = @supmeuhedet, 
zipcode = @zipcode, old_code = @old_code WHERE branch_code = @branch_code";

        internal protected static readonly string TAB_MAINPRICELIST_UPD_FIELDS = @"SET change_date = @change_date, price = @price WHERE oper_code = @oper_code AND  
insur_code = @insur_code AND date_actual = @date_actual AND district_code = @district_code AND business_branch_code = @business_branch_code AND  
price_group_code = @price_group_code AND surg_code = @surg_code";

        internal protected static readonly string TAB_FREEOPERS_UPD_FIELDS = @"SET business_branch_code = @business_branch_code, 
discount_business_branch_code = @discount_business_branch_code, discount_oper_code = @discount_oper_code, insur_code = @insur_code, 
oper_code = @oper_code, period = @period, time_back = @time_back WHERE old_code = @old_code";

        internal protected static readonly string TAB_SCOPE_UPD_FIELDS = @"SET scope_name = @scope_name WHERE old_code = @old_code";

        internal protected static readonly string TAB_GROUP_UPD_FIELDS = @"SET add_by_group = @add_by_group, applay_vat = @applay_vat, 
branch_by_close = @branch_by_close, check_code = @check_code, check_name = @check_name, clinic_code = @clinic_code, clinic_type = @clinic_type, 
close_target_percent = @close_target_percent, color = @color, divnum = @divnum, fname_str = @fname_str, frequency = @frequency, 
gr_password = @gr_password, gr_type = @gr_type, groups_name = @groups_name, identification = @identification, in_offer = @in_offer, 
inet_open = @inet_open, kod_mahon = @kod_mahon, leumit_ftype = @leumit_ftype, meuhedet_code = @meuhedet_code, meuhedet_sap = @meuhedet_sap, 
min_add_buy_days = @min_add_buy_days, need_clinic = @need_clinic, need_fidings = @need_fidings, need_oblignum = @need_oblignum, 
need_turn_code = @need_turn_code, need_turn_surg = @need_turn_surg, needlawsuit = @needlawsuit, new_mac_interface = @new_mac_interface, 
next_by_discount = @next_by_discount, old_mac_interface = @old_mac_interface, reminder_code = @reminder_code, scope_code = @scope_code, 
second_surg = @second_surg, seif_hahnasa = @seif_hahnasa, sync_oper_ref_surg = @sync_oper_ref_surg, ver_cust_by_tech = @ver_cust_by_tech WHERE old_code = @old_code";

        internal protected static readonly string TAB_SELFPAYFORDEBIT_UPD_FIELDS = @"SET price = @price, decline = @decline, 
district_code = @district_code, group_code = @group_code, insur_code = @insur_code, new_district_code = @new_district_code, 
new_insur_code = @new_insur_code, new_oper_code = @new_oper_code, offer_price = @offer_price, oper_code = @oper_code, 
date_actual = @date_actual, price_group_code = @price_group_code, surg_code = @surg_code WHERE old_code = @old_code";

        internal protected static readonly string TAB_CONVCODES_UPD_FIELDS = @"SET conv_code = @conv_code, conv_name = @conv_name WHERE insur_code = @insur_code AND oper_code = @oper_code";

        // UPDATE FOR conv_codes TABLE ??
        #endregion _BLOCK_OF_PRICELIST_UPD_TABLES

        #region _BLOCK_OF_DOCUMENTS_UPD_TABLES
        internal protected static readonly string TAB_ANSWER_UPD_FIELDS = @"SET cust_num = @cust_num, remark = @remark WHERE old_code = @old_code";
        #endregion _BLOCK_OF_DOCUMENTS_UPD_TABLES

        #region _BLOCK_OF_ADDITIONAL_UPD_TABLES
        internal protected static readonly string TAB_SURGPAY_UPD_FIELDS = @"SET branch_code = @branch_code, date_actual = @date_actual,
description = @description, discaunt_group = @discaunt_group, district_code = @district_code, groups_num = @groups_num, insur_code = @insur_code,
level = @level, oper_user_code1 = @oper_user_code1, oper_user_code2 = @oper_user_code2, percent = @percent, percentadd = @percentadd,
staff_type = @staff_type, sumadd = @sumadd, sumshekel = @sumshekel, surg_code = @surg_code WHERE old_code = @old_code";

        internal protected static readonly string TAB_QUANTITIESPRICELIST_UPD_FIELDS = @"SET keycode = @keycode, price = @price, to_quan = @to_quan WHERE old_code = @old_code";
        #endregion _BLOCK_OF_ADDITIONAL_UPD_TABLES

        #endregion _UPDATE_TABLES_DEFINITIONS
        #region _BLOCK_OF TEMPORARY_TABLES_DEFINITION
        // added on 12/09/2021 : /////////////////////
        internal protected static readonly string SOURCE_DB_AUTHENTICATION_QRY  = "SET TEMPORARY OPTION CONNECTION_AUTHENTICATION='Company=RR Systems;Application=Medical;Signature=000fa55157edb8e14d818eb4fe3db41447146f1571g39f4655dbd367a13689ceda04c5a1af8771cdd54'";
        internal protected static readonly string TEMP_TAB_FILE_TRANSFER_FIELDS = @":src_file_name, :src_dir_name, :tgt_file_name, :tgt_subfolder_name, :file_mark, :code";
        internal protected static readonly string GENERIC_PARAM_TAB_COUNT_QUERY = "SELECT COUNT(*) FROM Creator.t_parameter WHERE par_group = 'system' AND par_owner = 'global' AND par_name LIKE '{0}'";
        internal protected static readonly string [] FILES_TRANSFER_PARAMETERS  = {
            "src_doc_file_library",
            "tgt_doc_file_library",
            "tgt_sql_data_source",
            "tgt_sql_server_name",
            "src_split_library",
            "src_ext_doc_file_lib"  // extended on 24/01/2022
        };
        internal protected static readonly string PARAMETER_TABLE_INSERT_QUERY = "INSERT INTO Creator.t_parameter (par_group, par_owner, par_type, par_name, par_val) VALUES ('system', 'global', 'string', :par_name, :par_val)";
        internal protected static readonly string PARAMETER_TABLE_UPDATE_QUERY = "UPDATE Creator.t_parameter SET par_val = :par_val WHERE par_group = 'system' AND par_owner = 'global' AND par_name = :par_name";
        // end added on 12/09/2021 ///////////////////
        #endregion _BLOCK_OF TEMPORARY_TABLES_DEFINITION

        public static int MinClinicCode;
        public static int MinBusinessBranchCode;
        //public static int IniCustNum;   // ADDED FOR TEST PURPOSES ONLY
        //public static int IniVisitCode; // ADDED FOR TEST PURPOSES ONLY

        public static Dictionary<int, int> InsurerCodes;
        public static Dictionary<int, int> DistrictCodes;
        public static Dictionary<int, int> BranchCodes;
        public static Dictionary<int, int> StatusCodes;
        public static Dictionary<int, int> EmployeeCodes;
        public static Dictionary<int, int> CustomerCodes;
        public static SortedDictionary<string, int> targetCityCodes;
        public static SortedDictionary<int, string> targetCityList; // added on 08/06/2021
        public static SortedDictionary<int, int> targetCitySymbolCodesList; // added on 01/07/2021
        public static Dictionary<int, int> CityCodes;
        public static Dictionary<string, int> DbFoundCityCodesList; // added on 10/06/2021 for test purposes only

        public static Dictionary<int, int> DepartmentCodes;
        public static Dictionary<int, int> SpecializationCodes;
        public static Dictionary<int, int> RoomCodes;
        public static Dictionary<int, int> DiaryCodes;

        public static Dictionary<int, int> ClinicCodes;
        public static Dictionary<int, int> TrnSrgLicenseCodes;
        public static Dictionary<int, int> ReasonVisitCodes;
        public static Dictionary<int, int> ArriveSourceCodes;
        public static Dictionary<int, int> TargetCodes;
        public static Dictionary<int, int> CustVerificatCodes;

        public static Dictionary<int, int> CommonTableCodes;
        public static Dictionary<int, int> OperCodes;
        public static Dictionary<int, int> PriceGroupsCodes;

        public static Dictionary<int, int> VisitCodes;
        public static Dictionary<int, int> DebitCodes;
        public static Dictionary<int, int> TimetableCodes;
        public static Dictionary<int, int> DelAppointmentCodes;
        public static Dictionary<int, int> DelReasonCodes;

        public static Dictionary<int, int> BusinessBranchGroupsCodes;
        public static Dictionary<int, int> BusinessBranchCodes;

        public static Dictionary<int, int> FreeOpersCodes;
        public static Dictionary<int, int> ScopeCodes;
        public static Dictionary<int, int> GroupCodes;
        public static Dictionary<int, int> SelfPayForDebitCodes;
        //public static Dictionary<int, int> FormTypeCodes;   // added on 29/09/2020
        public static Dictionary<int, string> OldFormTypesCodes;    // added on 29/09/2020
        public static Dictionary<string, int> NewFormTypesCodes;    // added on 29/09/2020
        public static Dictionary<int, int> SurgPayCodes;            // added on 21/01/2021
        public static Dictionary<int, int> TableItemsCodes;         // added on 22/06/2021
        public static Dictionary<int, int> FirstDebitInfo;          // added on 30/08/2022

        public static List<string> LicensesList;
        public static List<int> SkippedCustomersList;
        public static List<int> SkippedVisitsList;
        public static List<int> SkippedDebitsList;
        public static List<int> SkippedTimetableList;
        public static List<int> DeletedDebits;                      // added on 30/08/2022

        #endregion _DEFINITIONS

        #region _AUXILIAR_METHODS

        internal protected static string GetErrorMessage(string title, string exception, string innerExceptions)
        {
            return string.Format("{0}:\t{1}. {2}", title, exception, innerExceptions);
        }

        internal protected static string GetErrorMessage(string title, string dbName, string exception, string innerException)
        {
            return string.Format(ERROR_MESSAGE_FORMAT[0], title, dbName, exception, innerException);
        }

        internal protected static string GetErrorMessage(string dbName, string tableName, string exception, string innerException, int row = 0)
        {
            return string.Format(ERROR_MESSAGE_FORMAT[1], dbName, tableName, (row == 0) ? ("") : ("row "), (row == 0) ? ("") : (row.ToString()), exception, innerException);
        }

        // overloaded function added on 28/02/2022 : //////////////////////////////////////////////
        internal protected static string GetErrorMessage(int index, string dbName, string tableName, string exception, string innerException, int row = 0)
        {
            return string.Format(ERROR_MESSAGE_FORMAT[index], dbName, tableName, (row == 0) ? ("") : ("row "), (row == 0) ? ("") : (row.ToString()), exception, innerException);
        }
        // end overloaded function added on 28/02/2022 ////////////////////////////////////////////

        // overloaded function added on 13/04/2022 : ////////////////////////////////////////////// 
        internal protected static string GetErrorMessage(string dbName, string tableName, string primaryKeyName, string primaryKeyVal, string errFieldName, string errFieldValue)
        {
            return string.Format(ERROR_MESSAGE_DELTA_FORMAT,
                dbName, tableName, 
                primaryKeyName, primaryKeyVal, 
                errFieldName, errFieldValue);
        }
        // end overloaded function added on 13/04/2022 ////////////////////////////////////////////
        internal protected static void Update_Error_File(string error)
        {
            if (!string.IsNullOrEmpty(error))
            {
                using (StreamWriter outfile = new StreamWriter(ERROR_LOG_FILE_NAME, false))
                {
                    outfile.Write(DateTime.Now.ToString() + ' ' + error + Environment.NewLine);
                }
                using (StreamWriter outfile = new StreamWriter(ERRORS_LOG_FILE_NAME, true))
                {
                    outfile.Write(DateTime.Now.ToString() + ' ' + error + Environment.NewLine);
                }
            }
        }

        internal protected static void OnInitAuxiliaryParameters()
        {
            MinClinicCode = MinBusinessBranchCode = 1;

            InsurerCodes = new Dictionary<int, int>();
            DistrictCodes = new Dictionary<int, int>();
            BranchCodes = new Dictionary<int, int>();
            StatusCodes = new Dictionary<int, int>();
            EmployeeCodes = new Dictionary<int, int>();
            CustomerCodes = new Dictionary<int, int>();
            targetCityCodes = new SortedDictionary<string, int>();
            targetCityList = new SortedDictionary<int, string>();   // added on 08/06/2021
            CityCodes = new Dictionary<int, int>();
            DbFoundCityCodesList = new Dictionary<string, int>();   // added on 10/06/2021
            targetCitySymbolCodesList = new SortedDictionary<int, int>();   // added on 01/07/2021

            DepartmentCodes = new Dictionary<int, int>();
            SpecializationCodes = new Dictionary<int, int>();
            RoomCodes = new Dictionary<int, int>();
            DiaryCodes = new Dictionary<int, int>();

            TrnSrgLicenseCodes = new Dictionary<int, int>();
            ClinicCodes = new Dictionary<int, int>();
            ReasonVisitCodes = new Dictionary<int, int>();
            ArriveSourceCodes = new Dictionary<int, int>();
            TargetCodes = new Dictionary<int, int>();
            CustVerificatCodes = new Dictionary<int, int>();

            CommonTableCodes = new Dictionary<int, int>();
            OperCodes = new Dictionary<int, int>();
            PriceGroupsCodes = new Dictionary<int, int>();

            VisitCodes = new Dictionary<int, int>();
            DebitCodes = new Dictionary<int, int>();
            TimetableCodes = new Dictionary<int, int>();
            DelAppointmentCodes = new Dictionary<int, int>();
            DelReasonCodes = new Dictionary<int, int>();

            BusinessBranchGroupsCodes = new Dictionary<int, int>();
            BusinessBranchCodes = new Dictionary<int, int>();

            FreeOpersCodes = new Dictionary<int, int>();
            ScopeCodes = new Dictionary<int, int>();
            GroupCodes = new Dictionary<int, int>();
            SelfPayForDebitCodes = new Dictionary<int, int>();
            //FormTypeCodes = new Dictionary<int, int>(); // added on 29/09/2020
            OldFormTypesCodes = new Dictionary<int, string>();  // added on 29/09/2020
            NewFormTypesCodes = new Dictionary<string, int>();  // added on 29/09/2020
            SurgPayCodes = new Dictionary<int, int>();          // added on 21/01/2021
            TableItemsCodes = new Dictionary<int, int>();       // added on 22/06/2021
            FirstDebitInfo = new Dictionary<int, int>();        // added on 30/08/2022

            LicensesList = new List<string>();
            LicensesList.Clear();

            SkippedCustomersList = new List<int>();
            SkippedCustomersList.Clear();

            SkippedVisitsList = new List<int>();
            SkippedVisitsList.Clear();

            SkippedDebitsList = new List<int>();
            SkippedDebitsList.Clear();

            SkippedTimetableList = new List<int>();
            SkippedTimetableList.Clear();

            // added on 30/08/2022 : ////////////
            DeletedDebits = new List<int>();
            DeletedDebits.Clear();
            // end added on 30/08/2022 //////////
        }

        internal protected static string GetParametersSet(string tableName)
        {
            string parameters;
            switch (tableName.ToLower())
            {
                #region _CUSTOMERS_BLOCK
                case "insurers":
                    parameters = TAB_INSURERS_FIELDS;
                    break;
                case "insurerdistricts":
                    parameters = TAB_INSDISTR_FIELDS;
                    break;
                case "insurerbranches":
                    parameters = TAB_INSBRANCH_FIELDS;
                    break;
                case "statuses":
                    parameters = TAB_STATUSES_FIELDS;
                    break;
                case "employees":
                    parameters = TAB_EMPLOYEES_FIELDS;
                    break;
                case "occupation_of_employees":
                    parameters = TAB_EMPLOYEES_OCCUPATION_FIELDS;
                    break;
                case "customers":
                    parameters = TAB_CUSTOMERS_FIELDS;
                    break;
                // case added on 14/06/2021 : /////////////
                case "medicalsheets":
                    parameters = TAB_MEDICAL_SHEETS_FIELDS;
                    break;
                // end case added on 14/06/2021 ///////////
                case "securityquestions":
                    parameters = TAB_SEQURITYQUESTIONS_FIELDS;
                    break;
                case "custsecurityanswers":
                    parameters = TAB_CUST_SEQURANSWERS_FIELDS;
                    break;
                #endregion _CUSTOMERS_BLOCK
                #region _DIARYS_BLOCK
                case "departments":
                    parameters = TAB_DEPARTMENTS_FIELDS;
                    break;
                case "specializations":
                    parameters = TAB_SPECIALIZAT_FIELDS;
                    break;
                case "rooms":
                    parameters = TAB_ROOMS_FIELDS;
                    break;
                case "diarys":
                    parameters = TAB_DIARYS_FIELDS;
                    break;
                case "formtypes":
                    parameters = TAB_FORMTYPES_FIELDS;
                    break;
                #endregion _DIARYS_BLOCK
                #region _VISIT_BLOCK
                case "clinics":
                    parameters = TAB_CLINICS_FIELDS;
                    break;
                case "turnsurgs":
                    parameters = TAB_TURNSURG_FIELDS;
                    break;
                case "reasonvisits":
                    parameters = TAB_REASONVISIT_FIELDS;
                    break;
                case "arrivesources":
                    parameters = TAB_ARRIVESOURCE_FIELDS;
                    break;
                case "targets":
                    parameters = TAB_TARGET_FIELDS;
                    break;
                case "custverifications":
                    parameters = TAB_CUSTVERIFICATION_FIELDS;
                    break;
                case "visits":
                    parameters = TAB_VISIT_FIELDS;
                    break;
                #endregion _VISIT_BLOCK
                #region _DEBITS_BLOCK
                case "commonsimpletables":
                    parameters = TAB_COMMONTABLES_FIELDS;
                    break;
                case "opers":
                    parameters = TAB_OPER_FIELDS;
                    break;
                case "pricegroups":
                    parameters = TAB_PRICEGROUPS_FIELDS;
                    break;
                case "debits":
                    parameters = TAB_DEBITS_FIELDS;
                    break;
                #endregion _DEBITS_BLOCK
                #region _TIMETABLE_BLOCK
                case "timetable":
                    parameters = TAB_TIMETABLE_FIELDS;
                    break;
                case "timetabrems":
                    parameters = TAB_TIMETABREM_FIELDS;
                    break;
                case "delreasons":
                case "delreason":
                    parameters = TAB_DELREASON_FIELDS;
                    break;
                case "delappointments":
                    parameters = TAB_DELAPPOINTMENT_FIELDS;
                    break;
                #endregion _TIMETABLE_BLOCK
                #region _PRICELISTS_BLOCK
                case "businessbranchgroups":
                    parameters = TAB_BUSINESSBRANCHGROUP_FIELDS;
                    break;
                case "businessbranches":
                    parameters = TAB_BUSINESSBRANCH_FIELDS;
                    break;
                case "mainpricelists":
                    parameters = TAB_MAINPRICELIST_FIELDS;
                    break;
                case "freeopers":
                    parameters = TAB_FREEOPERS_FIELDS;
                    break;
                case "scopes":
                    parameters = TAB_SCOPE_FIELDS;
                    break;
                case "groups":
                    parameters = TAB_GROUP_FIELDS;
                    break;
                case "selfpaymentsfordebit":
                    parameters = TAB_SELFPAYFORDEBIT_FIELDS;
                    break;
                case "convcodes":
                    parameters = TAB_CONVCODES_FIELDS;
                    break;
                #endregion _PRICELISTS_BLOCK
                #region _DOCUMENTS_STORES_BLOCK
                case "documentsstore":
                    parameters = TAB_DOCUMENTS_STORES_FIELDS;
                    break;
                case "answer":
                    parameters = TAB_ANSWER_FIELDS;
                    break;
                case "form_outer_doc":
                    parameters = TAB_FORM_OUTER_DOC_FIELDS;
                    break;
                case "documentsstores":
                    parameters = TAB_DOCUMENTS_STORES_FIELDS;
                    break;
                case "visitsimages": // case added on 06/08/2020
                    parameters = TAB_VISITIMAGES_FIELDS;
                    break;
                #endregion _DOCUMENTS_STORES_BLOCK
                #region _ADDITIONS_BLOCK
                case "surgpay":
                    parameters = TAB_SURGPAY_FIELDS;
                    break;
                case "quantitiespricelist":
                    parameters = TAB_QUANTITIESPRICELIST_FIELDS;
                    break;
                case "defaultdistrictforbusinessbranches":
                    parameters = TAB_DEFDISTRICTFORBUSIBRANCHES_FIELDS;
                    break;
                // added on 21/06/2021
                case "cpt4codes":
                    parameters = TAB_CPT4CODES_FIELDS;
                    break;
                case "tableitems":
                    parameters = TAB_TABLEITEMS_FIELDS;
                    break;
                case "employeeopers":
                    parameters = TAB_WORK_OPERS_FIELDS;
                    break;
                // end added on 21/06/2021
                // added on 19/10/2021
                case "simpletablelistmammography":
                    parameters = TAB_MAMMOGRAPH_FIELDS;
                    break;
                // end added on 19/10/2021
                // added on 10/04/2022 : ////////
                case "diaryremarks":
                    parameters = TAB_DIARYREMARKS_FIELDS;
                    break;
                case "managelinerems":
                    parameters = TAB_MANAGELINEREMS_FIELDS;
                    break;
                // end added on 10/04/2022 //////
                #endregion _ADDITIONS_BLOCK
                #region _TEMPORARY_TABLES
                case "tmp_file_transfer":
                    parameters = TEMP_TAB_FILE_TRANSFER_FIELDS;
                    break;
                #endregion _TEMPORARY_TABLES
                default:
                    parameters = string.Empty;
                    break;
            }

            //return parameters;
            return new string(parameters.Where(c => c != '\r' && c != '\n' && c != '\t' && c != ' ').ToArray()).Trim();
        }

        internal protected static void SavePrimaryKeyRelation(int old_code, int new_code, string tableName)
        {
            switch (tableName.ToLower())
            {
                case "insurers":
                    InsurerCodes.Add(old_code, new_code);
                    break;
                case "insurerdistricts":
                    DistrictCodes.Add(old_code, new_code);
                    break;
                case "insurerbranches":
                    BranchCodes.Add(old_code, new_code);
                    break;
                case "statuses":
                    StatusCodes.Add(old_code, new_code);
                    break;
                case "employees":
                    EmployeeCodes.Add(old_code, new_code);
                    break;
                case "customers":
                    CustomerCodes.Add(old_code, new_code);
                    break;
                //----------------------------------------------
                case "departments":
                    DepartmentCodes.Add(old_code, new_code);
                    break;
                case "specializations":
                    SpecializationCodes.Add(old_code, new_code);
                    break;
                case "rooms":
                    RoomCodes.Add(old_code, new_code);
                    break;
                case "diarys":
                    DiaryCodes.Add(old_code, new_code);
                    break;
                //--------------------------------------------
                //case "clinics":
                //    ClinicCodes.Add(old_code, new_code);
                //    break;
                //case "turnsurgs":
                //    TrnSrgLicenseCodes.Add(old_code, new_code);
                //    break;
                case "reasonvisits":
                    ReasonVisitCodes.Add(old_code, new_code);
                    break;
                case "arrivesources":
                    ArriveSourceCodes.Add(old_code, new_code);
                    break;
                case "targets":
                    TargetCodes.Add(old_code, new_code);
                    break;
                case "custverifications":
                    CustVerificatCodes.Add(old_code, new_code);
                    break;
                case "visits":
                    VisitCodes.Add(old_code, new_code);
                    break;
                //---------------------------------------------
                case "commonsimpletables":
                    CommonTableCodes.Add(old_code, new_code);
                    break;
                case "opers":
                    OperCodes.Add(old_code, new_code);
                    break;
                case "pricegroups":
                    PriceGroupsCodes.Add(old_code, new_code);
                    break;
                case "debits":
                    DebitCodes.Add(old_code, new_code);
                    break;
                case "timetable":
                    TimetableCodes.Add(old_code, new_code);
                    break;
                case "delreasons":
                    DelReasonCodes.Add(old_code, new_code);
                    break;
                case "delappointments":
                    DelAppointmentCodes.Add(old_code, new_code);
                    break;
                case "businessbranchgroups":
                    BusinessBranchGroupsCodes.Add(old_code, new_code);
                    break;
                case "freeopers":
                    FreeOpersCodes.Add(old_code, new_code);
                    break;
                case "scopes":
                    ScopeCodes.Add(old_code, new_code);
                    break;
                case "groups":
                    GroupCodes.Add(old_code, new_code);
                    break;
                case "selfpayfordebit":
                    SelfPayForDebitCodes.Add(old_code, new_code);
                    break;
                // --------------------------------------------
                case "surgpay": // added on 21/01/2021
                    SurgPayCodes.Add(old_code, new_code);
                    break;
                case "tableitems":
                    TableItemsCodes.Add(old_code, new_code);
                    break;
            }
        }

        internal protected static string GetDefaultValue(string tableName, string fieldName, string typeName)
        {
            string ret = null;

            switch (tableName.ToLower())
            {
                case "insurers":
                    switch (fieldName)
                    {
                        case "withmaam":
                        case "selfpay":
                        case "per_visit":
                        case "per_quarter":
                        case "pay_const":
                        case "needoblig":
                        case "needdistrictindebit":
                        case "invoice_per_cust":
                        case "invoice_per_scope":
                        case "display_price":
                        case "offer_price_permission":
                        case "with_agreement_code":
                        case "government_insur":
                        case "inet_open":
                        case "need_turn_agent":
                        case "need_clinic":
                        case "no_ref":
                        case "receiving_sms":
                        case "oow_forms":
                        case "need_turn_surg":
                        case "need_turn_code":
                            ret = "n";
                            break;
                        case "charge":
                            ret = "0";
                            break;
                        case "active":
                            ret = "1";
                            break;
                        case "in_payment":
                        case "set_pat_quan":
                            ret = "y";
                            break;
                        case "ascii_path":
                            ret = "NUL";
                            break;
                        default:
                            ret = string.Empty;
                            break;
                    }
                    break;
                case "insurerdistricts":
                    switch (fieldName)
                    {
                        case "withmaam":
                            ret = null;
                            break;
                        case "invoice_per_visit":
                            ret = "n";
                            break;
                        case "is_active":
                            ret = "y";
                            break;
                        default:
                            ret = DBNull.Value.ToString();  // null;
                            break;
                    }
                    break;
                case "insurerbranches":
                    switch (fieldName)
                    {
                        case "is_active":
                            ret = "y";
                            break;
                        default:
                            ret = string.Empty;
                            break;
                    }
                    break;
                case "employees":
                    switch (fieldName)
                    {
                        case "active":
                        case "mammo_upd_perm":
                            ret = "y";
                            break;
                        case "all_dep":
                        case "discount_p":
                           ret = "0";
                            break;
                        //==========================
                        case "slevel":
                            //case "city_code":
                            ret = "1";  // numeric!!!
                            break;
                        //==============================
                        case "signature_perm":
                        case "dominant_discount":
                        case "immediate_app":
                        case "need_reduce":
                        case "need_ref_oper_rel":
                        case "offset_commision":
                        case "pay_by_session":
                        case "pay_by_visit":
                        case "percent_compensation":
                        case "rrbs_emp":
                        case "tmr_emp":
                        case "hide_debit_price":
                            ret = "n";
                            break;
                        case "first_name":
                        case "last_name":
                        case "nickname":
                            ret = "";
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "customers":
                    switch (fieldName)
                    {
                        case "mailing":
                        case "active":
                        case "jump_sensitivity":
                        case "get_reminder_sms":
                            ret = "y";
                            break;
                        case "sex":
                            ret = "";
                            break;
                        case "smoker":
                            ret = "a";
                            break;
                        case "with_password":
                        case "palestinian":
                            ret = "n";
                            break;
                        case "prefix":
                            ret = "0";
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty;
                            break;
                    }
                    break;
                case "diarys":
                    switch (fieldName)
                    {
                        case "absorb":
                        case "add_auto":
                        case "ans_ready":
                        case "catch_by_need_surg":
                        case "change_time_jump_msg":
                        case "clicks_dos":
                        case "clicks_ftp":
                        case "cr_agfa":
                        case "double_tor":
                        case "email_cust_tmr":
                        case "imdsoft":
                        case "immediate_app":
                        case "inet_open":
                        case "is_remainder":
                        case "is_reminder_sms":
                        case "jump_message":
                        case "jump_week":
                        case "kameleon":
                        case "need_smoker":
                        case "need_verification":
                        case "rapid_acess_xml":
                        case "second_surg":
                        case "softov":
                        case "surg_must":
                        case "thank_visit":
                        case "with_cust_tor":
                        case "with_resources":
                        case "withtime":
                        case "isRemoted":
                            ret = "n";
                            break;
                        case "active":
                        case "auto_fsurg":
                        case "need_pacs":
                            ret = "y";
                            break;
                        case "lines_per_t1":
                        case "lines_per_t2":
                        case "lines_per_t3":
                        case "lines_per_t4":
                        case "lines_per_t5":
                        case "lines_per_t6":
                        case "lines_per_t7":
                        case "permission_type":
                        case "print_label_quan":
                        case "type_diary":
                            ret = "1";
                            break;
                        case "space_t1":
                        case "space_t2":
                        case "space_t3":
                        case "space_t4":
                        case "space_t5":
                        case "space_t6":
                        case "space_t7":
                            ret = "15";
                            break;
                        case "from_date":
                        case "to_date":
                            ret = DateTime.Now.ToString();
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "clinics":
                    switch (fieldName)
                    {
                        case "independent":
                            ret = "n";
                            break;
                        case "clinic_name":
                            ret = "";
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "turnsurgs":
                    switch (fieldName)
                    {
                        case "active":
                            ret = "y";
                            break;
                        case "cd":
                        case "film":
                        case "need_reduce":
                            ret = "n";
                            break;
                        case "last_name":
                            ret = "";
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "reasonvisits":
                    switch (tableName)
                    {
                        case "reason_name":
                            ret = "";
                            break;
                        default:
                            ret = string.Empty;
                            break;
                    }
                    break;
                case "arrivesources":
                    switch (fieldName)
                    {
                        case "source_name":
                            ret = "";
                            break;
                        default:
                            ret = string.Empty;
                            break;
                    }
                    break;
                case "targets":
                    switch (fieldName)
                    {
                        case "targetname":
                            ret = "";
                            break;
                        case "active":
                            ret = "y";
                            break;
                        case "add_date":
                            ret = DBNull.Value.ToString();  // string.Empty;
                            break;
                        default:
                            ret = string.Empty;
                            break;
                    }
                    break;
                case "visits":
                    switch (fieldName)
                    {
                        case "active":
                            ret = "y";
                            break;
                        case "decoding_type":
                            ret = "s";
                            break;
                        case "add_act":
                        case "from_inet":
                        case "is_email_tmr":
                        case "is_from_tmr":
                        case "treate_checked":
                        case "with_password":
                            ret = "n";
                            break;
                        case "auto_date":
                        case "change_status_date":
                        case "date_actual":
                        case "placement_date":
                        case "visit_date":
                            ret = DateTime.Today.ToShortDateString();
                            break;
                        case "placement_time":
                        case "auto_time":
                        case "change_status_time":
                            ret = DateTime.Now.ToShortTimeString();
                            break;
                        case "clinic_code":
                            ret = DBNull.Value.ToString();  // MinClinicCode.ToString();
                            break;
                        case "branch_code":
                            ret = "1";  //DBNull.Value.ToString();  // replaced from NULL to 1 according to Michael's directive  ;
                            break;
                        default:
                            if (typeName == "String"    || typeName == "Char"       ||
                                typeName == "Date"      || typeName == "DateTime"   ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "commonsimpletables":
                    switch (fieldName)
                    {
                        case "active":
                            ret = "y";
                            break;
                        case "old_code":
                        case "interface_code":
                            ret = DBNull.Value.ToString();
                            break;
                        default:
                            ret = string.Empty;
                            break;
                    }
                    break;
                case "opers":
                    switch (fieldName)
                    {
                        case "active":
                        case "for_pacs":
                        case "need_decoding":
                        case "reminder_send":
                            ret = "y";
                            break;
                        case "blocked_mac":
                        case "inet_open":
                        case "pay_const":
                        case "per_quarter":
                        case "self_participation":
                        case "sum_time":
                        case "tosefet":
                            ret = "n";
                            break;
                        case "sex":
                            ret = "a";
                            break;
                        case "oper_state":
                            ret = "o";
                            break;
                        case "series_quan":
                        case "sale":
                            ret = "0";
                            break;
                        case "pay_number":
                            ret = "1";
                            break;
                        case "oper_disp":
                            ret = "3";
                            break;
                        case "discount_p":
                            ret = "100";
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "pricegroups":
                    switch (fieldName)
                    {
                        case "ative":
                            ret = "y";
                            break;
                        default:
                            ret = string.Empty;
                            break;
                    }
                    break;
                case "debits":
                    switch (fieldName)
                    {
                        case "fencing":
                        case "paid":
                        case "in_rrbs":
                        case "sent_pacs":
                            ret = "n";
                            break;
                        case "price":
                        case "vat":
                            ret = "0";
                            break;
                        case "quantity":
                            ret = "1";
                            break;
                        case "progress_status":
                            ret = "10";
                            break;
                        case "decoding_type":
                            ret = "40";
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            // defined into separated condition on 13/06/2021 : ////
                            else if (typeName == "Date" || typeName == "DateTime")
                                ret = null;
                            // end defined into separated condition on 13/06/2021 //
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "timetable":
                    if (typeName == "String" || typeName == "Char" ||
                        typeName == "Date" || typeName == "DateTime" ||
                        typeName == "Object")
                        ret = DBNull.Value.ToString();
                    else
                        ret = string.Empty; // null; 
                    break;
                case "delappointments":
                    switch (fieldName)
                    {
                        case "deldate":
                            ret = DateTime.Now.ToString();
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null;
                            break;
                    }
                    break;
                case "businessbranchgroups":
                    ret = string.Empty;
                    break;
                case "businessbranches":
                    switch (fieldName)
                    {
                        case "active":
                            ret = "y";
                            break;
                        case "inet_open":
                            ret = "n";
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "mainpricelists":
                    switch (fieldName)
                    {
                        case "change_date":
                            ret = DateTime.Now.ToString();
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "freeopers":
                    switch (fieldName)
                    {
                        case "business_branch_code":
                        case "discount_business_branch_code":
                        case "discount_oper_code":
                        case "insur_code":
                        case "oper_code":
                        case "time_back":
                            ret = "0";
                            break;
                        case "period":
                            ret = "m";
                            break;
                        default:
                            ret = DBNull.Value.ToString();
                            break;
                    }
                    break;
                case "scopes":
                    ret = string.Empty;
                    break;
                case "groups":
                    switch (fieldName)
                    {
                        case "add_by_group":
                        case "branch_by_close":
                        case "inet_open":
                        case "need_clinic":
                        case "need_oblignum":
                        case "need_turn_code":
                        case "need_turn_surg":
                        case "needlawsuit":
                        case "old_mac_interface":
                        case "second_surg default":
                        case "sync_oper_ref_surg":
                        case "ver_cust_by_tech":
                            ret = "n";
                            break;
                        case "applay_vat":
                        case "in_offer":
                        case "need_fidings":
                        case "new_mac_interface":
                            ret = "y";
                            break;
                        case "close_target_percent":
                        case "min_add_buy_days":
                            ret = "0";
                            break;
                        case "divnum":
                        case "frequency":
                            ret = "1";
                            break;
                        case "next_by_discount":
                            ret = "0.0";
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "selfpaymentsfordebit":
                    switch (fieldName)
                    {
                        case "price":
                        case "insur_code":
                        case "new_insur_code":
                        case "new_oper_code":
                        case "offer_price":
                        case "oper_code":
                            ret = "0";
                            break;
                        case "decline":
                            ret = "n";
                            break;
                        case "date_actual":
                            ret = DateTime.MinValue.ToString();
                            break;
                        case "district_code":
                        case "group_code":
                        case "new_district_code":
                        case "price_group_code":
                        case "surg_code":
                            ret = DBNull.Value.ToString();
                            break;
                        default:
                            if (typeName == "String" || typeName == "Char" ||
                                typeName == "Date" || typeName == "DateTime" ||
                                typeName == "Object")
                                ret = DBNull.Value.ToString();
                            else
                                ret = string.Empty; // null; 
                            break;
                    }
                    break;
                case "convcodes":
                    ret = string.Empty;
                    break;
                case "surgpay":
                    switch (fieldName)
                    {
                        case "percent":
                        case "sumshekel":
                        case "sumadd":
                        case "percentadd":
                            ret = "0";
                            break;
                    }
                    break;
                case "managelinerems":  // case added on 10/04/2022
                    switch (fieldName)
                    {
                        case "locked":
                            ret = "n";
                            break;
                    }
                    break;
            } // end of switch by Table Name

            return ret;
        }

        internal protected static int GetNewCode(int oldCode, string tableName, string fieldName = "")
        {
            int ret = 0;
            int newCode = 0;
            string errorMessage, exception = null, innerException = null;

            try
            {
                switch (tableName.ToLower())
                {
                    case "insurerdistricts":
                        if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                            ret = newCode;
                        break;
                    case "insurerbranches":
                        switch (fieldName)
                        {
                            case "district_code":
                                if (DistrictCodes.Count > 0 && DistrictCodes.ContainsKey(oldCode) && DistrictCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "city_code":
                                if (CityCodes.Count > 0 && CityCodes.ContainsKey(oldCode) && CityCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "customers":
                        switch (fieldName)
                        {
                            case "branch_code":
                                if (BranchCodes.Count > 0 && BranchCodes.ContainsKey(oldCode) && BranchCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "insur_code":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "district_code":
                                if (DistrictCodes.Count > 0 && DistrictCodes.ContainsKey(oldCode) && DistrictCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "status_code":
                                if (StatusCodes.Count > 0 && StatusCodes.ContainsKey(oldCode) && StatusCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "adviser_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "city_code":
                                if (CityCodes.Count > 0 && CityCodes.ContainsKey(oldCode) && CityCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "employee":
                        switch (fieldName)
                        {
                            case "city_code":
                                if (CityCodes.Count > 0 && CityCodes.ContainsKey(oldCode) && CityCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "occupation_of_employees":
                        switch (fieldName)
                        {
                            case "demographic_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "diarys":
                        switch (fieldName)
                        {
                            case "dep_code":
                                if (DepartmentCodes.Count > 0 && DepartmentCodes.ContainsKey(oldCode) && DepartmentCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "speccode":
                                if (SpecializationCodes.Count > 0 && SpecializationCodes.ContainsKey(oldCode) && SpecializationCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "roomcode":
                                if (RoomCodes.Count > 0 && RoomCodes.ContainsKey(oldCode) && RoomCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "surg_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "insur_code_add":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "clinics":
                        switch (fieldName)
                        {
                            case "insur_code":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "turnsurgs":
                        switch (fieldName)
                        {
                            case "agent_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "visits":
                        switch (fieldName)
                        {
                            case "adviser_code":
                            case "agent_code":
                            case "clerc2_code":
                            case "clerk_code":
                            case "fsurg_code":
                            case "ftech_code":
                            case "prime_adviser_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "branch_code":
                                //if (BranchCodes.Count > 0 && BranchCodes.ContainsKey(oldCode) && BranchCodes.TryGetValue(oldCode, out newCode))
                                //if (BusinessBranchCodes.Count > 0 && BusinessBranchCodes.ContainsKey(oldCode) && BusinessBranchCodes.TryGetValue(oldCode, out newCode))
                                //    ret = newCode;
                                break;
                            case "cust_num":
                                if (CustomerCodes.Count > 0 && CustomerCodes.ContainsKey(oldCode) && CustomerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "dep_code":
                                if (DepartmentCodes.Count > 0 && DepartmentCodes.ContainsKey(oldCode) && DepartmentCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "room_code":
                                if (RoomCodes.Count > 0 && RoomCodes.ContainsKey(oldCode) && RoomCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            //case "clinic_code":
                            //    if (ClinicCodes.Count > 0 && ClinicCodes.ContainsKey(oldCode) && ClinicCodes.TryGetValue(oldCode, out newCode))
                            //        ret = newCode;
                            //    break;
                            //case "license":
                            //    if (TrnSrgLicenseCodes.Count > 0 && TrnSrgLicenseCodes.ContainsKey(oldCode) && TrnSrgLicenseCodes.TryGetValue(oldCode, out newCode))
                            //        ret = newCode;
                            //    break;
                            case "reasonvisit_code":
                                if (ReasonVisitCodes.Count > 0 && ReasonVisitCodes.ContainsKey(oldCode) && ReasonVisitCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "source_code":
                                if (ArriveSourceCodes.Count > 0 && ArriveSourceCodes.ContainsKey(oldCode) && ArriveSourceCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "target_code":
                                if (TargetCodes.Count > 0 && TargetCodes.ContainsKey(oldCode) && TargetCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "verification_code":
                                if (CustVerificatCodes.Count > 0 && CustVerificatCodes.ContainsKey(oldCode) && CustVerificatCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "debits":
                        switch (fieldName)
                        {
                            case "code":    // case added on 24/11/2019 
                                if (VisitCodes.Count > 0 && VisitCodes.ContainsKey(oldCode) && VisitCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "discount_reason_code":
                                if (CommonTableCodes.Count > 0 && CommonTableCodes.ContainsKey(oldCode) && CommonTableCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "oper_code":
                                if (OperCodes.Count > 0 && OperCodes.ContainsKey(oldCode) && OperCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "price_group_code":
                                if (PriceGroupsCodes.Count > 0 && PriceGroupsCodes.ContainsKey(oldCode) && PriceGroupsCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "branch_code":
                                if (BranchCodes.Count > 0 && BranchCodes.ContainsKey(oldCode) && BranchCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "district_code":
                                if (DistrictCodes.Count > 0 && DistrictCodes.ContainsKey(oldCode) && DistrictCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "insur_code":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            // added on 25/05/2021
                            case "line_code":
                                if (DebitCodes.Count > 0 && DebitCodes.ContainsKey(oldCode) && DebitCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                                // end added on 25/05/2021
                        }
                        break;
                    case "timetable":
                        switch (fieldName)
                        {
                            case "diarynum":  // added on 28/11/2019
                                if (DiaryCodes.Count > 0 && DiaryCodes.ContainsKey(oldCode) && DiaryCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "cust_num":
                                if (CustomerCodes.Count > 0 && CustomerCodes.ContainsKey(oldCode) && CustomerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "insur_code":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "surg_code":
                            case "tech_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "visit_code":
                                //case "Visits_code":
                                if (VisitCodes.Count > 0 && VisitCodes.ContainsKey(oldCode) && VisitCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "timetabrems":
                        switch (fieldName)
                        {
                            case "dline":
                                if (TimetableCodes.Count > 0 && TimetableCodes.ContainsKey(oldCode) && TimetableCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "delappointments":
                        switch (fieldName)
                        {
                            case "cust_num":
                                if (CustomerCodes.Count > 0 && CustomerCodes.ContainsKey(oldCode) && CustomerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "diarynum":
                                if (DiaryCodes.Count > 0 && DiaryCodes.ContainsKey(oldCode) && DiaryCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "reason_code":
                                if (DelReasonCodes.Count > 0 && DelReasonCodes.ContainsKey(oldCode) && DelReasonCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "staff_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "visit_code":
                                if (VisitCodes.Count > 0 && VisitCodes.ContainsKey(oldCode) && VisitCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "businessbranches":
                        switch (fieldName)
                        {
                            case "branch_group_code":
                                if (BusinessBranchGroupsCodes.Count > 0 && BusinessBranchGroupsCodes.ContainsKey(oldCode) && BusinessBranchGroupsCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "city_code":
                                if (CityCodes.Count > 0 && CityCodes.ContainsKey(oldCode) && CityCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "mainpricelists":
                        switch (fieldName)
                        {
                            //case "business_branch_code":
                            //    if (BusinessBranchCodes.Count > 0 && BusinessBranchCodes.ContainsKey(oldCode) && BusinessBranchCodes.TryGetValue(oldCode, out newCode))
                            //        ret = newCode;
                            //    break;
                            case "district_code":
                                if (DistrictCodes.Count > 0 && DistrictCodes.ContainsKey(oldCode) && DistrictCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "insur_code":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "oper_code":
                                if (OperCodes.Count > 0 && OperCodes.ContainsKey(oldCode) && OperCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "price_group_code":
                                if (PriceGroupsCodes.Count > 0 && PriceGroupsCodes.ContainsKey(oldCode) && PriceGroupsCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "surg_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "freeopers":
                        switch (fieldName)
                        {
                            case "business_branch_code":
                                ret = newCode = oldCode;
                                break;
                            case "discount_business_branch_code":
                                //if (BusinessBranchCodes.Count > 0 && BusinessBranchCodes.ContainsKey(oldCode) && BusinessBranchCodes.TryGetValue(oldCode, out newCode))
                                //    ret = newCode;
                                break;
                            case "discount_oper_code":
                            case "oper_code":
                                if (OperCodes.Count > 0 && OperCodes.ContainsKey(oldCode) && OperCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "insur_code":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "groups":
                        switch (fieldName)
                        {
                            case "scope_code":
                                if (ScopeCodes.Count > 0 && ScopeCodes.ContainsKey(oldCode) && ScopeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "opers":
                        switch (fieldName)
                        {
                            case "oper_grouprepnum":
                                if (GroupCodes.Count > 0 && GroupCodes.ContainsKey(oldCode) && GroupCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "selfpaymentsfordebit":
                        switch (fieldName)
                        {
                            case "district_code":
                            case "new_district_code":
                                if (DistrictCodes.Count > 0 && DistrictCodes.ContainsKey(oldCode) && DistrictCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "group_code":
                                if (GroupCodes.Count > 0 && GroupCodes.ContainsKey(oldCode) && GroupCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "insur_code":
                            case "new_insur_code":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "oper_code":
                            case "new_oper_code":
                                if (OperCodes.Count > 0 && OperCodes.ContainsKey(oldCode) && OperCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "price_group_code":
                                if (PriceGroupsCodes.Count > 0 && PriceGroupsCodes.ContainsKey(oldCode) && PriceGroupsCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "surg_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "convcodes":
                        switch (fieldName)
                        {
                            case "insur_code":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "oper_code":
                                if (OperCodes.Count > 0 && OperCodes.ContainsKey(oldCode) && OperCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "documentsstores":
                        switch (fieldName)
                        {
                            case "visit_code":
                                if (VisitCodes.Count > 0 && VisitCodes.ContainsKey(oldCode) && VisitCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "cust_num":
                                if (CustomerCodes.Count > 0 && CustomerCodes.ContainsKey(oldCode) && CustomerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    // added on 21/01/2021 : ////
                    case "surgpay":
                        switch (fieldName)
                        {
                            case "surg_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "district_code":
                                if (DistrictCodes.Count > 0 && DistrictCodes.ContainsKey(oldCode) && DistrictCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "groups_num":
                                if (GroupCodes.Count > 0 && GroupCodes.ContainsKey(oldCode) && GroupCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "insur_code":
                                if (InsurerCodes.Count > 0 && InsurerCodes.ContainsKey(oldCode) && InsurerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "oper_user_code1":
                            case "oper_user_code2":
                                if (OperCodes.Count > 0 && OperCodes.ContainsKey(oldCode) && OperCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "quantitiespricelist":
                        switch (fieldName)
                        {
                            case "keycode":
                                if (SurgPayCodes.Count > 0 && SurgPayCodes.ContainsKey(oldCode) && SurgPayCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                // condition added on 04/11/2021 : ///////
                                else
                                    ret = DEFAULT_FKEY_VALUE;
                                // end condition added on 04/11/2021 /////
                                break;
                        }
                        break;
                    // end added on 21/01/2021 //
                    // added on 28/01/2021 ://///
                    case "defaultdistrictforbusinessbranches":
                        switch (fieldName)
                        {
                            case "business_branch_code":
                                //if (BusinessBranchCodes.Count > 0 && BusinessBranchCodes.ContainsKey(oldCode) && BusinessBranchCodes.TryGetValue(oldCode, out newCode))
                                //    ret = newCode;
                                break;
                            case "district_code":
                                if (DistrictCodes.Count > 0 && DistrictCodes.ContainsKey(oldCode) && DistrictCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    // end added on 28/01/2021 //
                    // added on 26/05/2021 : ////
                    case "custsecurityanswers":
                        switch (fieldName)
                        {
                            case "cust_num":
                                if (CustomerCodes.Count > 0 && CustomerCodes.ContainsKey(oldCode) && CustomerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    // end added on 26/05/2021 //
                    // added on 14/06/2021 : ////
                    case "medicalsheets":
                        switch (fieldName)
                        {
                            case "cust_num":
                                if (CustomerCodes.Count > 0 && CustomerCodes.ContainsKey(oldCode) && CustomerCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    // end added on 14/06/2021 //
                    // added on 20/09/2021 : /////
                    case "employeeopers":
                        switch (fieldName)
                        {
                            case "worker_code":
                                if (EmployeeCodes.Count > 0 && EmployeeCodes.ContainsKey(oldCode) && EmployeeCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "oper_code":
                                if (OperCodes.Count > 0 && OperCodes.ContainsKey(oldCode) && OperCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    // end added on 20/09/2021 //
                    // added on 10/04/2022 : ////
                    case "diaryremarks":
                        switch (fieldName)
                        {
                            case "diaryremark_diarynum":
                                if (DiaryCodes.Count > 0 && DiaryCodes.ContainsKey(oldCode) && DiaryCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    case "managelinerems":
                        switch (fieldName)
                        {
                            case "dline":
                                if (TimetableCodes.Count > 0 && TimetableCodes.ContainsKey(oldCode) && TimetableCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                            case "diary_num":
                                if (DiaryCodes.Count > 0 && DiaryCodes.ContainsKey(oldCode) && DiaryCodes.TryGetValue(oldCode, out newCode))
                                    ret = newCode;
                                break;
                        }
                        break;
                    // end added on 10/04/2022 //
                }
            }
            catch (ArgumentException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (KeyNotFoundException ex)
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
                    errorMessage = string.Format("Failed to get new code by old code {0} for record {1}.{2}\n{3}. {4}", oldCode, tableName, fieldName, exception, innerException);
                    //MessageBox.Show(errorMessage, DataLayer.TRANSFER_ERROR);
                    Update_Error_File(errorMessage);
                }
            }

            return ret;
        }

        internal protected static int GetNewCode(string Key, string tableName, string fieldName = "")
        {
            int ret = 0;
            int newCode = 0;
            string errorMessage, exception = null, innerException = null;

            try
            {
                switch (tableName.ToLower())
                {
                    case "cities":
                        if (targetCityCodes.ContainsKey(Key) && targetCityCodes.TryGetValue(Key, out newCode))
                            ret = newCode;
                        else
                            ret = targetCityCodes.Where(a => a.Key.Contains(Key)).ToDictionary(a => a.Key, a => a.Value).FirstOrDefault().Value;    // added on 01/07/2021
                        break;
                }
            }
            catch (ArgumentNullException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (ArgumentException ex)
            {
                exception = ex.Message;
                innerException = (ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)) ? ex.InnerException.Message : "";
            }
            catch (KeyNotFoundException ex)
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
                    errorMessage = string.Format("Failed to get code value by Key {0} for record {1}.{2}\n{3}. {4}", Key, tableName, fieldName, exception, innerException);
                    //MessageBox.Show(errorMessage, DataLayer.TRANSFER_ERROR);
                    Update_Error_File(errorMessage);
                    ret = 0;    // added on 01/07/2021
                }
            }

            return ret;
        }

        internal protected static bool IsNullableNumericField(string fieldName, string tableName)
        {
            bool ret = false;
            switch (tableName.ToLower())
            {
                case "employees":
                    switch (fieldName)
                    {
                        case "sum":
                        case "sum_for_day":
                        case "tax":
                        case "sum_payment1":
                        case "sum_payment2":
                            ret = true;
                            break;
                    }
                    break;
                case "opers":
                    switch (fieldName)
                    {
                        case "costaverage":
                        case "icd9":
                            ret = true;
                            break;
                    }
                    break;
                case "debits":
                    switch (fieldName)
                    {
                        case "discount":
                        case "meeting_price":
                        case "original_price":
                        case "price":
                        case "self_pay_price":
                        case "vat":
                            ret = true;
                            break;
                    }
                    break;
                case "groups":
                    switch (fieldName)
                    {
                        case "close_target_percent":
                        case "next_by_discount":
                            ret = true;
                            break;
                    }
                    break;
                case "selfpaymentsfordebit":
                    switch (fieldName)
                    {
                        case "price":
                        case "offer_price":
                            ret = true;
                            break;
                    }
                    break;
                case "visits":
                    switch (fieldName)
                    {
                        case "weight":
                        case "height":
                        case "cust_height":
                        case "cust_weght":
                            ret = true;
                            break;
                    }
                    break;
            }

            return ret;
        }

        internal protected static bool IsNullableDateTimeField(string tableName, string fieldName)
        {
            bool ret = true;
            switch (tableName.ToLower())
            {
                case "customers":
                    switch (fieldName)
                    {
                        case "created_record":
                        case "updated_record":
                            ret = false;
                            break;
                    }
                    break;
                case "visits":
                    switch (fieldName)
                    {
                        case "date_actual":
                        case "visit_date":
                            ret = false;
                            break;
                    }
                    break;
                // case added on 15/06/2020 : ////
                case "timetable":
                case "delappointments":
                    switch (fieldName)
                    {
                        case "ddate":
                            ret = false;
                            break;
                    }
                    break;
                case "surgpay":
                    switch (fieldName)
                    {
                        case "date_actual":
                            ret = false;
                            break;
                    }
                    break;
               // end case added on 15/06/2020 //////
            }

            return ret;
        }

        internal protected static bool CheckDateTimeColValue(string date, string fieldName, string srcTableName, int row)
        {
            bool ret = true;

            DateTime currDate = Convert.ToDateTime(date);
            DateTime corrDate = new DateTime();
            DateTime miniDate = new DateTime(1900, 1, 1);
            DateTime maxiDate = DateTime.Now.AddYears(10);  // instead of (2) - corrected on 25/04/2022
            bool correct = DateTime.TryParseExact(currDate.ToShortDateString(), "dd/MM/yyyy", null, DateTimeStyles.NoCurrentDateDefault, out corrDate);
            if (correct && /*DateTime.Compare(currDate, corrDate) == 0 && */currDate >= miniDate && currDate <= maxiDate)
            {
                return true;
            }
            else
            {
                ret = false;
                string errorMsg = string.Format(DATETIME_ERROR_FORMAT, date, srcTableName, fieldName, row);
                Update_Error_File(errorMsg);
            }

            return ret;
        }

        // added on 25/04/2022 : ////////////////////////////////////
        internal protected static object GetCorrectedDate(string param_date)
        {
            object ret = new object();
            DateTime currentDate = Convert.ToDateTime(param_date);
            DateTime correctDate = new DateTime();
            DateTime minimumDate = new DateTime(1992, 1, 1);
            DateTime maximumDate = DateTime.Now.AddYears(10);
            bool correct = DateTime.TryParseExact(currentDate.ToShortDateString(), "dd/MM/yyyy", null, DateTimeStyles.NoCurrentDateDefault, out correctDate);
            if (!correct)
            {
                ret = null;
            }
            else
            {
                if (correctDate > DateTime.Now)
                {
                    if (correctDate.Year > maximumDate.Year)
                        ret = null;
                    else
                        ret = correctDate as object;
                }
                else
                {
                    if (correctDate.Year < minimumDate.Year)
                        ret = new DateTime(MIN_DEFAULT_YEAR, 1, 1); //2022
                    else
                        ret = correctDate as object;
                }
            }
            return null;
        }
        // end added on 25/04/2022 //////////////////////////////////

        internal protected static int GetCityCode(string cityName)
        {
            int ret = 1, cityCode = 0;

            if (!string.IsNullOrEmpty(cityName))
            {
                if (targetCityCodes != null &&
                    targetCityCodes.Count > 0 &&
                    targetCityCodes.ContainsKey(cityName) &&
                    targetCityCodes.TryGetValue(cityName, out cityCode))
                    ret = cityCode;
            }

            return ret;
        }

        internal protected static bool IsSpecialFieldType(string tableName, string fieldName, string field_value, ref string alter_value)
        {
            bool ret = false;

            switch (tableName.ToLower())
            {
                case "customers":
                    switch (fieldName)
                    {
                        case "sex":
                            if (!string.IsNullOrEmpty(field_value) && (field_value == "ז" || field_value == "נ"))
                            {
                                alter_value = (field_value == "ז") ? "m" : "f";
                                ret = true;
                            }
                            else
                                alter_value = field_value;
                            break;
                    }
                    break;
                case "debits":
                    switch (fieldName)
                    {
                        case "paid":
                            if (!string.IsNullOrEmpty(field_value) && (field_value == "0" || field_value == "1"))
                            {
                                alter_value = (field_value == "0") ? "n" : "y";
                                ret = true;
                            }
                            else
                                alter_value = field_value;
                            break;
                    }
                    break;
            }

            return ret;
        }

        internal protected static bool IsSpecialFieldType1(string targetTableName, string fieldName, ref string alter_fieldName)
        {
            bool ret = false;

            switch (targetTableName.ToLower())
            {
                case "turnsurgs":
                    switch (fieldName)
                    {
                        case "last_name":
                        case "first_name":
                            alter_fieldName = "surgname";
                            ret = true;
                            break;
                    }
                    break;
                case "businessbranches":
                    switch (fieldName)
                    {
                        case "call_cust_place":
                            alter_fieldName = "callcustlib";
                            ret = true;
                            break;
                    }
                    break;
                case "groups":
                    switch (fieldName)
                    {
                        case "meuhedet_sap":
                            alter_fieldName = "supmeuhedet";
                            ret = true;
                            break;
                    }
                    break;
                case "visits":
                    switch (fieldName)
                    {
                        case "height":
                            alter_fieldName = "cust_height";
                            ret = true;
                            break;
                        case "weight":
                            alter_fieldName = "cust_weght";
                            ret = true;
                            break;
                    }
                    break;
            }

            return ret;
        }

        internal protected static bool IsSpecialFieldType2(string targetTableName, string fieldName, ref string default_value)
        {
            bool ret = false;

            switch (targetTableName.ToLower())
            {
                case "opers":
                    switch (fieldName)
                    {
                        case "need_decoding":
                            default_value = "y";
                            ret = true;
                            break;
                    }
                    break;
                case "debits":
                    switch (fieldName)
                    {
                        case "decoding_type":
                            default_value = "40";
                            ret = true;
                            break;
                        case "progress_status":
                            default_value = "10";
                            ret = true;
                            break;
                    }
                    break;
                case "timetable":
                    switch (fieldName)
                    {
                        case "from_inet":
                        case "lockuser":
                            default_value = "";
                            ret = true;
                            break;
                        case "Visits_code":
                            default_value = DBNull.Value.ToString();
                            ret = true;
                            break;
                    }
                    break;
            }

            return ret;
        }

        internal protected static bool IsNullableForeignKeyValue(string targetTableName, string fieldName)
        {
            bool ret = false;
            switch (targetTableName.ToLower())
            {
                case "visits":
                    switch (fieldName)
                    {
                        case "clinic_code":
                        case "branch_code":
                        case "licence":
                            ret = true;
                            break;
                    }
                    break;
            }

            return ret;
        }

        internal protected static bool IsNullableSpecialFieldValue(string targetTableName, string fieldName)
        {
            bool ret = false;
            switch (targetTableName.ToLower())
            {
                case "customers":
                    switch (fieldName)
                    {
                        case "addphone":
                        case "email":
                        case "fax":
                        case "homephone":
                        case "mobilephone":
                        case "workphone":
                            ret = true;
                            break;
                    }
                    break;
                case "diarys":  // case added on 08/07/2020
                    switch (fieldName)
                    {
                        case "form_code":
                            ret = true;
                            break;
                    }
                    break;
                // end case added on 08/07/2020
                case "visits":  // cases added on 14/10/2020 : //
                    switch (fieldName)
                    {
                        case "turn_date":
                        case "time_actual":
                        case "ans_delivery_date":
                        case "auto_remainder_time":
                        case "drink_begin_time":
                        case "signature_date":
                        case "signature_time":
                        case "ans_last_watch":
                        case "user_oper_time":
                        case "send_reminder_sms":
                            ret = true;
                            break;
                    }
                    break;
                case "timetable":
                    switch (fieldName)
                    {
                        case "lock_time":
                        case "parentdline":     // added on 19/01/2021
                        case "cust_tor_num":    // added on 19/01/2021
                            ret = true;         // inserted on 19/01/2021
                            break;
                    }
                    break;
                // end cases added on 14/10/2020 ////////////////
                // case added on 22/04/2021 /////////////////////
                case "surgpay":
                    switch (fieldName)
                    {
                        case "description":
                            ret = true;
                            break;
                    }
                    break;
                    // end case added on 22/04/2021 /////////////////
            }

            return ret;
        }

        // added on 10/06/2020 : ////////////////
        internal protected static void SetTime(string tableName, short state = 0)
        {
            string error = null;
            try
            {
                using (StreamWriter outfile = new StreamWriter(PROCESS_LOG_FILE_NAME, true))
                {
                    outfile.Write(string.Format("{0} of Table {1} {2} : {3}", TableProcessingState[state], tableName, TableTransferStatus[state], DateTime.Now.ToString()) + Environment.NewLine);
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
            catch (ArgumentException ex)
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
                    Update_Error_File(string.Format("Failed to write process time log: {0}", error));
                }
            }
        }
        // end added on 10/06/2020 //////////////
        // added on 14/06/2020 : ////////////////
        internal protected static void SetPresets(string srcServer, string srcDocDirectory, string srcExtDocDirectory, string tgtServer, string tgtDocDirectory, string tgtCatalog, string tgtUserId, string tgtPassword, string txtEmployeesDestinationDirectory, string DocDescrCode, string Company, bool TranfserUnpublicshed, bool TransferIncorrect)  // extended on 24/01/2022
        {
            string error = null;
            try
            {
                using (StreamWriter writer = new StreamWriter(PRESETS_FILE_NAME, false))
                {
                    writer.Write(string.Format("SourceServer={0}", srcServer) + Environment.NewLine);
                    writer.Write(string.Format("SourceDocDirectory={0}", srcDocDirectory) + Environment.NewLine);
                    writer.Write(string.Format("TargetServer={0}", tgtServer) + Environment.NewLine);
                    writer.Write(string.Format("TargetDocDirectory={0}", tgtDocDirectory) + Environment.NewLine);
                    writer.Write(string.Format("TargetCatalog={0}", tgtCatalog) + Environment.NewLine);
                    writer.Write(string.Format("TargetUserId={0}", tgtUserId) + Environment.NewLine);
                    writer.Write(string.Format("TargetPassword={0}", tgtPassword) + Environment.NewLine);
                    writer.Write(string.Format("EmployeesPictureDirectory={0}", txtEmployeesDestinationDirectory) + Environment.NewLine);   // parameter added on 22/04/2021
                    writer.Write(string.Format("DocDescrCode={0}", DocDescrCode) + Environment.NewLine);
                    writer.Write(string.Format("Company={0}", Company) + Environment.NewLine);
                    writer.Write(string.Format("TransferUnpublichedAnswers={0}", TranfserUnpublicshed.ToString()) + Environment.NewLine);
                    writer.Write(string.Format("TransferIncorrectCustData={0}", TransferIncorrect.ToString()) + Environment.NewLine);
                    writer.Write(string.Format("SourceExtDocDirectory={0}", srcExtDocDirectory) + Environment.NewLine); // added on 25/01/2022
                    writer.Close();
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
            catch (ArgumentException ex)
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
                    Update_Error_File(string.Format("Failed to write presets: {0}", error));
                }
            }
        }

        internal protected static bool GetPresets(ref string srcServer, ref string srcDocDirectory, ref string srcExtDocDirectory, ref string tgtServer, ref string tgtDocDirectory, ref string tgtCatalog, ref string tgtUserId, ref string tgtPassword, ref string tgtEmployeesPictureDirectory, ref string DocDescrCode, ref string Company, ref bool TransferUnpublished, ref bool TransferIncorrect)
        {
            bool ret = false;
            string error = null, line;
            string[] KeyVal;

            try
            {
                if (File.Exists(PRESETS_FILE_NAME))
                {
                    ret = true;
                    using (StreamReader reader = new StreamReader(PRESETS_FILE_NAME))
                    {
                        while ((line = reader.ReadLine()) != null)
                        {
                            KeyVal = line.TrimEnd('\n').Trim().Split('=');
                            string Key = KeyVal[0];
                            string Val = KeyVal[1];
                            switch (Key)
                            {
                                case "SourceServer":
                                    srcServer = Val;
                                    break;
                                case "SourceDocDirectory":
                                    srcDocDirectory = Val;
                                    break;
                                case "TargetServer":
                                    tgtServer = Val;
                                    break;
                                case "TargetDocDirectory":
                                    tgtDocDirectory = Val;
                                    break;
                                case "TargetCatalog":
                                    tgtCatalog = Val;
                                    break;
                                case "TargetUserId":
                                    tgtUserId = Val;
                                    break;
                                case "TargetPassword":
                                    tgtPassword = Val;
                                    break;
                                // case added on 22/04/2021: //
                                case "EmployeesPictureDirectory":
                                    tgtEmployeesPictureDirectory = Val;
                                    break;
                                // end case added on 22/04/2021
                                case "DocDescrCode":
                                    DocDescrCode = Val;
                                    break;
                                case "Company":
                                    Company = Val;
                                    break;
                                case "TransferUnpublichedAnswers":
                                    TransferUnpublished = bool.Parse(Val);
                                    break;
                                case "TransferIncorrectCustData":
                                    TransferIncorrect = bool.Parse(Val);
                                    break;
                                // case added on 25/01/2022 : ////////////
                                case "SourceExtDocDirectory":
                                    srcExtDocDirectory = Val;
                                    break;
                                // end case added on 25/01/2022 //////////
                            } // end switch
                        } // end while
                        reader.Close();
                    } // end using
                } // end if
            } // end try
            catch (FileNotFoundException ex)
            {
                error = ex.Message;
            }
            catch (IOException ex)
            {
                error = ex.Message;
            }
            catch (ArgumentException ex)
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
                    Update_Error_File(string.Format("Failed to write presets: {0}", error));
                    ret = false;
                }
            }

            return ret;
        }
        // end added on 14/06/2020 ////////////// 

        // added on 26/01/2021 //////////////////
        internal protected static void SetRecordsCount(string tableName, uint count, short state = 0)
        {
            string error = null;
            try
            {
                using (StreamWriter outfile = new StreamWriter(PROCESS_LOG_FILE_NAME, true))
                {
                    outfile.Write(string.Format(RECORDS_COUNT_INFO, tableName, count, TRANSFER_MODE[state]) + Environment.NewLine);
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
            catch (ArgumentException ex)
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
                    Update_Error_File(string.Format("Failed to write process time log: {0}", error));
                }
            }
        }
        // end added on 26/01/2021 //////////////

        // added on 13/08/2020 //////////////////
        internal protected static string GetPrimaryKeyColNameByTable(string targetTableName)
        {
            string primaryKeyName = null;

            switch (targetTableName.ToLower())
            {
                case "clinics":
                    primaryKeyName = "clinic_code";
                    break;
                case "turnsurgs":
                    primaryKeyName = "surgcode";    //"licence"; - changed on 11/01/2021
                    break;
                case "timetabrems":
                    primaryKeyName = "dline";
                    break;
                case "businessbranches":
                    primaryKeyName = "branch_code";
                    break;
                case "formtypes":
                    primaryKeyName = "form_code";
                    break;
                //case "occupation_of_employees":
                //    primaryKeyName = "demographic_code";
                //    break;
                // added on 10/04/2022 : ////////
                //case "diaryremarks":
                //    primaryKeyName = "diaryremark_diarynum";
                //    break;
                // end added on 10/04/2022 //////
                default:
                    primaryKeyName = string.Empty;
                    break;
            }

            return primaryKeyName;
        }

        // end added on 13/08/2020 //////////////
        #endregion _AUXILIAR_METHODS

        internal protected static void MarkTransferProcessFinish()
        {
            string error = null;
            try
            {
                using (StreamWriter writer = new StreamWriter(TRANSFER_FINISH_LOG, false))
                {
                    writer.Write(string.Format("{0} {1}", FINISHED , DateTime.Now.ToString()));
                    writer.Close();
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
            catch (ArgumentException ex)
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
                    Update_Error_File(string.Format("Failed to write finish log: {0}", error));
                }
            }
        }

        internal protected static DateTime GetLastTranferDateTime(string logFileName = TRANSFER_FINISH_LOG)
        {
            DateTime lastTransferDateTime = new DateTime();
            string error = null, line;

            try
            {
                if (File.Exists(logFileName))
                {
                    using (StreamReader reader = new StreamReader(logFileName))
                    {
                        while ((line = reader.ReadLine()) != null)
                        {
                            if (line.Contains(FINISHED))
                            {
                                bool ret = DateTime.TryParse(line.Split(EQUAL)[1].Trim(), out lastTransferDateTime);
                                break;
                            }
                        }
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
            catch (ArgumentException ex)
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
                    Update_Error_File(string.Format("Failed to get last transfer date: {0}", error));
                }
            }

            return lastTransferDateTime;
        }

        // added on 27/10/2021 : ////////////////
        internal protected static string GetLastTranferDateTimeString()
        {
            string datetime = GetLastTranferDateTime().ToString();
            string [] arrDateTime = datetime.Split(' ');
            string[] arrDate = arrDateTime[0].Split('/');

            return string.Format("{0}-{1}-{2} {3}", arrDate[2], arrDate[1], arrDate[0], arrDateTime[1]);
        }
        // end added on 27/10/2021

        internal protected static bool GetProcessMode()
        {
            bool status = false;
            if (File.Exists(TRANSFER_FINISH_LOG))
            {
                DateTime lastTransferDateTime = GetLastTranferDateTime();
                if (DateTime.Now > lastTransferDateTime)
                    status = true;
            }

            return status;
        }

        internal protected static string GetUpdatedParametersSet(string tableName)
        {
            string parameters;
            switch (tableName.ToLower())
            {
                #region _CUSTOMERS_BLOCK
                case "insurers":
                    parameters = TAB_INSURERS_UPD_FIELDS;
                    break;
                case "insurerdistricts":
                    parameters = TAB_INSDISTR_UPD_FIELDS;
                    break;
                case "insurerbranches":
                    parameters = TAB_INSBRANCH_UPD_FIELDS;
                    break;
                case "statuses":
                    parameters = TAB_STATUSES_UPD_FIELDS;
                    break;
                case "employees":
                    parameters = TAB_EMPLOYEES_UPD_FIELDS;
                    break;
                //case "occupation_of_employees":
                //    parameters = TAB_EMPLOYEES_OCCUPATION_FIELDS;
                //    break;
                case "customers":
                    parameters = TAB_CUSTOMERS_UPD_FIELDS;
                    break;
                #endregion _CUSTOMERS_BLOCK
                #region _DIARYS_BLOCK
                case "departments":
                    parameters = TAB_DEPARTMENTS_UPD_FIELDS;
                    break;
                case "specializations":
                    parameters = TAB_SPECIALIZAT_UPD_FIELDS;
                    break;
                case "rooms":
                    parameters = TAB_ROOMS_UPD_FIELDS;
                    break;
                case "diarys":
                    parameters = TAB_DIARYS_UPD_FIELDS;
                    break;
                #endregion _DIARYS_BLOCK
                #region _VISIT_BLOCK
                case "clinics":
                    parameters = TAB_CLINICS_UPD_FIELDS;
                    break;
                case "turnsurgs":
                    parameters = TAB_TURNSURG_UPD_FIELDS;
                    break;
                case "reasonvisits":
                    parameters = TAB_REASONVISIT_UPD_FIELDS;
                    break;
                case "arrivesources":
                    parameters = TAB_ARRIVESOURCE_UPD_FIELDS;
                    break;
                case "targets":
                    parameters = TAB_TARGET_UPD_FIELDS;
                    break;
                //case "custverifications":
                //    parameters = TAB_CUSTVERIFICATION_FIELDS;
                //    break;
                case "visits":
                    parameters = TAB_VISIT_UPD_FIELDS;
                    break;
                #endregion _VISIT_BLOCK
                #region _DEBITS_BLOCK
                case "commonsimpletables":
                    parameters = TAB_COMMONTABLES_UPD_FIELDS;
                    break;
                case "opers":
                    parameters = TAB_OPER_UPD_FIELDS;
                    break;
                case "pricegroups":
                    parameters = TAB_PRICEGROUPS_UPD_FIELDS;
                    break;
                case "debits":
                    parameters = TAB_DEBITS_UPD_FIELDS;
                    break;
                #endregion _DEBITS_BLOCK
                case "timetable":
                    parameters = TAB_TIMETABLE_UPD_FIELDS;
                    break;
                case "timetabrems":
                    parameters = TAB_TIMETABREM_UPD_FIELDS;
                    break;
                case "delreasons":
                case "delreason":
                    parameters = TAB_DELREASON_UPD_FIELDS;
                    break;
                case "delappointments":
                    parameters = TAB_DELAPPOINTMENT_UPD_FIELDS;
                    break;
                #region _PRICELISTS_BLOCK
                case "businessbranchgroups":
                    parameters = TAB_BUSINESSBRANCHGROUP_UPD_FIELDS;
                    break;
                case "businessbranches":
                    parameters = TAB_BUSINESSBRANCH_UPD_FIELDS;
                    break;
                case "mainpricelists":
                    parameters = TAB_MAINPRICELIST_UPD_FIELDS;
                    break;
                case "freeopers":
                    parameters = TAB_FREEOPERS_UPD_FIELDS;
                    break;
                case "scopes":
                    parameters = TAB_SCOPE_UPD_FIELDS;
                    break;
                case "groups":
                    parameters = TAB_GROUP_UPD_FIELDS;
                    break;
                case "selfpaymentsfordebit":
                    parameters = TAB_SELFPAYFORDEBIT_UPD_FIELDS;
                    break;
                case "convcodes":
                    parameters = TAB_CONVCODES_UPD_FIELDS;
                    break;
                #endregion _PRICELISTS_BLOCK
                #region _DOCUMENTS_STORES_BLOCK
                //case "documentsstore":
                //    parameters = TAB_DOCUMENTS_STORES_FIELDS;
                //    break;
                case "answer":
                    parameters = TAB_ANSWER_UPD_FIELDS;
                    break;
                //case "form_outer_doc":
                //    parameters = TAB_FORM_OUTER_DOC_FIELDS;
                //    break;
                //case "documentsstores":
                //    parameters = TAB_DOCUMENTS_STORES_FIELDS;
                //    break;
                #endregion _DOCUMENTS_STORES_BLOCK
                default:
                    parameters = string.Empty;
                    break;
            }

            //return parameters;
            return new string(parameters.Where(c => c != '\r' && c != '\n' && c != '\t').ToArray()).Trim();
        }

        // ADDED ON 24/06/2021 : /////////////////////////////////////////
        internal protected static object GetAlterFieldValue(object param, string targetTableName, string fieldName)
        {
            // THIS PART IS TEMPORARY COMMENTED ON 27/06/2021 : //////////
            /*
            if (targetTableName.ToLower() == "turnsurgs" &&
                (fieldName == "first_name" || fieldName == "last_name"))
            {
                string item = param.ToString().Trim();
                param = (fieldName == "first_name") ? 
                    item.Split(' ')[0] as object :
                    item.Substring(item.IndexOf(' ') + 1) as object;
            }
            */
            // END PART TEMPORARY COMMENTED ON 27/06/2021 ////////////////

            return param;
        }
        // END ADDED ON 24/06/2021 ///////////////////////////////////////
        internal protected static bool IsWrongNullableFieldValue(string targetTableName, string fieldName, string fieldValue, out string alt_fieldValue)
        {
            bool status = false;
            alt_fieldValue = null;
            switch (targetTableName.ToLower())
            {
                case "visits":
                    switch (fieldName)
                    {
                        case "oblignum":
                        case "remark":
                        case "interface_code":
                        case "remainder_lang":
                        case "my_rem":
                        case "reminder_ret":
                        case "turn_vnum":
                        case "placement_clerk":
                            if (fieldValue == string.Empty  ||
                                fieldValue.Length == 0)
                                status = true;
                            break;
                        case "firstdebit":
                        case "turn_agent":
                        case "weight":
                        case "height":
                        case "demog_code_last_mark":
                            if (fieldValue == "0")
                                status = true;
                            break;
                    }
                    break;
                case "customers":
                    switch (fieldName)
                    {
                        case "sex":
                            if (fieldValue == string.Empty ||
                                fieldValue.Length == 0)
                                status = true;
                            break;
                        case "email":
                        case "homephone":
                        case "workphone":
                        case "mobilephone":
                        case "fax":
                        case "addphone":
                            if (fieldValue == string.Empty ||
                                fieldValue.Length == 0)
                                status = true;
                            else
                            {
                                alt_fieldValue = fieldValue.Trim();
                                status = true;
                            }
                            break;
                        case "p_o_b":
                        case "home":
                            if(fieldValue == "0")
                                status = true;
                            break;
                    }
                    break;
                case "businessbranches":
                    switch (fieldName)
                    {
                        case "docname":
                        case "branch_name_sms":
                        case "address_sms":
                        case "header_text":
                        case "reminder_code":
                        case "address":
                        case "pacs_place":
                        case "give_service_code":
                        case "decoding_branch":
                        case "leumit_report_name":
                        case "app_code_klalit":
                        case "mahon_code_klalit":
                        case "ot_mahoz_klalit":
                        case "klalit_code_xml":
                        case "code_health_minister":
                        case "bituah_leumy_code":
                        case "phone1":
                        case "phone2":
                        case "mobile":
                        case "fax":
                        case "email":
                        case "manager":
                        case "zipcode":
                        case "mac_file_prefix":
                        case "meuhedet_sapak":
                        case "macorgnum":
                        case "code_meuhedet":
                        case "call_cust_place":
                            if (fieldValue == string.Empty  ||
                                fieldValue.Length == 0)
                                status = true;
                            break;
                        case "header_code":
                        case "company_code":
                            if (fieldValue == "0")
                                status = true;
                            break;
                    }
                    break;
                case "diarys":
                    switch (fieldName)
                    {
                        case "form_code":
                            if (fieldValue == string.Empty  ||
                                fieldValue.Length == 0      ||
                                fieldValue == "0")
                                status = true;
                            break;
                    }
                    break;
                case "insurers":
                    switch (fieldName)
                    {
                        case "outer_code":
                        case "path_name":
                        case "answer_path":
                        case "ewave_code":
                        case "code_health_minister":
                        case "insur_phone":
                        case "email":
                        case "card":
                            if (fieldValue == string.Empty  ||
                                fieldValue.Length == 0)
                                status = true;
                            break;
                    }
                    break;
                case "timetable":
                    switch (fieldName)
                    {
                        case "cust_tor_num":
                        case "parentdline":
                            if (fieldValue == "0")
                                status = true;
                            break;
                    }
                    break;
                case "employees":
                    switch (fieldName)
                    {
                        case "phone_mobile":
                        case "phone_home":
                        case "phone_beeper":
                            if (fieldValue == string.Empty ||
                                fieldValue.Length == 0)
                                status = true;
                            else
                            {
                                alt_fieldValue = fieldValue.Trim();
                                status = true;
                            }
                            break;
                        case "id_num":
                            if (fieldValue == string.Empty ||
                                fieldValue.Length == 0)
                                status = true;
                            else
                            {
                                fieldValue = new string(fieldValue.Where(c => char.IsDigit(c)).ToArray());
                                if (fieldValue.Length > ID_LENGTH)
                                    alt_fieldValue = fieldValue.Substring(0, 9);
                                else
                                    alt_fieldValue = string.Format("{0, 9:000000000}", Convert.ToUInt32(fieldValue));
                                status = true;
                            }
                            break;
                        case "email":
                        case "street":
                        case "d_password":
                        case "payments":
                        case "sex":
                        case "remark":
                        case "subscriber_beeper":
                        case "licence":
                        case "specialty":
                        case "description":
                        case "degree":
                        case "dealer":
                        case "master_licence":
                        case "azip":
                        case "men_acc_key":
                        case "fin_name":
                        case "fin_password":
                        case "interface_code":
                        case "fin_file":
                        case "interface_password":
                        case "eshbal_file":
                        case "eshbal_name":
                        case "eshbal_password":
                        case "ewave_code":
                        case "pic_file_name":
                        case "hlicence":
                            if (fieldValue == string.Empty  ||
                                fieldValue.Length == 0)
                                status = true;
                            break;
                        case "p_o_b":
                        case "home":
                            if (fieldValue == "0")
                                status = true;
                            break;
                        case "slevel":
                            if (Convert.ToUInt32(fieldValue) <= 0 ||
                                Convert.ToUInt32(fieldValue) > 19)
                            {
                                alt_fieldValue = 1.ToString();
                                status = true;
                            }
                            break;

                    }
                    break;
            }

            return status;
        }
        // ADDED ON 09/08/2021 : /////////////////////////////////////////

        // END ADDED ON 09/08/2021 ///////////////////////////////////////
        #region _MAIN_METHODS

        #endregion _MAIN_METHODS

        #region _AUX_METHODS
        internal protected static int GetDebitsProgressStatus(int old_status)
        {
            int new_status = 0;
            switch (old_status)
            {
                case 1:
                    new_status = 10;
                    break;
                case 2:
                    new_status = 20;
                    break;
                case 3:
                    new_status = 21;
                    break;
                case 5:
                    new_status = 30;
                    break;
                case 6:
                    new_status = 40;
                    break;
                case 7:
                    new_status = 1;
                    break;
            }

            return new_status;
        }

        internal protected static int GetDebitsDecodingType(string old_type)
        {
            int new_type = 0;
            switch (old_type)
            {
                case "c":
                    new_type = 60;
                    break;
                case "d":
                    new_type = 10;
                    break;
                case "h":
                    new_type = 30;
                    break;
                case "s":
                    new_type = 40;
                    break;
                case "2":
                    new_type = 50;
                    break;
                case "4":
                    new_type = 20;
                    break;
                case "5":
                    new_type = 999;
                    break;
            }

            return new_type;
        }

        internal protected static bool WriteCityErrorLog(int cityCode, string cityName)
        {
            string error = null;
            bool status = true, fileExists = File.Exists(CITY_NOT_FOUND_FILE_NAME);
            if (cityCode <= 0 || string.IsNullOrEmpty(cityName))
                return status;

            try
            {
                using (StreamWriter writer = new StreamWriter(CITY_NOT_FOUND_FILE_NAME, true, Encoding.UTF8))
                {
                    if (!fileExists)
                        writer.Write("old_city_name,old_city_code" + Environment.NewLine);
                    writer.Write(string.Format("{0},{1}", cityName, cityCode) + Environment.NewLine);
                    writer.Close();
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
            catch (Exception ex)
            {
                error = ex.Message;
            }
            finally
            {
                if (!string.IsNullOrEmpty(error))
                {
                    Update_Error_File(string.Format("Failed to write data to file {0}: {1}", CITY_NOT_FOUND_FILE_NAME, error));
                    //MessageBox.Show(error, TRANSFER_ERROR);
                    status = false;
                }
            }

            return status;
        }

        internal protected static int GetNewLevel(string level)
        {
            int ret = 0;
            switch (level)
            {
                case "0":
                    ret = 3;
                    break;
                case "1":
                    ret = 1;
                    break;
                case "2":
                    ret = 3;
                    break;
                case "3":
                    ret = 5;
                    break;
                case "4":
                    ret = 4;
                    break;
                case "5":
                    ret = 8;
                    break;
                case "6":
                    ret = 6;
                    break;
                case "9":
                    ret = 9;
                    break;
            }

            return ret;
        }
        
        // added on 19/10/2021 : ////////////////
        internal protected static string GetMammographySqlQuery(string tableName, string tablenameAlt, string tableNameAdd, string orderBy = "main_table_code, line_code", string pkAltKey = "table_code")
        {
            string pkMainKey = orderBy.Split(',')[0].Trim();
            string sqlQuery  = string.IsNullOrEmpty(tableNameAdd) ?
                string.Format(SPECIAL_SOURCE_SELECT_QRY_FORMAT,
                    tableName, tablenameAlt, tableName, pkMainKey, tablenameAlt, pkAltKey, ORDER_BY, orderBy) :

                string.Format(SPECIAL_SOURCE_SELECT_QRY_FORMAT,
                    tableName, tablenameAlt, tableName, pkMainKey, tablenameAlt, pkAltKey, UNION, "") +
                string.Format(SPECIAL_SOURCE_SELECT_QRY_FORMAT,
                    tableNameAdd, tablenameAlt, tableNameAdd, pkMainKey, tablenameAlt, pkAltKey, ORDER_BY, orderBy);

            return sqlQuery;
        }
        // end added on 19/10/2021 //////////////
        #endregion _AUX_METHODS
        #region _STEP_DELTA
        // added on 31/10/2021 : ////////////////
        internal protected static string GetPrimaryTableName(string targetTableName, string foreignKeyFieldName, ref string pkFieldName)
        {
            string ret = null;
            switch (targetTableName.ToLower())
            {
                case "insurerdistricts":
                    ret = "Insurers";
                    pkFieldName = "insur_code"; 
                    break;
                case "insurerbranches":
                    switch (foreignKeyFieldName)
                    {
                        case "district_code":
                            ret = "InsurerDistricts";
                            break;
                    }
                    break;
                case "customers":
                    switch (foreignKeyFieldName)
                    {
                        case "branch_code":
                            ret = "InsurerBranches";
                                break;
                        case "insur_code":
                            ret = "Insurers";
                            break;
                        case "district_code":
                            ret = "InsurerDistricts";
                            break;
                        case "status_code":
                            ret = "Statuses";
                            break;
                        case "adviser_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                    }
                    break;
                case "employee":
                    break;
                case "occupation_of_employees":
                    switch (foreignKeyFieldName)
                    {
                        case "demographic_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                    }
                    break;
                case "diarys":
                    switch (foreignKeyFieldName)
                    {
                        case "dep_code":
                            ret = "Departments";
                            break;
                        case "speccode":
                            ret = "Specializations";
                            break;
                        case "roomcode":
                            ret = "Rooms";
                            break;
                        case "surg_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                        case "insur_code_add":
                            ret = "Insurers";
                            pkFieldName = "insur_code";
                            break;
                    }
                    break;
                case "clinics":
                    switch (foreignKeyFieldName)
                    {
                        case "insur_code":
                            ret = "Insurers";
                            break;
                    }
                    break;
                case "turnsurgs":
                    switch (foreignKeyFieldName)
                    {
                        case "agent_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                    }
                    break;
                case "visits":
                    switch (foreignKeyFieldName)
                    {
                        case "adviser_code":
                        case "agent_code":
                        case "clerc2_code":
                        case "clerk_code":
                        case "fsurg_code":
                        case "ftech_code":
                        case "prime_adviser_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                        case "branch_code":
                            break;
                        case "cust_num":
                            ret = "Customers";
                            break;
                        case "dep_code":
                            ret = "Departments";
                            break;
                        case "room_code":
                            ret = "Rooms";
                            pkFieldName = "roomcode";
                            break;
                        case "reasonvisit_code":
                            ret = "ReasonVisits";
                            pkFieldName = "reason_code";
                            break;
                        case "source_code":
                            ret = "ArriveSources";
                            break;
                        case "target_code":
                            ret = "Targets";
                            pkFieldName = "targetcode";
                            break;
                        case "verification_code":
                            ret = "CustVerifications";
                            break;
                    }
                    break;
                case "debits":
                    switch (foreignKeyFieldName)
                    {
                        case "code":    // case added on 24/11/2019 
                            ret = "Visits";
                            break;
                        case "discount_reason_code":
                            ret = "CommonSimpleTables";
                            pkFieldName = "prime_code";
                            break;
                        case "oper_code":
                            ret = "Opers";
                            break;
                        case "price_group_code":
                            ret = "PriceGroups";
                            pkFieldName = "group_code";
                            break;
                        case "branch_code":
                            ret = "InsurerBranches";
                            break;
                        case "district_code":
                            ret = "InsurerDistricts";
                            break;
                        case "insur_code":
                            ret = "Insurers";
                            break;
                        case "line_code":
                            ret = "Debits";
                            break;
                    }
                    break;
                case "timetable":
                    switch (foreignKeyFieldName)
                    {
                        case "diarynum":
                            ret = "Diarys";
                            break;
                        case "cust_num":
                            ret = "Customers";
                            break;
                        case "insur_code":
                            ret = "Insurers";
                            break;
                        case "surg_code":
                        case "tech_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                        case "visit_code":
                            ret = "Visits";
                            pkFieldName = "code";
                            break;
                    }
                    break;
                case "timetabrems":
                    switch (foreignKeyFieldName)
                    {
                        case "dline":
                            ret = "TimeTable";
                            break;
                    }
                    break;
                case "delappointments":
                    switch (foreignKeyFieldName)
                    {
                        case "cust_num":
                            ret = "Customers";
                            break;
                        case "diarynum":
                                ret = "Diarys";
                            break;
                        case "reason_code":
                            ret = "DelReasons";
                            pkFieldName = "code";
                            break;
                        case "staff_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                        case "visit_code":
                            ret = "Visits";
                            pkFieldName = "code";
                            break;
                    }
                    break;
                case "businessbranches":
                    switch (foreignKeyFieldName)
                    {
                        case "branch_group_code":
                            ret = "BusinessBranchGroups";
                            break;
                    }
                    break;
                case "mainpricelists":
                    switch (foreignKeyFieldName)
                    {
                        case "district_code":
                            ret = "InsurerDistricts";
                            break;
                        case "insur_code":
                            ret = "Insurers";
                            break;
                        case "oper_code":
                            ret = "Opers";
                            break;
                        case "price_group_code":
                            ret = "PriceGroups";
                            pkFieldName = "group_code";
                            break;
                        case "surg_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                    }
                    break;
                case "freeopers":
                    switch (foreignKeyFieldName)
                    {
                        case "business_branch_code":
                        case "discount_business_branch_code":
                            ret = "BusinessBranches";
                            pkFieldName = "branch_code";
                            break;
                        case "discount_oper_code":
                        case "oper_code":
                            ret = "Opers";
                            pkFieldName = "oper_code";
                            break;
                        case "insur_code":
                            ret = "Insurers";
                            break;
                    }
                    break;
                case "groups":
                    switch (foreignKeyFieldName)
                    {
                        case "scope_code":
                            ret = "Scopes";
                            break;
                    }
                    break;
                case "opers":
                    switch (foreignKeyFieldName)
                    {
                        case "oper_grouprepnum":
                            ret = "Groups";
                            pkFieldName = "groups_num";
                            break;
                    }
                    break;
                case "selfpaymentsfordebit":
                    switch (foreignKeyFieldName)
                    {
                        case "district_code":
                        case "new_district_code":
                            ret = "InsurerDistricts";
                            pkFieldName = "district_code";
                            break;
                        case "group_code":
                            ret = "Groups";
                            pkFieldName = "groups_num";
                            break;
                        case "insur_code":
                        case "new_insur_code":
                            ret = "Insurers";
                            pkFieldName = "insur_code";
                            break;
                        case "oper_code":
                        case "new_oper_code":
                            ret = "Opers";
                            pkFieldName = "oper_code";
                            break;
                        case "price_group_code":
                            ret = "PriceGroups";
                            pkFieldName = "group_code";
                            break;
                        case "surg_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                    }
                    break;
                case "convcodes":
                    switch (foreignKeyFieldName)
                    {
                        case "insur_code":
                            ret = "Insurers";
                            break;
                        case "oper_code":
                            ret = "Opers";
                            break;
                    }
                    break;
                case "documentsstores":
                    switch (foreignKeyFieldName)
                    {
                        case "visit_code":
                            ret = "Visits";
                            pkFieldName = "code";
                            break;
                        case "cust_num":
                            ret = "Customers";
                            break;
                    }
                    break;
                case "surgpay":
                    switch (foreignKeyFieldName)
                    {
                        case "surg_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                        case "district_code":
                            ret = "InsurerDistricts";
                            break;
                        case "groups_num":
                            ret = "Groups";
                            break;
                        case "insur_code":
                                ret = "Insurers";
                            break;
                        case "oper_user_code1":
                        case "oper_user_code2":
                            ret = "Opers";
                            pkFieldName = "oper_code";
                            break;
                    }
                    break;
                case "quantitiespricelist":
                    switch (foreignKeyFieldName)
                    {
                        case "keycode":
                            ret = "SurgPay";
                            break;
                    }
                    break;
                case "defaultdistrictforbusinessbranches":
                    switch (foreignKeyFieldName)
                    {
                        case "business_branch_code":
                            ret = "BusinessBranches";   // added on 28/12/2021
                            break;
                        case "district_code":
                            ret = "InsurerDistricts";
                            break;
                    }
                    break;
                case "custsecurityanswers":
                    switch (foreignKeyFieldName)
                    {
                        case "cust_num":
                            ret = "Customers";
                            break;
                    }
                    break;
                case "medicalsheets":
                    switch (foreignKeyFieldName)
                    {
                        case "cust_num":
                            ret = "Customers";
                            break;
                    }
                    break;
                case "employeeopers":
                    switch (foreignKeyFieldName)
                    {
                        case "worker_code":
                            ret = "Employees";
                            pkFieldName = "code";
                            break;
                        case "oper_code":
                            ret = "Opers";
                            break;
                    }
                    break;
                // case added on 14/04/2022 : ////////
                case "managelinerems":
                    switch (foreignKeyFieldName)
                    {
                        case "dline":
                            ret = "Timetable";
                            pkFieldName = "dline";
                            break;
                        case "diary_num":
                            ret = "Diarys";
                            pkFieldName = "diarynum";
                            break;
                    }
                    break;
                    // end case added on 14/04/2022 //////
            }
            return ret;
        }
        // end added on 31/10/2021 //////////////
        #endregion _STEP_DELTA
    }
}