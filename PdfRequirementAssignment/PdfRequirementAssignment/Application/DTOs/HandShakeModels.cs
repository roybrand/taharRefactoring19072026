namespace PdfRequirementAssignment.Application.DTOs
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace PdfRequirementAssignment.Application.DTOs
    {
        //-------------------------------intergation classes -----------------------------------------------------


        /// <summary>
        /// Represents get toke request input
        /// </summary>
        public class ServiceRequestGetToken
        {
            /// <summary>
            /// Gets or sets request parameters
            /// </summary>
            public parametersGetToken? parameters { get; set; }
        }

        /// <summary>
        /// Represents get toke  input parameters object
        /// </summary>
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

        /// <summary>
        /// Represents get toke  response parameters object
        /// </summary>
        public class ServiceResponseGetToken
        {
            public int StatusCode { get; set; }
            public string StatusMessage { get; set; }
            public ServiceResultGetToken Results { get; set; }

        }
        /// <summary>
        /// Represents get toke  response parameters
        /// </summary>
        public class ServiceResultGetToken
        {
            public string Token { get; set; }

        }


        /// <summary>
        /// Represents service input object
        /// </summary>
        public record class ServiceRequestCheckToken
        {
            /// <summary>
            /// Gets or sets request parameters
            /// </summary>
            public parametersCheckToken? parameters { get; set; }
        }

        /// <summary>
        /// Represents service input parameters object
        /// </summary>
        public class parametersCheckToken
        {
            public string token { get; set; }


        }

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

}
