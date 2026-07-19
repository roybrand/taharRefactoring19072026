using System;

namespace HandShakeLib_net48
{
    // ---------------------------
    //  Request: Get Token
    // ---------------------------
    public class ServiceRequestGetToken
    {
        public parametersGetToken parameters { get; set; }
    }

    public class parametersGetToken
    {
        public string ip { get; set; }
        public string applicationCallingId { get; set; }
        public string applicationDestinationId { get; set; }
        public string machineName { get; set; }
        public string userRealName { get; set; }
        public DateTime eventDateTime { get; set; }
        public string applicationJsonFormatParams { get; set; }
    }

    // ---------------------------
    //  Response: Get Token
    // ---------------------------
    public class ServiceResponseGetToken
    {
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public ServiceResultGetToken Results { get; set; }
    }

    public class ServiceResultGetToken
    {
        public string Token { get; set; }
    }

    // ---------------------------
    //  Request: Check Token
    // ---------------------------
    public class ServiceRequestCheckToken
    {
        public parametersCheckToken parameters { get; set; }
    }

    public class parametersCheckToken
    {
        public string token { get; set; }
    }

    // ---------------------------
    //  Response: Check Token
    // ---------------------------
    public class ServiceResponseCheckToken
    {
        public int StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public ServiceResultCheckToken Result { get; set; }
    }

    public class ServiceResultCheckToken
    {
        public bool IsValid { get; set; }
        public int StatusCode { get; set; }
        public string StatusDescription { get; set; }
        public string ApplicationJsonFormatParams { get; set; }
    }
}