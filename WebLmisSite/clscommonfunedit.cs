using System;
using System.Diagnostics;
using System.Configuration;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using System.Text;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Data.Common;
using Npgsql;
using System.Linq;

namespace NIC.WebLMISLibrary
{
    public class clscommonfunedit
    {
        clsCommonFunc func = new clsCommonFunc((clsUser)Session["User"]);

        public DataSet funReturnDataSet(string querystr)
        {
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DataSet set = new DataSet();
            DbCommand command = handler.SetCommandText(querystr, CommandType.Text);
            return handler.FillDataset(command);
        }

        public void funExecuteQuery(string databaseName, string query, ref DbCommand dbCmd)
        {       
            
            dbCmd.CommandText = query;
            dbCmd.CommandType = CommandType.Text;
            dbCmd.ExecuteNonQuery();

        }

        public DataSet funBindRegDocDetails(string DBName, string SchemaName, string ccode, ref GridView grdRegDoc)
        {
            DataSet dsRegDco = new DataSet();
            string sroname = string.Empty;
            dsRegDco = this.funReturnDataSet(DBName, @"select  * from (select  distinct a.loginid as srocode, ''  as  SroName, a.documentnumber ::int,a.docyear::int, to_char(a.entrydate,'dd/MM/yyyy') as  docentrydate ,b.mut_name from " + SchemaName + ".tblinputentry a , rcis_uni.tblarticlemaster b ," + SchemaName + ".mutregister c   where  a.censuscode ='" + ccode + "' and a.articlecode =b.article_code  and a.censuscode=c.ccode  and   a.documentnumber::text=c.ref_no2 union select distinct  a.ref_no1 as srocode , ''  as  SroName, a.ref_no2::int, to_char(a.ref_date2,'yyyy')::int as docyear,to_char(a.ref_date2,'dd/MM/yyyy') as  docentrydate ,a.mut_name  from   " + SchemaName + ".mutregister a , " + SchemaName + ".tblinputentry   as b   where   a.ccode ='" + ccode + "'  and   a.ccode=b.censuscode and  ref_no2<>'' and a.mut_type not in (5,25) and  to_char(a.ref_date2,'yyyy')<>b.docyear::text and  a.ref_no2<>b.documentnumber::text   and   Replace(ref_no1,E'\\'','') <>'' and ref_no2<>'revised_flow'  ) as x  group  by srocode,SroName,documentnumber,docyear, docentrydate ,mut_name order by  docyear::int   desc ");
            if (dsRegDco != null && dsRegDco.Tables[0].Rows.Count > 0)
            {
                foreach (DataRow dr in dsRegDco.Tables[0].Rows)
                {
                    sroname = this.funReturnSingleValue("rcis_uni.sromaster", "sromname", "srocode=" + dr["srocode"].ToString() + "", "");
                    if (!string.IsNullOrEmpty(sroname))
                    {
                        dr["SroName"] = sroname;
                    }
                }
                dsRegDco.Tables[0].AcceptChanges();
                grdRegDoc.DataSource = dsRegDco.Tables[0];
                grdRegDoc.DataBind();

            }
            return dsRegDco;
        }

        public string funReturnSingleValue(string TableName, string ColValue, string Condition, string Orderby, ref DbCommand dbCommand)
        {
            dbCommand.CommandType = CommandType.StoredProcedure;
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_select";
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_order", DbType.String, Orderby);
            string str = Convert.ToString(dbCommand.ExecuteScalar());
            dbCommand.Parameters.Clear();
            return str;
        }

        # region[-- Static Function --]

        public bool IsValidInput(string type, string input)
        {
            switch (type)
            {
                case "UTF":
                    if (!input.Contains("<") && !input.Contains(">") && !input.Contains("'") && !input.Contains("&") && !input.Contains("\""))
                        return true;
                    else
                        return false;
                    break;
                default:
                    return false;
            }
        }

        public void funDeleteDBRecord_audit(string TableName, string Condition, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete_dum";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            //this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            //this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "DBATOOL");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
        }

        public string funReturnIfExistValue(string databaseName, string schema, string table)
        {
            DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            DataSet set = new DataSet();
            string cmdText = "SELECT EXISTS (SELECT 1 FROM   pg_catalog.pg_class c  JOIN   pg_catalog.pg_namespace n ON n.oid = c.relnamespace WHERE  n.nspname = '" + schema + "' AND c.relname = '" + table + "' AND c.relkind = 'r');";
            DbCommand command = handler.SetCommandText(cmdText, CommandType.Text);
            return handler.ExecuteScalarString(command);
        }

        public void funDeleteRecord(string TableName, string Condition, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            //this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            //this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "DBATOOL");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
        }


        public string funReturnSingleValueLink(string databaseName, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalarstring(command);

            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalarstring(command);
        }

        public string funReturnSingleValue(string databaseName, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalarstring(command);
            DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalarstring(command);
        }
        public int funReturnSingleValueInt(string TableName, string ColValue, string Condition, string Orderby, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_select";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_order", DbType.String, Orderby);
            int k = Convert.ToInt32(dbCommand.ExecuteScalar());
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funReturnSingleValueInt(string databaseName, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalar(command);
            DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalar(command);
        }

        public int funReturnSingleValueInt(string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalar(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalar(command);
        }

        public string funReturnSingleValue(string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.ExecuteScalarstring(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.ExecuteScalarstring(command);
        }

        public void funSetDropDownList1(string databaseName, ref DropDownList ddl, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //set = handler.FillDataset(command);
            //ddl.DataSource = set.Tables[0].DefaultView;
            //ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            //ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            //ddl.DataBind();
            //ddl.Items.Insert(0, "-------Select Item------");
            //ddl.SelectedIndex = 0;
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = handler.FillDataset(command);
            ddl.DataSource = set.Tables[0].DefaultView;
            ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "-------Select Item------");
            ddl.SelectedIndex = 0;
        }

        public DataSet funSetDropDownList(string databaseName, ref DropDownList ddl, string TableName, string ColValue, string Condition, string Orderby, string str)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //set = handler.FillDataset(command);
            //ddl.DataSource = set.Tables[0].DefaultView;
            //ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            //ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            //ddl.DataBind();
            //ddl.Items.Insert(0, "-------Select Item------");
            //ddl.SelectedIndex = 0;
            //return set;

            DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = handler.FillDataset(command);
            ddl.DataSource = set.Tables[0].DefaultView;
            ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "-------Select Item------");
            ddl.SelectedIndex = 0;
            return set;
        }

