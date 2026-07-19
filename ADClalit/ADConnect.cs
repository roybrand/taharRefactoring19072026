using System;
using System.DirectoryServices;
using System.Runtime.InteropServices;
using System.DirectoryServices.AccountManagement;


public struct DOMAIN_CONTROLLER_INFO 
{
	[MarshalAs(UnmanagedType.LPWStr)] public string DomainControllerName;  
	[MarshalAs(UnmanagedType.LPWStr)] public string DomainControllerAddress;  
	[MarshalAs(UnmanagedType.I4)]     public uint DomainControllerAddressType;  
	[MarshalAs(UnmanagedType.Struct)] public System.Guid DomainGuid;  
	[MarshalAs(UnmanagedType.LPWStr)] public string DomainName;  
	[MarshalAs(UnmanagedType.LPWStr)] public string DnsForestName;  
	[MarshalAs(UnmanagedType.I4)]     public uint Flags;  
	[MarshalAs(UnmanagedType.LPWStr)] public string DcSiteName;  
	[MarshalAs(UnmanagedType.LPWStr)] public string ClientSiteName;
};

namespace ADClalit
{
	/// <summary>
	/// Summary description for Class1.
	/// </summary>
	public class ADConnect
	{
		protected DirectoryEntry ActContainer;
		protected string ADServer;
		protected string ADUser;
		protected string ADPass;
		protected string ADGlobal;
		public string strError="";
		#region API initialization
		[DllImport("NetAPI32.dll", CharSet=CharSet.Unicode)]
		public static extern uint DsGetDcName(
			[MarshalAs(UnmanagedType.LPTStr)] string ComputerName,
			[MarshalAs(UnmanagedType.LPTStr)] string DomainName,
			[MarshalAs(UnmanagedType.Struct)]ref System.Guid DomainGuid,
			[MarshalAs(UnmanagedType.LPTStr)] string SiteName,
			uint Flags,
			out IntPtr pBuf);
		//
		// We need the NetApiBufferFree API to release the 
		// buffer allocated by DsGetDcName
		//
		[DllImport("NetAPI32.dll", CharSet=CharSet.Unicode)]
		public static extern uint NetApiBufferFree( IntPtr buf );
		#endregion
		public ADConnect()
		{
			
		}
		public ADConnect(string obj,string userID,string userPass)
		{
			ActContainer = new DirectoryEntry(obj,userID,userPass);
			ADUser = userID;
			ADPass = userPass;
		}
		
		public ADConnect(string DomName,string ObjName,string ObjClass,string userID,string userPass)
		{

            if (DomName.ToUpper().CompareTo("CLALIT")==0 || DomName.ToUpper().IndexOf("MOR") > -1) 
				ADServer="LDAP://"+DomName.Trim();
			else 
                ADServer = "GC://"+DomName.Trim()+".clalit.org.il";//this.GetGCName(DomName);
          

            ADUser = userID;
			ADPass = userPass;
			
			char[] delimiter={'\\'};
			string[] Identity=userID.Split(delimiter,2);
			ADGlobal=Identity[0];
			DirectoryEntry TempEnt = new DirectoryEntry(ADServer,userID,userPass);
			DirectorySearcher FiltUser = new DirectorySearcher(TempEnt);
			FiltUser.PropertyNamesOnly=true;
			FiltUser.Filter = "(&(objectclass="+ObjClass+")(sAMAccountName="+ObjName+"))";
            SearchResultCollection resultCollection = FiltUser.FindAll(); //FiltUser.FindOne();            
            if (resultCollection != null)
            {
                strError = "User is not exist in AD";
                foreach (SearchResult userResult in resultCollection)
                {                    
                    //string DC = userResult.GetDirectoryEntry().Parent.Path;
                    if (userResult.Path.ToUpper().IndexOf("DC=" + DomName.Trim().ToUpper()) > 0)
                    {
                        ActContainer = new DirectoryEntry(userResult.Path, userID, userPass);
                        strError = "";
                        break;
                    }
                }
            }
			else
				strError="User is not exist in AD";
			TempEnt.Dispose();
			FiltUser.Dispose();
		}
      
		//Using API function for geting GC name of specific domain
		// In this time the function is not in use 
		private string GetGCName(string UserDomain)
		{
			
			System.Guid myGuid = new System.Guid("329ad30e-b0b4-424f-859f-a071a97cbabf");
			IntPtr buf;
			uint lRet = DsGetDcName(null, UserDomain.Trim(), ref myGuid, null, 0x40000000, out buf);
			DOMAIN_CONTROLLER_INFO dcInfo = (DOMAIN_CONTROLLER_INFO)Marshal.PtrToStructure( 
				buf, typeof(DOMAIN_CONTROLLER_INFO)); 
			lRet = NetApiBufferFree( buf );
			return dcInfo.DomainControllerName.ToString().Remove(0,2);
		}
		
	
		//Get All Group that belongs to Contaner of Catalog WEB Site in AD

