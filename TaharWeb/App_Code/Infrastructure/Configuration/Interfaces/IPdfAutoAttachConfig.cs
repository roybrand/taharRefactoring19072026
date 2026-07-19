using System.Collections.Generic;
using Enums;

namespace Infrastructure.Configuration.Interfaces
{
    public interface IPdfAutoAttachConfig
    {
        bool IsPdfAutoAttachEnabled();

        bool IsPdfAutoAttachEnabledFor(ERequestGroup requestGroup);

        IReadOnlyCollection<ERequestGroup> GetEnabledRequestGroups();

        string GetReadOpenTextFile();

        string GetPdfAssignmentToReqApi();

        string GetCancelPdfAssignmentApi();
    }
}