        public void funSetDropDownList(string databaseName, ref DropDownList ddl, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //DataSet set = handler.FillDataset(command);
            //ddl.DataSource = set.Tables[0].DefaultView;
            //ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            //ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            //ddl.DataBind();
            //ddl.Items.Insert(0, "-------Select Item------");
            //ddl.SelectedIndex = 0;

            DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = handler.FillDataset(command);
            ddl.DataSource = set.Tables[0].DefaultView;
            ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "-------Select Item------");
            ddl.SelectedIndex = 0;
        }

        public void funSetDropDownList_reg(string databaseName, ref DropDownList ddl, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //DataSet set = handler.FillDataset(command);
            //ddl.DataSource = set.Tables[0].DefaultView;
            //ddl.DataValueField = set.Tables[0].Columns[0].ColumnName;
            //ddl.DataTextField = set.Tables[0].Columns[1].ColumnName;
            //ddl.DataBind();
            //ddl.Items.Insert(0, "-------Select Item------");
            //ddl.SelectedIndex = 0;

            DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = handler.FillDataset(command);
            DataView ds = set.Tables[0].DefaultView;
            ds.Sort = "mutationno";
            ddl.DataSource = ds.ToTable();
            ddl.DataValueField = ds.ToTable().Columns[0].ColumnName;
            ddl.DataTextField = ds.ToTable().Columns[1].ColumnName;
            ddl.DataBind();
            ddl.Items.Insert(0, "-------Select Item------");
            ddl.SelectedIndex = 0;
        }

        public DataSet funReturnDataSet(string databaseName, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.FillDataset(command);
            DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.FillDataset(command);
        }

        public DataSet funReturnDataSet_waras(string databaseName, string SchemaName, string ccode, string khata_no, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, DataTable dt)
        {
            DataSet ds_temp = null;
            foreach (DataRow dr in dt.Select("seller_khata_no='" + khata_no + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'"))
            {
                string Condition = "ccode = '" + ccode + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and  pin='" + pin + "' and pin1='" + pin1 + "' and  pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "'  and pin7='" + pin7 + "' and pin8 ='" + pin8 + "' and khata_no='" + khata_no + "' and marked<>'Y' ";
                string ColValue = "round(round(avg(total_area_h),4),4),round(avg(assessment),2),avg(anne),avg(pai),round(avg(potkharaba),4)";
                DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
                DbCommand command = handler.SetCommandText(SchemaName + ".sp_select", CommandType.StoredProcedure);
                handler.SetInParameter(command, "@para_table_name", DbType.String, SchemaName+".Form7_khata");
                handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
                handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
                handler.SetInParameter(command, "@para_order", DbType.String, "");
               DataSet ds=  handler.FillDataset(command);

                if(ds_temp==null  || ds_temp.Tables[0].Rows.Count==0)
                {
                    ds_temp = ds;
                }
                else
                {
                    foreach(DataRow dr2 in ds.Tables[0].Rows)
                    {
                    DataRow dr1 = ds_temp.Tables[0].NewRow();
                    dr1[0] = dr2[0];
                    dr1[1] = dr2[1];
                    dr1[2] = dr2[2];
                    dr1[3] = dr2[3];
                    dr1[4] = dr2[4];
                    ds_temp.Tables[0].Rows.Add(dr1);                  
                    }
                    ds_temp.AcceptChanges();
                }

            }

            return ds_temp;
        }

        public DataSet funReturnDataSet_waras_reg(string databaseName, string SchemaName, string ccode, string khata_no, string pin, string pin1, string pin2, string pin3, string pin4, string pin5, string pin6, string pin7, string pin8, DataTable dt)
        {
            DataSet ds_temp = null;
            foreach (DataRow dr in dt.Select("khata_no='" + khata_no + "' and pin1='" + pin1 + "' and pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "' and pin7='" + pin7 + "' and pin8='" + pin8 + "'"))
            {
                string Condition = "ccode = '" + ccode + "' and replace(fname||mname||lname||topan_name,' ','') = replace('" + dr["fname"] + dr["mname"] + dr["lname"] + dr["topan_name"] + "',' ','') and  pin='" + pin + "' and pin1='" + pin1 + "' and  pin2='" + pin2 + "' and pin3='" + pin3 + "' and pin4='" + pin4 + "' and pin5='" + pin5 + "' and pin6='" + pin6 + "'  and pin7='" + pin7 + "' and pin8 ='" + pin8 + "' and khata_no='" + khata_no + "' and marked<>'Y' ";
                string ColValue = "round(round(avg(total_area_h),4),4),round(avg(assessment),2),avg(anne),avg(pai),round(avg(potkharaba),4)";
                DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
                DbCommand command = handler.SetCommandText(SchemaName + ".sp_select", CommandType.StoredProcedure);
                handler.SetInParameter(command, "@para_table_name", DbType.String, SchemaName + ".Form7_khata");
                handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
                handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
                handler.SetInParameter(command, "@para_order", DbType.String, "");
                DataSet ds = handler.FillDataset(command);

                if (ds_temp == null || ds_temp.Tables[0].Rows.Count == 0)
                {
                    ds_temp = ds;
                }
                else
                {
                    foreach (DataRow dr2 in ds.Tables[0].Rows)
                    {
                        DataRow dr1 = ds_temp.Tables[0].NewRow();
                        dr1[0] = dr2[0];
                        dr1[1] = dr2[1];
                        dr1[2] = dr2[2];
                        dr1[3] = dr2[3];
                        dr1[4] = dr2[4];
                        ds_temp.Tables[0].Rows.Add(dr1);
                    }
                    ds_temp.AcceptChanges();
                }

            }

            return ds_temp;
        }

        public DataSet funReturnds(string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //return handler.FillDataset(command);

            DataBaseHandler dbHandler = new DataBaseHandler("Linkage Connection String1R");
            DbCommand command = dbHandler.SetCommandText("rcis_uni.sp_select", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            dbHandler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            dbHandler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            dbHandler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return dbHandler.FillDataset(command);
        }

        public DataSet funReturnDataSet(string databaseName, string querystr)
        {
            DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            DataSet set = new DataSet();
            DbCommand command = handler.SetCommandText(querystr, CommandType.Text);
            return handler.FillDataset(command);
        }

        //new change added notice_code,mut_date,fullname
        public DataSet FillGridViewCircle(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date,mk.table_name"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2 ) and mk.table_name<>'Correct' and or_code4 <> 5 and  "
                               + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117  and m.mut_type<>120 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
                               + " order by mk.mut_no,mk.or_code4 desc) as temp";
            // +" order by mk.or_code4 desc,m.isobjection NULLS LAST,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp";// offset " + (pageIndex * pageSize) + " limit " + pageSize;

            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }


            return dsMaster;
            //grv.DataSource = dsMaster;
            //grv.DataBind();

            //if (dsMaster.Tables[0].Rows.Count > 0)
            //{
            //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            //}
            //else
            //{
            //    return 0;
            //}

        }

        public DataSet FillGridViewCircle_cancel(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and m.mut_status_code = 0 and (or_code4 = 0 or or_code4 = 1 ) and  "
                               + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115  and m.mut_type<>117 and m.mut_type<>120 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
                               + " order by mk.mut_no,mk.or_code4 ) as temp";// offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }


            return dsMaster;
            //grv.DataSource = dsMaster;
            //grv.DataBind();

            //if (dsMaster.Tables[0].Rows.Count > 0)
            //{
            //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            //}
            //else
            //{
            //    return 0;
            //}

        }


//        public int FillGridViewCircle_AvailableForCertification(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
//        {
//            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
//+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
//+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
//+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
//+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left"

//                                + " from  " + schemaname + ".mut_kharedi mk "
//                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
//                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"

//                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
//                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 and m.notice_issue_date is not null and (current_date-m.notice_issue_date)>15 and m.notice_code<>0 and (mk.ref_no2<>'No' or mk.ref_no2 is null)"
//                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
//            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
//            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
//            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

//            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
//            if (ds != null)
//            { dsMaster.Merge(ds); }

//            grv.DataSource = dsMaster;
//            grv.DataBind();

//            if (dsMaster.Tables[0].Rows.Count > 0)
//            {

//                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
//            }
//            else
//            {
//                return 0;
//            }


//        }

//        public int FillGridViewCircle_Certified(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
//        {
//            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
//+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
//+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
//+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
//+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left"

//                                + " from  " + schemaname + ".mut_kharedi mk "
//                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
//                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


//                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and  or_code4 = 2 and  "
//                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
//                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
//            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
//            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
//            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

//            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
//            if (ds != null)
//            { dsMaster.Merge(ds); }
//            grv.DataSource = dsMaster;
//            grv.DataBind();


//            if (dsMaster.Tables[0].Rows.Count > 0)
//            {
//                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
//            }
//            else
//            {
//                return 0;
//            }

//        }

//        public int FillGridViewCircle_UnMature(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
//        {
//            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
//+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
//+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
//+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
//+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left"

//                                + " from  " + schemaname + ".mut_kharedi mk "
//                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
//                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


//                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
//                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 and m.notice_issue_date is not null and (current_date-m.notice_issue_date)<15 and m.notice_code<>0"
//                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
//            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
//            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
//            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

//            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
//            if (ds != null)
//            { dsMaster.Merge(ds); }
//            grv.DataSource = dsMaster;
//            grv.DataBind();

//            if (dsMaster.Tables[0].Rows.Count > 0)
//            {

//                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
//            }
//            else
//            {
//                return 0;
//            }

//        }

//        public int FillGridViewCircle_NoticeNotGenerated(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
//        {
//            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
//+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
//+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
//+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
//+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left"

//                                + " from  " + schemaname + ".mut_kharedi mk "
//                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
//                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


//                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
//                               + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 "
//                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
//            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
//            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
//            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

//            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
//            if (ds != null)
//            { dsMaster.Merge(ds); }
//            grv.DataSource = dsMaster;
//            grv.DataBind();


//            if (dsMaster.Tables[0].Rows.Count > 0)
//            {

//                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
//            }
//            else
//            {
//                return 0;
//            }

//        }

//        public int FillGridViewCircle_NoticeNotServed(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
//        {
//            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
//+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
//+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
//+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
//+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left"

//                                + " from  " + schemaname + ".mut_kharedi mk "
//                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
//                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


//                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
//                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50  and m.notice_issue_date is null"
//                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no ) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
//            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
//            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
//            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

//            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
//            if (ds != null)
//            { dsMaster.Merge(ds); }
//            grv.DataSource = dsMaster;
//            grv.DataBind();


//            if (dsMaster.Tables[0].Rows.Count > 0)
//            {
//                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
//            }
//            else
//            {
//                return 0;
//            }

//        }

//        public int FillGridViewCircle_Objection(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
//        {
//            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
//+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
//+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
//+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
//+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left"

//                                + " from  " + schemaname + ".mut_kharedi mk "
//                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
//                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


//                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
//                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 and m.isobjection=true"
//                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
//            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
//            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
//            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

//            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
//            if (ds != null)
//            { dsMaster.Merge(ds); }
//            grv.DataSource = dsMaster;
//            grv.DataBind();

//            if (dsMaster.Tables[0].Rows.Count > 0)
//            {
//                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
//            }
//            else
//            {
//                return 0;
//            }

//        }


//        public int FillGridViewCircle_ObjectionNotGiven(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
//        {
//            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
//+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
//+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
//+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
//+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left"

//                                + " from  " + schemaname + ".mut_kharedi mk "
//                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
//                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


//                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
//                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50 and m.notice_issue_date is not null and m.notice_code=0"
//                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
//            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
//            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
//            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

//            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
//            if (ds != null)
//            { dsMaster.Merge(ds); }
//            grv.DataSource = dsMaster;
//            grv.DataBind();


//            if (dsMaster.Tables[0].Rows.Count > 0)
//            {

//                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
//            }
//            else
//            {
//                return 0;
//            }

//        }

        public int FillGridViewCircle_PreviewFailed(string databasname, string schemaname, ref GridView grv, string ccode, DataSet ds, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' "
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"


                                + " where m.ccode='" + ccode + "' and  m.mut_status_code = 1 and (or_code4 = 0 or or_code4 = 1) and  "
                               + "  m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and mk.ref_no2='No'"
                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }
            grv.DataSource = dsMaster;
            grv.DataBind();


            if (dsMaster.Tables[0].Rows.Count > 0)
            {

                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            }
            else
            {
                return 0;
            }

        }




        public int FillGridViewCircleBind(string databasname, string schemaname, string sevarth_id, string ccode, string ddlval, DataSet ds, ref GridView grd, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>''"
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' "
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date,mk.table_name"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"



                                + " where m.ccode='" + ccode + "' and mk.mut_no='" + ddlval + "'  and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2) and or_code4 <> 5 and mk.table_name<>'Correct' and "
                               + "  m.mut_type<>100 and  m.mut_type<>101  and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50"
                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }

            grd.DataSource = dsMaster;
            grd.DataBind();

            if (dsMaster.Tables[0].Rows.Count > 0)
            {

                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            }
            else
            {
                return 0;
            }

        }

        public int FillGridViewCircleBindMultipleMutationCertification(string databasname, string schemaname, string sevarth_id, string ccode, ref GridView grd, string ddlval, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END) "
+ "||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>''"
+ "THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>''"
+ "THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' "
+ "THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,mk.or_code4,m.notice_code,to_char(m.mut_date,'DD/MM/YYYY')as mut_date,mk.ref_no2,(case when (abs(current_date-m.notice_issue_date) is null) then 0 else abs(current_date-m.notice_issue_date) end ) as days_left,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY') as notice_inti_date,mk.table_name"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and mk.mut_no='" + ddlval + "'  and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2) and or_code4 <>5 and mk.table_name<>'Correct' and  "
                               + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50"
                               + " order by m.isobjection NULLS LAST,mk.or_code4,m.notice_code desc,notice_issue_date_order desc NULLS LAST, mk.mut_no) as temp offset " + (pageIndex * pageSize) + " limit " + pageSize;
            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);

            grd.DataSource = dsMaster;
            grd.DataBind();

            if (dsMaster.Tables[0].Rows.Count > 0)
            {

                return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            }
            else
            {
                return 0;
            }

        }


        public DataSet FillGridViewTalathi(string databasname, string schemaname, ref GridView grv, string sevarth_id, string ccode, int pageIndex, int pageSize)
        {
            string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END)  ||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,m.notice_code,m.table_name,(CASE WHEN m.notice_board_date is null THEN '0' else '1' END) as circle_remark,mk.ref_no2,abs(current_date-m.notice_issue_date) as days_left,mk.or_code4,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date"

                                  + " from  " + schemaname + ".mut_kharedi mk "
                                  + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                  + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"

                                  + " where m.ccode='" + ccode + "' and m.mut_status_code = 1 and (mk.or_code4=0 or mk.or_code4=1) and  "
                                 + " m.mut_type<>100 and m.mut_type<>101  and m.mut_type<>115  and m.mut_type<>117  and m.mut_type<>120 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and mk.ref_no2 not in ('DataChanged_PreviewRejected','PreviewConfirmByTalathi')"
                                 + " order by m.notice_code,m.notice_issue_date NULLS FIRST,mk.ref_no2, mk.mut_no) as temp ";//offset " + (pageIndex * pageSize) + " limit " + pageSize;
            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);

            return dsMaster;
            //grv.DataSource = dsMaster;
            //grv.DataBind();

            //if (dsMaster.Tables[0].Rows.Count > 0)
            //{

            //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
            //}
            //else
            //{
            //    return 0;
            //}

        }

        //commented on 25-03-2022 to stop long running queries
        //public DataSet FillGridViewTalathi_rejected(string databasname, string schemaname, ref GridView grv, string sevarth_id, string ccode, int pageIndex, int pageSize)
        //{
        //    string command = "select *,count(*) OVER() AS full_count from(select DISTINCT m.isobjection,to_char(m.notice_issue_date,'DD/MM/YYYY')as notice_issue_date, m.notice_issue_date as notice_issue_date_order, m.mut_status_code,mk.ccode,mk.mut_no,v.village_name,mk.ccode,mk.mut_no,m.mut_name,m.mut_type,mk.pin,mk.pin1,mk.pin2,mk.pin3,mk.pin4,mk.pin5,mk.pin6,mk.pin7,mk.pin8,rtrim(((CASE WHEN mk.pin<>'' THEN cast(mk.pin as text)|| '/' WHEN mk.pin='' THEN '' END)  ||(CASE WHEN mk.pin1<>'' THEN cast(mk.pin1 as text)|| '/' WHEN mk.pin1='' THEN '' END)  ||(CASE WHEN mk.pin2<>'' THEN cast(mk.pin2 as text)|| '/' WHEN mk.pin2='' THEN '' END)  ||(CASE WHEN mk.pin3<>'' THEN cast(mk.pin3 as text)|| '/' WHEN mk.pin3='' THEN '' END)  ||(CASE WHEN mk.pin4<>'' THEN cast(mk.pin4 as text)|| '/' WHEN mk.pin4='' THEN '' END)  ||(CASE WHEN mk.pin5<>'' THEN cast(mk.pin5 as text)|| '/' WHEN mk.pin5='' THEN '' END)  ||(CASE WHEN mk.pin6<>'' THEN cast(mk.pin6 as text)|| '/' WHEN mk.pin6='' THEN '' END)  ||(CASE WHEN mk.pin7<>'' THEN cast(mk.pin7 as text)|| '/' WHEN mk.pin7='' THEN '' END)  ||(CASE WHEN mk.pin8<>'' THEN cast(mk.pin8 as text)|| '/' WHEN mk.pin8='' THEN '' END)),'/')AS pincase,m.notice_code,m.table_name,(CASE WHEN m.notice_board_date is null THEN '0' else '1' END) as circle_remark,mk.ref_no2,abs(current_date-m.notice_issue_date) as days_left,mk.or_code4,to_char((case when m.mut_date>'2017-02-18' then m.notice_inti_date else m.mut_date end),'DD/MM/YYYY')as notice_inti_date"

        //                          + " from  " + schemaname + ".mut_kharedi mk "
        //                          + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
        //                          + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
        //                           + " join " + schemaname + ".preview_comments pc on mk.ccode=pc.ccode and mk.mut_no=pc.mut_no and mk.pin=pc.pin and mk.pin=pc.pin and mk.pin1=pc.pin1 and mk.pin2=pc.pin2 and mk.pin3=pc.pin3 and mk.pin4=pc.pin4 and mk.pin5=pc.pin5 and mk.pin6=pc.pin6 and mk.pin7=pc.pin7 and mk.pin8=pc.pin8"
        //                          + " where m.ccode='" + ccode + "' and m.mut_status_code = 1 and (mk.or_code4=0 or mk.or_code4=1) and  "
        //                         + " m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115  and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and (mk.ref_no2 in ('DataChanged_PreviewRejected','PreviewConfirmByTalathi') or pc.datachangedcase<>'')"
        //                         + " order by m.notice_code,m.notice_issue_date NULLS FIRST,mk.ref_no2, mk.mut_no) as temp ";//offset " + (pageIndex * pageSize) + " limit " + pageSize;
        //    DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
        //    DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);

        //    DataSet dsMaster = dbHandler.FillDataset(dbCmd);

        //    return dsMaster;
        //    //grv.DataSource = dsMaster;
        //    //grv.DataBind();

        //    //if (dsMaster.Tables[0].Rows.Count > 0)
        //    //{

        //    //    return Convert.ToInt32(dsMaster.Tables[0].Rows[0]["full_count"]);
        //    //}
        //    //else
        //    //{
        //    //    return 0;
        //    //}

        //}

        public DataSet FillGridViewCircleNew(string databasname, string schemaname, string sevarth_id, string ccode, DataSet ds)
        {
            string command = "select DISTINCT mk.mut_no"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2)  and or_code4 <>5 and mk.table_name<>'Correct' and  "
                               + "  m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120 and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and m.mut_type<>9 and m.mut_type<>52 and m.mut_type<>50;";

            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
            dbHandler.SetInParameter(dbCmd, "@sevarthid", DbType.String, sevarth_id);

            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            if (ds != null)
            { dsMaster.Merge(ds); }

            return dsMaster;

        }

        public DataSet FillGridViewCircleMultipleSurveyCerification(string databasname, string schemaname, string sevarth_id, string ccode)
        {
            string command = "select DISTINCT mk.mut_no"

                                + " from  " + schemaname + ".mut_kharedi mk "
                                + " join " + schemaname + ".mutregister m on mk.ccode=m.ccode and mk.mut_no=m.mut_no"
                                + " join " + schemaname + ".m_village_census v on mk.ccode=v.ccode"
                                + " where m.ccode='" + ccode + "' and (m.mut_status_code = 2 or m.mut_status_code = 1) and (or_code4 = 0 or or_code4 = 1 or or_code4 = 2) and  "
                               + " m.mut_type<>100 and m.mut_type<>101 and m.mut_type<>115 and m.mut_type<>117 and m.mut_type<>120  and m.mut_type<>9 and m.mut_no>v.pending_mut_no_cnt and ( m.mut_type in (2,3,5,53,57)  or ( (trim(m.mut_name)  in ('बोजा','इकरार','तारण','गहाण खत','आदेशाने जुन्या खात्यात नाव समाविष्ट करणे ') and mk.ref_no1='M' )));";

            //+ " order by mk.or_code4 asc,m.mut_status_code asc,notice_issue_date_order NULLS LAST, m.isobjection; ";
            DataBaseHandler dbHandler = new DataBaseHandler((clsUser)Session["User"]);
            DbCommand dbCmd = dbHandler.SetCommandText(command, CommandType.Text);
            dbHandler.SetInParameter(dbCmd, "@sevarthid", DbType.String, sevarth_id);
            DataSet dsMaster = dbHandler.FillDataset(dbCmd);
            return dsMaster;

        }

        public DataSet funSetGridList(string databaseName, ref GridView gdv, string TableName, string ColValue, string Condition, string Orderby)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            //DataSet set = new DataSet();
            //DbCommand command = handler.SelectCommandText(TableName, ColValue, Condition, Orderby);
            //set = handler.FillDataset(command);
            //if (set.Tables[0] != null && set.Tables[0].Rows.Count > 0)
            //{
            //    gdv.DataSource = set.Tables[0].DefaultView;
            //    gdv.DataBind();
            //}
            //return set;

            DataBaseHandler dbHandler = new DataBaseHandler(databaseName, "database Connection String");
            DbCommand command = dbHandler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_select", CommandType.StoredProcedure);
            dbHandler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            dbHandler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            dbHandler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            dbHandler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            DataSet set = dbHandler.FillDataset(command);
            gdv.DataSource = set.Tables[0].DefaultView;
            gdv.DataBind();
            return set;
        }

        public DataSet get712DS(string databaseName, string schemaName, string sessionid, string surveyno)
        {
            DataBaseHandler dbHandler = new DataBaseHandler(databaseName, "Database Connection String");
            DbCommand dbCmd = dbHandler.SetCommandText(schemaName + ".spget712ds1", CommandType.StoredProcedure);
            dbHandler.SetInParameter(dbCmd, "@sessionid", DbType.String, sessionid);
            dbHandler.SetInParameter(dbCmd, "@serveno", DbType.String, surveyno);
            DataSet ds712 = dbHandler.FillDataset(dbCmd);
            return ds712;
        }

        public void SetInParameter(DbCommand Cmd, string Name, DbType type, object value)
        {
            NpgsqlParameter para = new NpgsqlParameter();
            para.ParameterName = Name;
            para.Direction = ParameterDirection.Input;
            para.DbType = type;
            para.Value = value;
            Cmd.Parameters.Add(para);
        }

        public void SetOutParameter(DbCommand Cmd, string Name, DbType type, int size)
        {
            NpgsqlParameter para = new NpgsqlParameter();
            para.ParameterName = Name;
            para.Direction = ParameterDirection.Output;
            para.DbType = type;
            para.Size = size;
            Cmd.Parameters.Add(para);
        }

        # endregion

        #region [--- Dynamic Function ---]

        public void funUpdatePassword(string databaseName, string tableName, string oldPass, string newPass, string userId, ref Label lblerror)
        {
            //DataBaseHandler dbHandler = new DataBaseHandler(databaseName, "Database Connection String");
            //string CommandText3 = "update " + tableName + " set password='" + newPass + "' where username='" + userId + "' and password='" + oldPass + "';";
            //DbCommand dbCmd3 = dbHandler.SetCommandText(CommandText3, CommandType.Text);
            //int x = dbHandler.ExecuteNonQuery(dbCmd3);
            string SetCol = "password='" + newPass + "'";
            string Condition = "username='" + userId + "' and password='" + oldPass + "'";
            DataBaseHandler dbHandler = new DataBaseHandler(databaseName, "database Connection String");
            DbCommand dbCmd3 = dbHandler.SetCommandText(tableName.Split('.')[0].ToString() + ".sp_update", CommandType.StoredProcedure);
            dbHandler.SetInParameter(dbCmd3, "@para_table_name", DbType.String, tableName);
            dbHandler.SetInParameter(dbCmd3, "@para_set_column", DbType.String, SetCol);
            dbHandler.SetInParameter(dbCmd3, "@para_condition_column", DbType.String, Condition);
            dbHandler.SetOutParameter(dbCmd3, "@para_id", DbType.Int32, 0);
            int x = dbHandler.ExecuteNonQuery(dbCmd3);

            if (x > 0)
                lblerror.Text = "Paswword Updated";
            else
                lblerror.Text = "Password Not Changed";
        }

        public void funUpdateValue(string TableName, string SetCol, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //int k = handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_update", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, SetCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
        }

        public int funDeleteRecord(string TableName, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            //string query = "Delete from " + TableName + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);

            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_delete", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }


        public int funUpdateValue1(string databaseName, string TableName, string SetCol, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //int k = handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, SetCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }
        public int funUpdateValue(string databaseName, string TableName, string SetCol, string Condition, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funUpdateValue(string databaseName, string schema_name, string TableName, string SetCol, string Condition, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = schema_name + ".sp_update";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funUpdateValueSevarthID(string databaseName, string TableName, string SetCol, string Condition, string loginid, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


        public int funUpdateValue(string databaseName, string schema_name, string TableName, string SetCol, string Condition)
        {
            DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            DbCommand dbCommand = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update", CommandType.StoredProcedure);

            dbCommand.CommandText = schema_name + ".sp_update";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(dbCommand);
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funUpdateValueSevarthID(string databaseName, string TableName, string SetCol, string Condition, string loginid)
        {
            DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            DbCommand dbCommand = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update_em", CommandType.StoredProcedure);

            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(dbCommand);
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funUpdateValue_verify(string databaseName, string TableName, string SetCol, string Condition, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }



        public int funUpdateValueNewCondSevarthID(string databaseName, string TableName, string SetCol, string Condition, string newCondition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em_wnew_cond";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_new_cond", DbType.String, newCondition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funInserSingleValueSevarthID(string databaseName, string TableName, string ColName, string ColValue, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


        public int funInserSingleValueSevarthID_verify(string databaseName, string TableName, string ColName, string ColValue, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);

            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funPopulateValue(string Sch_name, string To_TableName, string To_ColName, string From_ColName, string CondValue, string From_TableName, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = Sch_name + ".sp_populate";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_to_table_name", DbType.String, To_TableName);
            if (To_ColName != "")
                this.SetInParameter(dbCommand, "@para_to_column_name", DbType.String, To_ColName);
            else
                this.SetInParameter(dbCommand, "@para_to_column_name", DbType.String, "");
            if (From_ColName != "")
                this.SetInParameter(dbCommand, "@para_from_column_name", DbType.String, From_ColName);
            else
                this.SetInParameter(dbCommand, "@para_from_column_name", DbType.String, "");
            if (CondValue != "")
                this.SetInParameter(dbCommand, "@para_cond_value", DbType.String, CondValue);
            else
                this.SetInParameter(dbCommand, "@para_cond_value", DbType.String, "");
            this.SetInParameter(dbCommand, "@para_from_table_name", DbType.String, From_TableName);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funPopulateValueSevarthID(string Sch_name, string To_TableName, string To_ColName, string From_ColName, string CondValue, string From_TableName, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = Sch_name + ".sp_populate_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_to_table_name", DbType.String, To_TableName);
            if (To_ColName != "")
                this.SetInParameter(dbCommand, "@para_to_column_name", DbType.String, To_ColName);
            else
                this.SetInParameter(dbCommand, "@para_to_column_name", DbType.String, "");
            if (From_ColName != "")
                this.SetInParameter(dbCommand, "@para_from_column_name", DbType.String, From_ColName);
            else
                this.SetInParameter(dbCommand, "@para_from_column_name", DbType.String, "");
            if (CondValue != "")
                this.SetInParameter(dbCommand, "@para_cond_value", DbType.String, CondValue);
            else
                this.SetInParameter(dbCommand, "@para_cond_value", DbType.String, "");
            this.SetInParameter(dbCommand, "@para_from_table_name", DbType.String, From_TableName);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funInserSingleRecord(string TableName, string ColName, string ColValue)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText("rcis_uni.sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColName);
            handler.SetInParameter(command, "@para_column_value", DbType.String, ColValue);
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }

        public int funInserSingleValue(string databaseName, string TableName, string ColName, string ColValue, ref DbCommand dbCommand)
        {
            //string query = "";
            //if(ColName!="")
            // query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //else
            // query = "Insert into " + TableName + "(" + ColValue + ");";

            //dbCommand.CommandText = query;
            //return dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


        public int funInserSingleValue1(string databaseName, string schema, string TableName, string ColName, string ColValue, ref DbCommand dbCommand)
        {
            //string query = "";
            //if(ColName!="")
            // query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //else
            // query = "Insert into " + TableName + "(" + ColValue + ");";

            //dbCommand.CommandText = query;
            //return dbCommand.ExecuteNonQuery();

            dbCommand.CommandText = schema + ".sp_insertror";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


        public int funInserSingleRecord(string databaseName, string TableName, string ColName, string ColValue)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            //string query = "Insert into " + TableName + "(" + ColName + ") values(" + ColValue + ");";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");

            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, ColName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, ColValue);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }

        public int funInsertError(string databaseName, string schema, string login_id, string form_name, string timestamp, string error_code, string error_dtls)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            //string query = "insert into rcis_uni.error_details (login_id,form_name,date_time,error_code,error_dtls) values('" + login_id + "','" + form_name + "','" + timestamp + "','" + error_code + "','" + error_dtls + "');";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);

            DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            string ColName = "login_id,form_name,date_time,error_code,error_dtls";
            string ColValue = "'" + login_id + "','" + form_name + "','" + timestamp + "','" + error_code + "','" + error_dtls + "'";
            DbCommand command = handler.SetCommandText(schema + ".sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, "rcis_uni.error_details");
            handler.SetInParameter(command, "@para_set_column", DbType.String, ColName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, ColValue);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }

        public string funInsertErrorstr(string databaseName, string schema, string login_id, string form_name, string timestamp, string error_code, string error_dtls)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            //string query = "insert into rcis_uni.error_details (login_id,form_name,date_time,error_code,error_dtls) values('" + login_id + "','" + form_name + "','" + timestamp + "','" + error_code + "','" + error_dtls + "');select error_mar from rcis_uni.error_master where error_code='" + error_code + "'";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteScalarstring(command);

            DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            string ColName = "login_id,form_name,date_time,error_code,error_dtls";
            string ColValue = "'" + login_id + "','" + form_name + "','" + timestamp + "','" + error_code + "','" + error_dtls + "');select error_mar from rcis_uni.error_master where error_code='" + error_code + "'";
            DbCommand command = handler.SetCommandText(schema + ".sp_insert", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, "rcis_uni.error_details");
            handler.SetInParameter(command, "@para_set_column", DbType.String, ColName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, ColValue);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            string str = Convert.ToString(handler.ExecuteNonQuery(command));
            return str;
        }

        public int funDeleteRecord(string databaseName, string TableName, string Condition, ref DbCommand dbCommand)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            //string query = "Delete from " + TableName + " where " + Condition + ";";
            //dbCommand.CommandText = query;
            //return dbCommand.ExecuteNonQuery();

            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funDeleteRecordSevarthID(string databaseName, string TableName, string Condition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funDeleteRecord(string databaseName, string TableName, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            //string query = "Delete from " + TableName + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);

            DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_delete", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }

        #endregion

        public DataSet funReturnDataSet(string databaseName, string schema, string TableName, string ColValue, string Condition, string Orderby)
        {
            DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            DbCommand command = handler.SetCommandText(schema + ".sp_select", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_column_name", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_condition_value", DbType.String, Condition);
            handler.SetInParameter(command, "@para_order", DbType.String, Orderby);
            return handler.FillDataset(command);
        }

        public int funSelectInsertSingleValue(string databaseName, string TableName, string InsertColName, string SelectColName, string Condition, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_select_insert";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_insert_column_name", DbType.String, InsertColName);
            this.SetInParameter(dbCommand, "@para_select_column_name", DbType.String, SelectColName);
            if (Condition != "")
                this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, Condition);
            else
                this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, "");

            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }

        public int funSelectInsertSingleValueSevarthID(string databaseName, string TableName, string InsertColName, string SelectColName, string Condition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_select_insert_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_insert_column_name", DbType.String, InsertColName);
            this.SetInParameter(dbCommand, "@para_select_column_name", DbType.String, SelectColName);
            if (Condition != "")
                this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, Condition);
            else
                this.SetInParameter(dbCommand, "@para_condition_value", DbType.String, "");
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");

            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }


        public int funUpdateValue1SevarthID(string databaseName, string TableName, string SetCol, string loginid, string Condition)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //int k = handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update_em", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, SetCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
            return k;
            command.Parameters.Clear();
        }

        public int InsertFormzpgp(string DataBasename, string schemaname, decimal zp_rate, decimal vp_rate)
        {

            string cmdText1 = "update " + schemaname + ".m_village_census set zp_rate=" + zp_rate + ", vp_rate=" + vp_rate;
            DataBaseHandler handler1 = new DataBaseHandler(DataBasename, "database Connection String");
            DbCommand command1 = handler1.SetCommandText(cmdText1, CommandType.Text);
            int i = handler1.ExecuteNonQuery(command1);
            return i;


        }

        public void funUpdateNewHolderName(string database, string tablename, string setCol, string setCond, string CondNew, string ccode)
        {

            string login_id = this.funReturnSingleValue(database, tablename.Split('.')[0].ToString() + ".m_officermast", "username", "ccode='" + ccode + "' and user_type='1'", "");

            DataBaseHandler handler = new DataBaseHandler(database, (clsUser)Session["User"]);
            DbCommand command = handler.SetCommandText(tablename.Split('.')[0].ToString() + ".sp_update_em_wnew_cond", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, tablename);
            handler.SetInParameter(command, "@para_set_column", DbType.String, setCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, setCond);
            handler.SetInParameter(command, "@para_new_cond", DbType.String, CondNew);
            handler.SetInParameter(command, "@para_login_id", DbType.String, login_id);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            handler.ExecuteNonQuery(command);

        }

        # region[--New functions  for  Auditing(LinkageDB DataBase)---]
        public int funUpdateValue1SevarthID_LNK(string TableName, string SetCol, string Condition, string loginid)
        {
            //DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            //string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //int k = handler.ExecuteNonQuery(command);
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_update_em", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_set_column", DbType.String, SetCol);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
            return k;
            command.Parameters.Clear();
        }
        public int funUpdateValueNewCondSevarthID_LNK(string TableName, string SetCol, string Condition, string newCondition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em_wnew_cond";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_new_cond", DbType.String, newCondition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funUpdateValueSevarthID_Tr_LNK(string TableName, string SetCol, string Condition, string loginid, ref DbCommand dbCommand)
        {
            ////string query = "Update " + TableName + " set " + SetCol + " where " + Condition + ";";
            ////dbCommand.CommandText = query;
            ////return dbCommand.ExecuteNonQuery();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_update_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_set_column", DbType.String, SetCol);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funInserSingleValueSevarthID_LNK(string TableName, string ColName, string ColValue, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.Parameters.Clear();
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funInsertValueSevarthID_LNK(string TableName, string ColName, string ColValue, string loginid)
        {
            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_insert_em", CommandType.StoredProcedure);
            //dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert";
            //dbCommand.CommandType = CommandType.StoredProcedure;
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                handler.SetInParameter(command, "@para_column_name", DbType.String, ColName);
            else
                handler.SetInParameter(command, "@para_column_name", DbType.String, "");

            handler.SetInParameter(command, "@para_column_value", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
            command.Parameters.Clear();
            return k;
        }
        public int funInserSingleValueSevarthID_Tr_LNK(string TableName, string ColName, string ColValue, string loginid, ref DbCommand dbCommand)
        {

            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, ColName);
            else
                this.SetInParameter(dbCommand, "@para_column_name", DbType.String, "");

            this.SetInParameter(dbCommand, "@para_column_value", DbType.String, ColValue);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funDeleteRecordSevarthID_Tr_LNK(string TableName, string Condition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funDeleteRecordSevarthID_LNK(string TableName, string Condition, string loginid, ref DbCommand dbCommand)
        {
            dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_delete_em";
            dbCommand.CommandType = CommandType.StoredProcedure;
            this.SetInParameter(dbCommand, "@para_table_name", DbType.String, TableName);
            this.SetInParameter(dbCommand, "@para_condition_column", DbType.String, Condition);
            this.SetInParameter(dbCommand, "@para_login_id", DbType.String, loginid);
            this.SetInParameter(dbCommand, "@para_app_name", DbType.String, "eMutation");
            this.SetOutParameter(dbCommand, "@para_id", DbType.Int32, 0);
            int k = dbCommand.ExecuteNonQuery();
            dbCommand.Parameters.Clear();
            return k;
        }
        public int funDeleteRecord_Audit_LNK(string TableName, string Condition, string loginid)
        {
            //DataBaseHandler handler = new DataBaseHandler(databaseName, "database Connection String");
            //string query = "Delete from " + TableName + " where " + Condition + ";";
            //DbCommand command = handler.SetCommandText(query, CommandType.Text);
            //return handler.ExecuteNonQuery(command);

            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sp_delete_em", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_condition_column", DbType.String, Condition);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            return handler.ExecuteNonQuery(command);
        }
        //spinsertall
        public int funInserSingleValueSevarthID_Tr_LNK1(string TableName, string ColName, string ColValue, string loginid)
        {

            DataBaseHandler handler = new DataBaseHandler("Linkage Connection String1");
            DbCommand command = handler.SetCommandText(TableName.Split('.')[0].ToString() + ".sptinsert_all_em", CommandType.StoredProcedure);
            //dbCommand.CommandText = TableName.Split('.')[0].ToString() + ".sp_insert";
            //dbCommand.CommandType = CommandType.StoredProcedure;
            handler.SetInParameter(command, "@para_schema_name", DbType.String, "rcis_uni");
            handler.SetInParameter(command, "@para_table_name", DbType.String, TableName);
            if (ColName != "")
                handler.SetInParameter(command, "@para_column_name", DbType.String, ColName);
            else
                handler.SetInParameter(command, "@para_column_name", DbType.String, "");
            handler.SetInParameter(command, "@para_column_value", DbType.String, ColValue);
            handler.SetInParameter(command, "@para_login_id", DbType.String, loginid);
            handler.SetInParameter(command, "@para_app_name", DbType.String, "eMutation");
            handler.SetOutParameter(command, "@para_id", DbType.Int32, 0);
            int k = handler.ExecuteNonQuery(command);
            command.Parameters.Clear();
            return k;
        }

        # endregion

        public DataSet funSetGrid_SubServey(string DBName, string SchemaName, string pin, string ccode, ref GridView gdv)
        {

            DataSet set = new DataSet();
            set = this.funReturnDataSet(DBName, SchemaName + ".form7 as a  , " + SchemaName + ".form7_khata as b", "distinct   a.pin,a.pin1,a.pin2,a.pin3,a.pin4,a.pin5,a.pin6,a.pin7,a.pin8", "a.ccode  ='" + ccode + "' and a.ccode=b.ccode and b.khata_no <>'500001'  and  a.pin=b.pin and  a.pin1=b.pin1 and  a.pin2=b.pin2 and  a.pin3=b.pin3 and  a.pin4=b.pin4 and  a.pin5=b.pin5 and  a.pin6=b.pin6 and  a.pin7=b.pin7 and  a.pin8=b.pin8 and  a.pin ='" + pin + "'", "a.pin");
            gdv.DataSource = set.Tables[0].DefaultView;
            gdv.DataBind();
            return set;
        }
        public void FunInsertToMutDealIfNORecordExists(string databaseName, string schema, string _ccode, int _mut_no, string _username)
        {
            int count = 0;
            count = this.funReturnSingleValueInt(databaseName, schema + ".mut_deal", "count(*)", "ccode='" + _ccode + "' and  mut_no=" + _mut_no + "", "");
            if (count == 0)
            {
                string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(databaseName)].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
                using (DbConnection connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    DbTransaction dbTransaction;
                    using (dbTransaction = connection.BeginTransaction())
                    {
                        DbCommand dbCommand;
                        using (dbCommand = connection.CreateCommand())
                        {
                            try
                            {
                                this.funPopulateValueSevarthID(schema, schema + ".mut_deal", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mut_no", "distinct ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, mut_no", "ccode  ='" + _ccode + "' and  mut_no=" + _mut_no + "", schema + ".mut_kharedi", _username, ref dbCommand);
                                dbTransaction.Commit();
                                connection.Close();
                            }
                            catch (Exception ex)
                            {
                                dbTransaction.Rollback();
                                connection.Close();
                            }
                        }
                    }
                }
            }
        }
        public DataSet FunReturnMutNoNDetails(string databaseName, string schema, string _ccode, int _mut_no)
        {
            DataBaseHandler handler = new DataBaseHandler(databaseName, "Database Connection String");
            DbCommand command = handler.SetCommandText(schema + ".sp_mut_no_details", CommandType.StoredProcedure);
            handler.SetInParameter(command, "@p_ccode", DbType.String, _ccode);
            handler.SetInParameter(command, "@p_mut_no", DbType.Int32, _mut_no);
            return handler.FillDataset(command);
        }
        public string FunSaveDeal_RemarkCRI(string _databaseName, string _schema, string _ccode, int _mut_no, string _survey_numbers, string _old_deal_text, string _new_deal_text, string _old_remark_text, string _new_remark_text, string _change_reason, string _username)
        {
            int count = 0;
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            count = this.funReturnSingleValueInt(_databaseName, _schema + ".tbl_deal_remark_change", "count(*)", "ccode='" + _ccode + "' and  mut_no=" + _mut_no + "", "");
                            if (count == 0)
                                this.funInserSingleValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "ccode, mut_no, survey_numbers, old_deal_text, new_deal_text,old_remark_text, new_remark_text, change_reason, talathi_id", "'" + _ccode + "'," + _mut_no + ",'" + _survey_numbers + "','" + _old_deal_text + "','" + _new_deal_text + "','" + _old_remark_text + "','" + _new_remark_text + "','" + _change_reason + "','" + _username + "'", _username, ref  dbCommand);
                            else
                                this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "survey_numbers='" + _survey_numbers + "',old_deal_text='" + _old_deal_text + "', new_deal_text ='" + _new_deal_text + "',old_remark_text='" + _old_remark_text + "', new_remark_text='" + _new_remark_text + "', change_reason='" + _change_reason + "', talathi_id='" + _username + "',tal_work_done=false", "ccode='" + _ccode + "' and  mut_no=" + _mut_no + "", _username, ref  dbCommand);
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }
        public string FunSaveMutation_Deal_Remark_Change(string _databaseName, string _schema, string _ccode, int _mut_no, string _deal_text, string _username)
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            //this.funSelectInsertSingleValueSevarthID(_databaseName, _schema + ".mut_kharedi","ccode, mut_no, ref_no1,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8","ccode, "+_mut_no+" as  mut_no, mut_no as ref_no1,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8" ,"ccode  ='" + _ccode + "' and  (ccode ,mut_no) in (select  ccode  ,  mut_no from   " + _schema + ".tbl_deal_remark_change where ccode  ='" + _ccode + "' and  tah_approval_status =true  and tah_approval_date is  not  null)", _username, ref  dbCommand);
                            this.funInserSingleValueSevarthID(_databaseName, _schema + ".mut_deal", "ccode, mut_no,deal_text", "'" + _ccode + "'," + _mut_no + ",'" + _deal_text.Replace("'", "''") + "'", _username, ref dbCommand);
                            this.funInserSingleValueSevarthID(_databaseName, _schema + ".mutregister", "ccode, mut_no, mut_date, mut_type, mut_name, mut_info_date, talathi_id, mut_status_code", "'" + _ccode + "'," + _mut_no + ",now(),'111','कलम १५५ च्या आदेशाने फेरफार रजिस्टर दुरुस्त करणे',now(),'" + _username + "',1", _username, ref dbCommand);
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "new_mut_no=" + _mut_no + "", "ccode  ='" + _ccode + "' and new_mut_no=0 and   tah_approval_status =true  and tah_approval_date is  not  null and co_approval_status=false and   co_approval_date is null", _username, ref dbCommand);
                            this.funUpdateValue(_databaseName, _schema + ".m_village_census_check", "mut_no_flag=0,user_type=''", "ccode  ='" + _ccode + "'", ref dbCommand);
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".m_village_census", "mut_no=" + _mut_no + "", "ccode  ='" + _ccode + "'", _username, ref dbCommand);
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }

        public string FunCertifyMutation_Deal_Remark_Change(string _databaseName, string _schema, string _ccode, int _mut_no, int _old_mut_no, string _new_deal_text, string _new_Co_Remark, string _circle_remark, string _username)
        {
            int cntisonlyonePendingForCerticn = 0;
            cntisonlyonePendingForCerticn = this.funReturnSingleValueInt(_databaseName, _schema + ".tbl_deal_remark_change", "count(*)", "ccode  ='" + _ccode + "' and  new_mut_no=" + _mut_no + " and co_approval_status=false", "");
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            //insert mutation  number to form7_mut_no  table  
                            this.funPopulateValueSevarthID(_schema, _schema + ".form7_mut_no", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8,mutation_no", "distinct ccode,  pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, " + _mut_no + " as  mutation_no", "ccode  ='" + _ccode + "' and  mut_no=" + _old_mut_no + "", _schema + ".mut_kharedi", _username, ref  dbCommand);

                            if (cntisonlyonePendingForCerticn == 1)
                            {
                                this.funUpdateValueSevarthID(_databaseName, _schema + ".mutregister", "mut_status_code=0,circle_remark='" + _circle_remark + "'", "ccode  ='" + _ccode + "' and  mut_no=" + _mut_no + "", _username, ref dbCommand);
                            }
                            else
                            {
                                this.funUpdateValueSevarthID(_databaseName, _schema + ".mutregister", "circle_remark='" + _circle_remark + "'", "ccode  ='" + _ccode + "' and  mut_no=" + _mut_no + "", _username, ref dbCommand);

                            }
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".mutregister", "circle_remark='" + _new_Co_Remark + "'", "ccode  ='" + _ccode + "' and  mut_no=" + _old_mut_no + "", _username, ref dbCommand);
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".mut_deal", "deal_text='" + _new_deal_text + "'", "ccode  ='" + _ccode + "' and  mut_no=" + _old_mut_no + "", _username, ref dbCommand);
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "circle_id='" + _username + "',co_approval_status=true,  co_approval_date=now()", "ccode  ='" + _ccode + "' and  new_mut_no=" + _mut_no + " and  mut_no=" + _old_mut_no + "", _username, ref dbCommand);
                            //update new  deal text  to  tbl_deal_remark_change table  if  it chaeged by  Circle  Officer.
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "new_deal_text='" + _new_deal_text + "'", "ccode  ='" + _ccode + "' and  new_mut_no=" + _mut_no + " and  mut_no=" + _old_mut_no + " and new_deal_text<>'" + _new_deal_text + "'", _username, ref dbCommand);
                            //update new  remark text  to  tbl_deal_remark_change table  if  it chaeged by  Circle  Officer.
                            this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_deal_remark_change", "new_remark_text='" + _new_Co_Remark + "'", "ccode  ='" + _ccode + "' and  new_mut_no=" + _mut_no + " and  mut_no=" + _old_mut_no + " and new_remark_text<>'" + _new_Co_Remark + "'", _username, ref dbCommand);
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }

        public bool FunIsContainSpecialChar(TextBox txt)
        {
            if (txt.Text.Trim().ToLower().Contains("'") || txt.Text.Trim().ToLower().Contains("and") ||
                txt.Text.Trim().ToLower().Contains(" or ") || txt.Text.Trim().ToLower().Contains("and") ||
                txt.Text.Trim().ToLower().Contains("drop") || txt.Text.Trim().ToLower().Contains("delete") ||
                txt.Text.Trim().ToLower().Contains("create") || txt.Text.Trim().ToLower().Contains("insert") ||
                txt.Text.Trim().ToLower().Contains("update") || txt.Text.Trim().ToLower().Contains("--") ||
                txt.Text.Trim().ToLower().Contains("1=1") || txt.Text.Trim().ToLower().Contains("select") ||
                txt.Text.Trim().ToLower().Contains("$") || txt.Text.Trim().ToLower().Contains("*")
                )
            {
                return true;
            }
            else
                return false;
        }

        public string FunSave_OR_Change_CRI(string _databaseName, string _schema, string _ccode, DataTable dt, string _change_reason, string _new_or_code,string _new_or_subcode , string _username)
        {
            int count = 0;
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                if(Convert.ToString(dr["selected"])=="Y")
                                count = this.funReturnSingleValueInt(_databaseName, _schema + ".tbl_change_orcode", "count(*)", "ccode='" + _ccode + "' and  pin='"+ Convert.ToString(dr["pin"]) + "' and  pin1='"+ Convert.ToString(dr["pin1"])+ "' and  pin2='"+ Convert.ToString(dr["pin2"]) + "' and  pin3='"+  Convert.ToString(dr["pin3"])  + "' and  pin4='"+  Convert.ToString(dr["pin4"]) + "' and  pin5='"+ Convert.ToString(dr["pin5"]) + "' and  pin6='"+  Convert.ToString(dr["pin6"]) + "' and  pin7='"+  Convert.ToString(dr["pin7"]) + "' and  pin8='"+ Convert.ToString(dr["pin8"])+"'", "");
                                if (count == 0)
                                    this.funInserSingleValueSevarthID(_databaseName, _schema + ".tbl_change_orcode", "ccode, pin, pin1, pin2, pin3, pin4, pin5, pin6, pin7, pin8, pins, mut_no, old_or_code, old_or_subcode, new_or_code,new_or_subcode, change_reason, talathi_id", "'" + _ccode + "','" + Convert.ToString(dr["pin"]) + "','" + Convert.ToString(dr["pin1"]) + "','" + Convert.ToString(dr["pin2"]) + "','" + Convert.ToString(dr["pin3"]) + "','" + Convert.ToString(dr["pin4"]) + "','" + Convert.ToString(dr["pin5"]) + "','" + Convert.ToString(dr["pin6"]) + "','" + Convert.ToString(dr["pin7"]) + "','" + Convert.ToString(dr["pin8"]) + "','" + Convert.ToString(dr["pins"]) + "','" + Convert.ToString(dr["mut_no"]) + "','" + Convert.ToString(dr["other_rights_code"]) + "','" + Convert.ToString(dr["other_rights_sub_code"]) + "','" + _new_or_code + "','" + _new_or_subcode + "','" + _change_reason + "','" + _username + "'", _username, ref  dbCommand);
                                else
                                    this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_change_orcode", "new_or_code='" + _new_or_code + "',new_or_subcode='" + _new_or_subcode + "', change_reason='" + _change_reason + "', talathi_id='" + _username + "',tal_work_done=false", "ccode='" + _ccode + "' and pin='" + Convert.ToString(dr["pin"]) + "' and   pin1='" + Convert.ToString(dr["pin1"]) + "' and  pin2='" + Convert.ToString(dr["pin2"]) + "' and  pin3='" + Convert.ToString(dr["pin3"]) + "' and  pin4='" + Convert.ToString(dr["pin4"]) + "' and  pin5='" + Convert.ToString(dr["pin5"]) + "' and  pin6='" + Convert.ToString(dr["pin6"]) + "' and  pin7='" + Convert.ToString(dr["pin7"]) + "' and  pin8='" + Convert.ToString(dr["pin8"]) + "'", _username, ref  dbCommand);
                            }
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";
                           
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }

        public string FunSaveOR_TypeChangeConfirm(string _databaseName, string _schema, string _ccode, DataTable dt, string _username)
        {
            string _connectionString = (string)System.Configuration.ConfigurationManager.ConnectionStrings["District" + Convert.ToString(_databaseName)].ConnectionString.ToString().Replace("xyz", ((clsUser)Session["User"]).userName).Replace("0000", ((clsUser)Session["User"]).val);;
            using (DbConnection connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                DbTransaction dbTransaction;
                using (dbTransaction = connection.BeginTransaction())
                {
                    DbCommand dbCommand;
                    using (dbCommand = connection.CreateCommand())
                    {
                        try
                        {
                            foreach (DataRow dr  in dt.Rows)
                            {
                                if (dr["selected"].ToString()=="Y")
                                {
                                    this.funUpdateValueSevarthID(_databaseName, _schema + ".tbl_change_orcode", "tal_work_done=true", "ccode  ='" + _ccode + "' and  pins='" + dr["pins"].ToString() + "' and  mut_no=" + dr["mut_no"].ToString() + " and old_or_code=" + dr["old_or_code"].ToString() + " and  old_or_subcode=" + dr["old_or_subcode"].ToString() + " and  new_or_code=" + dr["new_or_code"].ToString() + " and  new_or_subcode =" + dr["new_or_subcode"].ToString() + "", _username, ref dbCommand);
                                }
                                else
                                {
                                    this.funDeleteRecordSevarthID(_databaseName, _schema + ".tbl_change_orcode", "ccode  ='" + _ccode + "' and  pins='" + dr["pins"].ToString() + "' and  mut_no=" + dr["mut_no"].ToString() + " and old_or_code=" + dr["old_or_code"].ToString() + " and  old_or_subcode=" + dr["old_or_subcode"].ToString() + " and   new_or_code=" + dr["new_or_code"].ToString() + " and  new_or_subcode =" + dr["new_or_subcode"].ToString() + "", _username, ref dbCommand);
                                }
                            }
                            dbTransaction.Commit();
                            connection.Close();
                            return "DONE";
                        }
                        catch (Exception ex)
                        {
                            dbTransaction.Rollback();
                            connection.Close();
                            return ex.Message.ToString();
                        }
                    }
                }
            }
        }
    }
}