		public string[] getAllGroups(string DomName,string ContanerName,string userID,string userPass)
		{
			string[] Arr;
			int count=0;
			DirectoryEntry DirEnt = new DirectoryEntry("LDAP://"+DomName,userID,userPass);
			DirectorySearcher FiltGroup = new DirectorySearcher(DirEnt);
			FiltGroup.Filter = "(OU="+ContanerName+")";
			SearchResult Res = FiltGroup.FindOne();
			if (Res!=null)
			{
				ActContainer = new DirectoryEntry(Res.Path,userID,userPass);
				foreach (DirectoryEntry propName in ActContainer.Children)count++;
				Arr=new string[count];
				count=0;
				foreach (DirectoryEntry propName in ActContainer.Children)
				{
					Arr[count++]=propName.Name.Replace("CN=","");
				}
			}
			else
				Arr =new string[]{"error"};
			FiltGroup.Dispose();
			DirEnt.Dispose();
			return Arr;
		}
		public string[] getObjProp(string Property)
		{
			string[] Arr;
			DirectorySearcher DirFilter = new DirectorySearcher(ActContainer);    // create new connection to user in AD 
           
			DirFilter.PropertiesToLoad.Add(Property);    // create filter for property to find
			SearchResult S = DirFilter.FindOne(); 
            // get first founded property for filter
			if (S.Properties[Property].Count > 0)
			{
				try
				{
					Arr = new string[S.Properties[Property].Count];
					for(int i = 0;i<S.Properties[Property].Count;i++)
                        try   // add try  block to remove bad user property
                        {
                            Arr[i] = S.Properties[Property][i].ToString();
                        }
                        catch 
                        {

                            Arr[i] = "Error";
                        }

						
				}
				catch (System.Runtime.InteropServices.COMException CE)
				{
					Arr = new string[]{"Error"};
				}
			}
			else
				Arr = new string[]{"Error"};
			DirFilter.Dispose();
			return Arr;
		}

		public string[] getUserGroups(string[] groupPath)
		{
			ADConnect Grp;
			string[] Arr;
			Arr = new string[groupPath.Length];
			for(int i=0;i<groupPath.Length;i++)
			{
				Grp = new ADConnect(ADServer+"/"+groupPath[i].Trim(),ADUser,ADPass);
				try
				{
					Arr[i] = Grp.getObjProp("cn")[0];
				}
				catch (System.Runtime.InteropServices.COMException CE)
				{
				}
			}
			return Arr;
		}
        public string GetContainerProp(string propName)
        {

            string Result = "";
            for (int i = 0; i < ActContainer.Properties.Count; i++)
			{
			   if(ActContainer.Properties[propName.ToLower()]!=null)
                   Result = ActContainer.Properties[propName.ToLower()].Value.ToString();
			}
          
            return Result;

        }

        public string [,] GetAllContainerProps()
        {
           
            string[,] ProperiesList = new string[ActContainer.Properties.Count,2];
            int RowCount=0;
            foreach (PropertyValueCollection item in ActContainer.Properties )
            {
               ProperiesList[RowCount, 1] = item.Value.ToString();
               ProperiesList[RowCount, 0] = item.PropertyName;
               RowCount++;
            }
            return ProperiesList;
        }
        public bool CheckUsersInGroup(string GroupName,string UserName)
        {
            DirectoryEntry ADPath = new DirectoryEntry("LDAP://clalit", ADUser, ADPass);

            DirectorySearcher DirFilter = new DirectorySearcher(ADPath);    // create new connection to user in AD 
            object [] Params=new object[2];
            Params[0]=GroupName;
            Params[1]=UserName;

            DirFilter.Filter = string.Format("(&(objectClass=Group)(cn=" + GroupName + "))");
            SearchResult S = DirFilter.FindOne();   // get first founded property for filter
            bool isExistInGroup= false;
            if (S != null)
            {
                DirectoryEntry ResultCOntainer = new DirectoryEntry(S.Path, ADUser, ADPass);

                string[,] ProperiesList = new string[S.Properties.Count, 2];
               
                foreach (PropertyValueCollection item in ResultCOntainer.Properties)
                {
                    if(item.PropertyName.ToLower().Equals("member"))
                    {
                         object[] GroupMembers = (object[])item.Value;
                        for (int i = 0; i < GroupMembers.Length; i++)
                        {
                            if (GroupMembers[i].ToString().IndexOf(UserName) > -1)
                            {
                                isExistInGroup = true;
                                break;
                            }
                        }
                    }
                }

            }
            return isExistInGroup;
        }

        public void AddUserToGroup(string userId, string groupName,string UserDomain)
        {
            string MainDomain = "clalit.org.il";
            try
            {
                if (UserDomain.ToLower().IndexOf("clalit") > -1)
                    UserDomain = MainDomain;
                else if (UserDomain.ToLower().IndexOf("mor") > -1)
                    UserDomain = UserDomain.Trim();
                else
                    UserDomain = UserDomain.Trim() + "." + MainDomain;
                PrincipalContext otherpc = new PrincipalContext(ContextType.Domain, UserDomain);
                using (PrincipalContext pc = new PrincipalContext(ContextType.Domain, MainDomain))
                {
                    GroupPrincipal group = GroupPrincipal.FindByIdentity(pc, groupName);
                    group.Members.Add(otherpc, IdentityType.SamAccountName, userId);
                    group.Save();
                }
            }
            catch (System.DirectoryServices.DirectoryServicesCOMException E)
            {
                //doSomething with E.Message.ToString(); 

            }
        }

        public void RemoveUserFromGroup(string userId, string groupName, string UserDomain)
        {
            string MainDomain = "clalit.org.il";
            try
            {
                if (UserDomain.ToLower().IndexOf("clalit") > -1 )
                    UserDomain = MainDomain;
                else if (UserDomain.ToLower().IndexOf("mor") > -1)
                    UserDomain = UserDomain.Trim();
                else
                    UserDomain = UserDomain.Trim() + "." + MainDomain;
                PrincipalContext otherpc = new PrincipalContext(ContextType.Domain, UserDomain);
                using (PrincipalContext pc = new PrincipalContext(ContextType.Domain, MainDomain))
                {
                    GroupPrincipal group = GroupPrincipal.FindByIdentity(pc, groupName);
                    group.Members.Remove(otherpc, IdentityType.SamAccountName, userId);
                    group.Save();
                }
            }
            catch (System.DirectoryServices.DirectoryServicesCOMException E)
            {
                //doSomething with E.Message.ToString(); 

            }
        }
    }
}
