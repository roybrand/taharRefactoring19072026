namespace BLOrdersImport.Domain.Enums;

/// <summary>
/// מפתחות הודעות המשמשים את MsgResolverService.
/// </summary>
public enum EMsgKey
{
    File_Read_Success,
    File_Path_Required,
    File_Not_Found,
    File_Read_Failed,
    File_Read_Canceled,
    Unsupported_File_Reading_Mode,

    System_Error_Public,
    Message_Key_Not_Found
}
