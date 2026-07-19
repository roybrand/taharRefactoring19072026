using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace DALLibrary
{
    public class dlBugSystem
    {
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlBugSystem()
        {
            objConnect = new DBConnect(1);
        }
       
        public DataSet GetSmallTables(string UserName)
        {
            SQLComm = "select * from dbo.BugSystem_SmallTablesValues  where [GroupCode]='' or  [GroupCode] in ( select [GroupCode] from [dbo].[BugSystem_Users] where userlogin='"+UserName.Replace("'","''")+"')";

            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetProgrammers()
        {
            SQLComm = "select * from dbo.BugSystem_Users order by UserName ";

            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetTasksBySearch(int TastType, int TaskPriority, int TaskStatus, string FromDate, string ToDate, string WordSearch, int ViewDeleted,int SystemCode,string UserLogin,int TaskNumber,string CurrentUserName)
        {
            SQLComm = "select * from vBugSystem_Tasks where SystemCode=" + SystemCode + " and ForUserLogin='" + UserLogin.Replace("'", "''") + "' and (ToUserGroupCode in (select distinct GroupCode from [dbo].[BugSystem_UsersGroups]) and  CreatorGroupCode in (select [GroupCode] from [dbo].[BugSystem_UsersGroups] where userlogin='" + CurrentUserName.Replace("'", "''") + "')) ";

            if (TaskNumber > 0)
                SQLComm += " and TaskID=" + TaskNumber;
            else
            {
                SQLComm += " and CreateDate between '" + FromDate +
                                              "' and dateadd(d,1,'" + ToDate + "') and (isdeleted=0 or isDeleted=" + ViewDeleted + ")";
                if (TastType > 0)
                    SQLComm += " and TaskType=" + TastType;
                if (TaskPriority > 0)
                    SQLComm += " and TaskPriority=" + TaskPriority;
                if (TaskStatus > 0)
                    SQLComm += " and TaskStatus=" + TaskStatus;

                if (WordSearch.Trim().Length > 0)
                    SQLComm += " and (Subject like '%" + WordSearch.Replace("'", "''") + "%' or  TaskDescription like '%" + WordSearch.Replace("'", "''") + "%' or  TaskAnswer like '%" + WordSearch.Replace("'", "''") + "%')";
            }
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetTaskProps(int TaskID)
        {
            SQLComm = "select * from  dbo.vBugSystem_Tasks where TaskID=" + TaskID;
            return objConnect.GetProps(SQLComm);
        }
        public int CreateTask(string Subject, string TaskDescription, string TaskAnswer, int TaskType, int TaskPriority, int TaskStatus, string userName, int SystemCode, string UserLogin)
        {
            DataSet dsResult;
            SQLComm = "insert into BugSystem_Tasks (Subject, TaskDescription, TaskAnswer, TaskType, TaskPriority, TaskStatus, CreatorUserLogin,SystemCode,ForUserLogin) " +
                   " values ('" + Subject.Replace("'", "''") + "','" + TaskDescription.Replace("'", "''") + "','" + TaskAnswer.Replace("'", "''") +
                   "'," + TaskType + "," + TaskPriority + "," + TaskStatus + ",'" + userName.Replace("'", "''") + "'," + SystemCode + ",'" + UserLogin.Replace("'","''") + "') ; " +
                   " select @@IDENTITY as TaskID  ; ";
                 
            dsResult = objConnect.GetProps(SQLComm);
            if (dsResult.Tables[0].Rows.Count > 0)
                return int.Parse(dsResult.Tables[0].Rows[0]["TaskID"].ToString());
            return 0;
        }
        //update task properites
        public void UpdateRequest(int TaskID,string Subject, string TaskDescription, string TaskAnswer, int TaskType, int TaskPriority, int TaskStatus)
        {
            SQLComm = "update BugSystem_Tasks set Subject='" + Subject.Replace("'", "''") + "', TaskDescription='" + TaskDescription.Replace("'", "''") +
                "', TaskAnswer='" + TaskAnswer.Replace("'", "''") + "', TaskType=" + TaskType + ", TaskPriority=" + TaskPriority +
                ", TaskStatus=" + TaskStatus + ",UpdateDate=getdate() where TaskID=" + TaskID;
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteTask(int TaskID)
        {
            SQLComm = "update dbo.BugSystem_Tasks set isDeleted=1 ,UpdateDate=getdate() where TaskID=" + TaskID;
            objConnect.NonQuery(SQLComm);
        }
        public void AddAttachmentToTask(int TaskID, string AttachName, string FileName, string UserName)
        {
            SQLComm = "insert into dbo.BugSystem_TasksAttachments (TaskID, AttachmentDesc, FileName, CreateUser) " +
                        " values (" + TaskID + ",'" + AttachName.Replace("'", "''") + "','" + FileName.Replace("'", "''") + "','" + UserName.Replace("'", "''") + "')";
            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetAttachmentsForTask(int TaskID)
        {
            SQLComm = "select * from  dbo.BugSystem_TasksAttachments where TaskID=" + TaskID;
            return objConnect.GetProps(SQLComm);
        }
        public void DeleteAttachmentFromTask(int AttachmentID)
        {
            SQLComm = "delete from dbo.BugSystem_TasksAttachments where AttachmentID=" + AttachmentID;
            objConnect.NonQuery(SQLComm);
        }

        public void UpdateMultipleStatus(int TaskFromStatus,int TaskToStatus,string ForUserLogin)
        {
            SQLComm = "update BugSystem_Tasks set  TaskStatus=" + TaskToStatus + " where TaskStatus=" + TaskFromStatus + " and ForUserLogin='" + ForUserLogin.Replace("'","''") + "'";
            objConnect.NonQuery(SQLComm);
        }
    }
      
}
