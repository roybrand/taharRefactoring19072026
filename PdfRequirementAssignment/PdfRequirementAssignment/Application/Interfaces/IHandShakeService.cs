namespace PdfRequirementAssignment.Application.Interfaces
{
    public interface IHandShakeService
    {
        bool CheckToken(string token);
        string GetToken();
    }
}
