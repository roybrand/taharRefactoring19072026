using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using System.Data;

namespace BLLibrary
{
    public class blBugSystem
    {

        private dlBugSystem objdlBugSystem;
        public blBugSystem()
        {
            objdlBugSystem = new dlBugSystem();
        }

        public DataSet GetSmallTables(string UserName)
        {
            return objdlBugSystem.GetSmallTables( UserName);
        }

        public DataSet GetProgrammers()
        {
            return objdlBugSystem.GetProgrammers();
        }

        public DataSet GetTasksBySearch(int TastType, int TaskPriority, int TaskStatus, string FromDate, string ToDate, string WordSearch,int ViewDeleted,int SystemCode,string UserLogin,int TaskNUmber,string CurrentUserName)
        {
            return objdlBugSystem.GetTasksBySearch(TastType, TaskPriority, TaskStatus, FromDate, ToDate, WordSearch, ViewDeleted, SystemCode, UserLogin, TaskNUmber, CurrentUserName);
        }

        public DataSet GetTaskProps(int TaskID)
        {
            return objdlBugSystem.GetTaskProps(TaskID);
        }
        public int CreateTask(string Subject, string TaskDescription, string TaskAnswer, int TaskType, int TaskPriority, int TaskStatus, string userName,int SystemCode,string UserLogin)
        {
            return objdlBugSystem.CreateTask (Subject, TaskDescription, TaskAnswer, TaskType, TaskPriority, TaskStatus, userName, SystemCode, UserLogin);
        }
        //update task properites
        public void UpdateRequest(int TaskID, string Subject, string TaskDescription, string TaskAnswer, int TaskType, int TaskPriority, int TaskStatus)
        {
            objdlBugSystem.UpdateRequest(TaskID,Subject, TaskDescription, TaskAnswer, TaskType, TaskPriority, TaskStatus);
        }

        public void DeleteTask(int TaskID)
        {
            objdlBugSystem.DeleteTask(TaskID);
        }

        public void AddAttachmentToTask(int TaskID, string AttachName, string FileName, string UserName)
        {
            objdlBugSystem.AddAttachmentToTask(TaskID, AttachName, FileName, UserName);
        }
        public DataSet GetAttachmentsForTask(int TaskID)
        {
            return objdlBugSystem.GetAttachmentsForTask(TaskID);
        }
        public void DeleteAttachmentFromTask(int AttachmentID)
        {
            objdlBugSystem.DeleteAttachmentFromTask(AttachmentID);
        }

        public void UpdateMultipleStatus(int TaskFromStatus, int TaskToStatus, string ForUserLogin)
        {
            objdlBugSystem.UpdateMultipleStatus(TaskFromStatus, TaskToStatus, ForUserLogin);
        }
    }
}
