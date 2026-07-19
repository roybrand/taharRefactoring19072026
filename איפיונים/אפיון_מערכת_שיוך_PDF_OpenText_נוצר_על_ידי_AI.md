<div dir="rtl" style="text-align:right">

# אפיון מערכת: שיוך PDF לדרישה, OpenText ו-rollback - נוצר על ידי AI

מסמך זה נוצר על בסיס קריאת הקוד הקיים בלבד בפרויקטים `TaharWeb` ו-`PdfRequirementAssignment`.
לא נעשה שימוש בקבצי האיפיון הקיימים כמקור מידע, משום שהוגדר שאינם אמינים.

מקורות קוד מרכזיים שנבדקו:

- `TaharWeb/MainSite/PDFRequirementsList.aspx(.cs)`
- `TaharWeb/Controls/RequirementInfo.ascx(.cs)`
- `TaharWeb/Controls/RequestRequirementsList.ascx(.cs)`
- `TaharWeb/MainSite/PdfHandlers/OpenTextHandler.ashx`
- `TaharWeb/App_Code/Infrastructure/Configuration/PdfAutoAttachWebConfigReader.cs`
- `TaharWeb/App_Code/PdfRqrmntAssgnmntParams.cs`
- `TaharWeb/App_Code/MenualRollbackAssgnmntParams.cs`
- `TaharWeb/Web.config`
- `PdfRequirementAssignment/PdfRequirementAssignment/Program.cs`
- `PdfRequirementAssignment/PdfRequirementAssignment/API/Controllers/RequirementPdfController.cs`
- `PdfRequirementAssignment/PdfRequirementAssignment/Application/Services/*`
- `PdfRequirementAssignment/PdfRequirementAssignment/Application/Steps/*`
- `PdfRequirementAssignment/PdfRequirementAssignment/Infrastructure/*`
- `PdfRequirementAssignment/PdfRequirementAssignment/Domain/*`

## 1. מבוא

מטרת השינויים בקוד היא להעביר חלק מתהליך שיוך קובץ PDF לדרישה ממימוש סינכרוני בתוך `TaharWeb` למיקרו-שירות נפרד בשם `PdfRequirementAssignment`, תוך שמירת יכולת fallback למסלול הישן לפי configuration.

המערכת מטפלת בארבעה תחומי פעולה עיקריים:

1. שיוך PDF קיים לדרישה באמצעות API חדש וסאגה.
2. כתיבה ל-OpenText באופן אסינכרוני באמצעות Outbox ושירות רקע.
3. ביטול שיוך PDF לדרישה באמצעות rollback ידני.
4. קריאה/הצגה של קובץ שכבר נשמר ב-OpenText דרך מסכי WebForms.

הנחה: stored procedures ו-BLL חיצוני כגון `spUpdatePDFListData`, `spGetMedDocPDFToOT`, `spChangeRequirementStatus`, `blPDFFiles`, `blRequirements` ו-`OTProcessFunctions` אינם נכללים במלואם בקוד שנבדק. לכן התיעוד מתאר את השימוש בהם ואת הערכים המועברים אליהם, ולא את המימוש הפנימי שלהם.

## 2. סקירת המערכת

`TaharWeb` היא מערכת WebForms קיימת לניהול בקשות ודרישות מידע רפואי. במסגרת השינויים נוספו/עודכנו בה:

- בחירה האם להפעיל את תהליך השיוך החדש לפי `Web.config`.
- DTO לשליחת שיוך PDF לדרישה.
- DTO לשליחת ביטול שיוך.
- קונפיגורציה לקריאת כתובות API ו-OpenText.
- popup להצגת צרופה מ-OpenText.
- כפתור ביטול שיוך במסך פרטי דרישה.
- הצגת מספר עמודים של צרופה, אם קיים בטבלת הקבצים.

`PdfRequirementAssignment` הוא שירות ASP.NET Core `net8.0` שמספק API לשיוך ולביטול שיוך, ומפעיל תהליך פנימי בסגנון Saga:

- בדיקת token מול HandShake.
- שליפת דרישה וקובץ ממסד הנתונים.
- ולידציה עסקית.
- קביעת סטטוס PDF לפי גורם מבקש ואופן הדפסה.
- העברת קובץ לתיקיית יעד, אם נדרש.
- עדכון רשומת PDF.
- יצירת הודעת Outbox ל-OpenText.
- שירות רקע שמעלה ל-OpenText, מעדכן `OT_GUID`, מעדכן סטטוס דרישה ומסמן את הסאגה כהושלמה.
- rollback אוטומטי או ידני במקרה כשל.

## 3. ארכיטקטורה כללית

### רכיבי TaharWeb

- `PDFRequirementsList.aspx` - מסך בחירת דרישה עבור PDF קיים ושמירת השיוך.
- `RequirementInfo.ascx` - מסך פרטי דרישה, הצגת צרופות וביטול שיוך.
- `RequestRequirementsList.ascx` - רשימת דרישות בבקשה, כולל עמודת צרופות והצגה מ-OpenText.
- `OpenTextHandler.ashx` - handler שמחזיר קובץ מ-OpenText לפי `OT_GUID`.
- `PdfAutoAttachWebConfigReader` - קורא feature flag, כתובות API וקבוצות מורשות מתוך `Web.config`.

### רכיבי PdfRequirementAssignment

- `RequirementPdfController` - API ציבורי לשיוך, ביטול ובדיקת זמינות.
- `RequirementPdfService` - בניית `PdfContext` והפעלת הסאגה.
- `SagaRunner` - הרצת הצעדים וכתיבת הודעת סאגה ראשונית ל-Outbox.
- `ValidationFieldsStep` - ולידציה עסקית.
- `DeterminePdfStatusStep` - קביעת סטטוס PDF.
- `MoveFileStep` - העברת קובץ לתיקיית יעד ועדכון מידע rollback.
- `UpdatePdfStep` - עדכון שורת PDF והרצת `spUpdatePDFListData`.
- `RunOtProcessStep` - בניית payload ל-OpenText ויצירת הודעת Outbox.
- `OutboxProcessor` - שירות רקע לעיבוד הודעות `OpenTextRequest`.
- `RollbackService` - rollback ידני/אוטומטי.
- `AppDbContext` ו-repositories - גישה ל-`Requirements`, `Tbl_PDFlist`, `OutboxMessages` ול-stored procedures.

### זרימת High Level

1. משתמש ב-`TaharWeb` שומר שיוך PDF לדרישה.
2. `TaharWeb` בודק האם התהליך החדש פעיל עבור קבוצת המבקש.
3. אם כן, `TaharWeb` מקבל token מ-HandShake ושולח `POST` ל-`PdfRequirementAssignment`.
4. השירות מריץ Saga סינכרונית עד יצירת הודעת Outbox ל-OpenText.
5. שירות הרקע שולח את הקובץ ל-OpenText ומעדכן DB.
6. המסך מציג הודעת הצלחה או שגיאה לפי תשובת ה-API.

## 4. פירוט הפיצ'רים לפי נושאים

### 4.1 שיוך PDF קיים לדרישה במסלול החדש

#### מטרת הפיצ'ר

לאפשר שיוך PDF לדרישה דרך שירות נפרד, עם הפרדת תהליך OpenText לשלב אסינכרוני, נעילת Outbox, retry ויכולת rollback.

#### תהליך העבודה העסקי

1. המשתמש פותח את `PDFRequirementsList.aspx` עבור PDF קיים.
2. המסך מציג דרישות אפשריות לפי תעודת זהות, מזהה PDF ומזהה דרישה אם נשלח.
3. המשתמש בוחר דרישה ולוחץ שמירה.
4. `btnSave_Click` בודק:
   - האם `EnablePdfAutoAttach=true`.
   - האם קבוצת המבקש קיימת ומוגדרת `true` ב-`allowedGroupsNewPdfAttach`.
5. אם שני התנאים מתקיימים, המסך מפעיל `newSave_Click`; אחרת מופעל `oldSave_Click`.
6. במסלול החדש מתבצעת בדיקת שדות הדרישה (`CheckFieldsOnPanel`).
7. מתקבל token מ-HandShake, עם עד שני ניסיונות במקרה token ריק.
8. המסך מבצע בדיקת זמינות לוגית מול `CheckServer`; כשל בבדיקה נרשם ללוג ואינו חוסם את המשך השיוך.
9. נשלחת בקשת שיוך ל-API.
10. לאחר הצלחת API, `TaharWeb` מעדכן את הדרישה דרך `blRequirements.UpdateRequirement`.
11. אם הסטטוס הפנימי הוא `13` (`FreePayment`), הדרישה מועברת בהמשך לסטטוס `100` (`SentToRequester`) עם משתמש `AutoUpdate`.

#### בקרת הפעלה ו-fallback

`btnSave_Click` משמש כנקודת החלטה בין מסלול השיוך החדש לבין המסלול הישן. ההחלטה מתקבלת בזמן ריצה לפי `Web.config`:

- אם `pdfAutoAttachGeneral/EnablePdfAutoAttach` הוא `true` וגם קבוצת המבקש מסומנת `true` תחת `allowedGroupsNewPdfAttach`, מופעל מסלול השיוך החדש (`newSave_Click`) שקורא ל-`PdfRequirementAssignment`.
- אם הדגל הגלובלי כבוי, אם קבוצת המבקש כבויה, או אם קבוצת המבקש אינה מזוהה, מופעל מסלול השיוך הישן (`oldSave_Click`).

בפועל, החזרת שמירה/שיוך PDF למסלול הישן מתבצעת באמצעות שינוי `Web.config` בלבד, ללא שינוי קוד וללא פריסה של גרסה חדשה, כל עוד הקוד הישן והקונפיגורציה התומכת בו קיימים בסביבה.

#### מסכים רלוונטיים

- `TaharWeb/MainSite/PDFRequirementsList.aspx`
- `TaharWeb/Controls/RequirementInfo.ascx`

#### שדות וקלטים

מהמסך:

- `PDFRowID` מתוך query string `RowID`.
- `TZNumber` מתוך query string `TZNumber`.
- `RequirementID` אופציונלי מתוך query string.
- דרישה שנבחרה ב-Grid.
- סטטוס פנימי חדש מתוך `RequirementInfo`.

Payload ל-API:

- `RequirementId` - מזהה הדרישה.
- `PdfId` - מזהה שורת PDF ב-`Tbl_PDFlist`.
- `Token` - token HandShake.
- `InnerStatus` - סטטוס פנימי של הדרישה כפי שנבחר/חושב במסך.

#### ולידציות

ב-`TaharWeb`:

- `RequirementInfo.CheckisVasarDelete()` בודק האם יש חסימה בגלל Vasar מחוק.
- `RequirementInfo.CheckFieldsOnPanel()` בודק שדות חובה, יחידה, תיק מבוקש, תאריכים ומחוז עבור ספקים חיצוניים.
- אם HandShake מחזיר token ריק פעמיים, מוצגת הודעה שהפעולה לא ניתנת להשלמה.

ב-`PdfRequirementAssignment`:

- קיום דרישה וקובץ לפי מזהים.
- `RowId > 0` וגם `RequirementId > 0`.
- עבור ביטוח לאומי (`NationalInsurance`) מותר להמשיך רק בסטטוסים: `4`, `7`, `13`, `5`, `109`.
- עבור כל גורם שאינו ביטוח לאומי, הכלל העסקי דורש בפועל `FilePrintedInMor = 105`.
- נתיב קובץ אינו ריק.
- הקובץ חייב להתקיים בנתיב המקור לפני העברה.
- `spGetMedDocPDFToOT` חייב להחזיר רשומה.
- הקובץ שצריך להישלח ל-OpenText חייב להתקיים בנתיב `OTFileName`.

#### הרשאות

- המשתמש חייב להיות בעל session תקף ב-`TaharWeb`.
- הפעלת המסלול החדש נקבעת לפי `pdfAutoAttachGeneral/EnablePdfAutoAttach` ולפי `allowedGroupsNewPdfAttach`.
- ה-API דורש token תקף מול HandShake. אין `[Authorize]` ASP.NET Core מעבר לכך.

קבוצות המופעלות בקונפיג הנוכחי:

- `SelfPatient=true`
- `NationalInsurance=true`
- `HealthSystem=true`
- `Companies=true`
- `Online=true`
- `InternalInstitution=true`

קבוצות כבויות בקונפיג הנוכחי:

- `Lawyers=false`
- `GovernmentOffices=false`
- `Courts=false`
- `PolicePrison=false`
- `OtherForPatient=false`

#### אינטגרציות חיצוניות

- HandShake GetKey/CheckKey.
- SQL Server של תער.
- OpenText API, דרך Outbox.
- Clalit logging כולל Kafka provider דרך `Clalit.Utilities.Core.LoggingManagment`.

#### שירותים ו-API רלוונטיים

- `POST /RequirementPdf/AssignPdfToRequirement`
- `GET /RequirementPdf/CheckServer`
- `GET /RequirementPdf/DebugGetToken` רק ב-DEBUG.

#### מבנה הנתונים המרכזי

- `Tbl_PDFlist`: `RowID`, `PdfFilepath`, `PDFStatus`, `RequesterType`, `OT_GUID`, `OTFileName`, `RequirementID`, `PageCount`, `ClinicCode`.
- `PageCount` מתעדכן במסלול הסאגה באמצעות `CountPdfPagesStep`, לפני קביעת סטטוס ה-PDF והמשך הטיפול בקובץ.
- `Requirements`: `RequirementID`, `UnitCode`, `PrintOptionCode`, `UpdateUser`, `InnerStatus`, `OrderRowID`.
- `OutboxMessages`: שורת סאגה ושורות `OpenTextRequest`.
- `PdfContext`: אובייקט עבודה פנימי לסאגה.

#### תרחישי שימוש

- שיוך PDF של ביטוח לאומי לדרישה בסטטוס מותר והעברת הקובץ לתיקיית BL.
- שיוך PDF של מטופל לעצמו עם `PrintOptionCode=ClalitOnline`, קביעת `ReadyForOpenText` והעברה לתיקיית OpenText.
- שיוך PDF לגורם שאינו דורש העברת קובץ, שמירה במסד הנתונים ללא move.
- כשל בהעברת קובץ או חסר קובץ - rollback מקומי והודעת שגיאה.

### 4.2 Outbox, OpenText ועדכון סטטוס אסינכרוני

#### מטרת הפיצ'ר

לנתק את העלאת הקובץ ל-OpenText מהפעולה הסינכרונית של המשתמש, ולאפשר retry ו-rollback במקרה כשל.

#### תהליך העבודה העסקי

1. בסיום צעדי הסאגה נכתבת הודעת `OpenTextRequest` ל-`OutboxMessages`.
2. `OutboxProcessor` רץ ברקע כל עוד האפליקציה פעילה.
3. בכל מחזור הוא מנסה למשוך עד 10 הודעות ממתינות.
4. ההודעות ננעלות באמצעות SQL עם `ROWLOCK`, `READPAST`, `UPDLOCK` ומועברות לסטטוס `PROCESSING`.
5. השירות שולח את payload ל-OpenText.
6. אם OpenText מחזיר הצלחה ויש `nodeId`, מתעדכן `OT_GUID` בטבלת PDF.
7. סטטוס הדרישה מתעדכן באמצעות `spChangeRequirementStatus`.
8. שורת הסאגה מסומנת `COMPLETED`.
9. במקרה כשל, ההודעה חוזרת ל-`PENDING` ו-`RetryCount` גדל.
10. לאחר מספר ניסיונות מקסימלי מופעל rollback עם סיבה `OT_RetryExceeded`.
11. במסלול `OT_RetryExceeded`, סטטוס ה-PDF מתעדכן ל-`ToDelete`.
12. בכשלי rollback אחרים, סטטוס ה-PDF מוחזר ל-`NotHandled`.

#### שדות וקלטים

Payload ל-OpenText כולל:

- `loggedUser`
- `addVersion`
- `fileName`
- `fileData` כ-Base64
- `catAttrs` עם פרטי מטופל, מרפאה, תחום רפואי, סוג מסמך, תאריכי מסמך, מערכת ועוד.

`AdditionalInfo` ב-Outbox כולל:

- נתיב מקור.
- נתיב נוכחי.
- נתיב מקורי כפי שנשמר ב-DB.
- `PdfRowId`.
- `RequirementId`.
- `RequirementInnerStatus`.
- `sagaMsgGuid`.
- `ClinicCode`.
- URL העלאה ל-OpenText.
- `OtGuid` לאחר הצלחה.

#### ולידציות

- הודעות נבחרות רק אם `Type='OpenTextRequest'`, `Status=PENDING`, `RetryCount < MaximumRetryNum`, ו-`CreatedAt >= LastUpdateMaximumRetry`.
- תשובת OpenText חייבת לכלול `nodeId` שניתן להמיר ל-long.
- אם `AdditionalInfo` לא ניתן לפענוח, נרשם לוג שגיאה.

#### הרשאות

- תהליך הרקע רץ תחת זהות האפליקציה/שרת.
- OpenText מקבל `loggedUser` מתוך `AppSettings.ApplicationUser`.

#### אינטגרציות חיצוניות

- OpenText REST API להעלאת קובץ.
- SQL Server.
- EventLog בשם `Taar.NetCore`.
- Kafka logging דרך ClalitGlobal logger.

#### שירותים ו-API רלוונטיים

- `IOpenTextService.UploadFileAsync(OpenTextPayload payload, string OpenTextUrl)`
- `OutboxProcessor.ExecuteAsync`
- `OutBoxRepository.GetTop10PendiongRowsAndLock`

#### מבנה הנתונים המרכזי

- `OutboxMessages.Status`: `START`, `BEFORE_MOVE`, `AFTER_MOVE`, `NO_NEED_MOVE`, `BEFORE_UPDATE_PDF`, `AFTER_UPDATE_PDF`, `PENDING`, `PROCESSING`, `SENT`, `COMPLETED`, `FAILED`, `ROLLED_BACK_START`, `ROLLED_BACK_COMPLETED`, `ROLLED_BACK_FAILED`.
- `RetryCount` ו-`LastErrorMessage` משמשים לניהול retry ותיעוד כשל.

#### תרחישי שימוש

- OpenText מצליח: `OT_GUID` נשמר, דרישה מתעדכנת, הסאגה מסתיימת.
- OpenText נכשל זמנית: ההודעה חוזרת ל-`PENDING` וממתינה לניסיון הבא.
- OpenText נכשל מעבר למקסימום: מופעל rollback.
- סאגה נתקעת מעל 10 דקות בסטטוסים ביניים (`AFTER_MOVE`, `BEFORE_UPDATE_PDF`, `AFTER_UPDATE_PDF`): שירות הרקע מנסה rollback ישן.

### 4.3 ביטול שיוך PDF לדרישה

#### מטרת הפיצ'ר

לאפשר למשתמש לבטל שיוך PDF שכבר הושלם, להחזיר את הקובץ וה-DB למצב קרוב למצב המקורי, ולהחזיר את הדרישה לסטטוס “נשלחה בקשה ליחידה”.

#### תהליך העבודה העסקי

1. במסך `RequirementInfo.ascx`, אם לדרישה יש `OT_GUID`, מוצגים קישור “הצג” וכפתור “בטל שיוך”.
2. המשתמש לוחץ “בטל שיוך”.
3. מוצג overlay גלובלי עם הטקסט “מבטל שיוך...”.
4. המסך שולח `PdfRowId`, `UserName` ו-token ל-API.
5. ה-API מאמת token מול HandShake.
6. `RollbackService.ManualRollback` מחפש את הודעת הסאגה האחרונה עבור אותו `PdfRowId` שבה `Type='SagaPdfRqrAssgn'`, `Processed=1`, `Status=9`.
7. אם נמצאה הודעה, מבוצע rollback.
8. לאחר הצלחה, המסך מסתיר את כפתורי הצרופה ומרענן את גריד הדרישות.

#### מסכים רלוונטיים

- `TaharWeb/Controls/RequirementInfo.ascx`
- `TaharWeb/MainSite/RequestMainForm.aspx` דרך רענון `RefreshRequest()`.

#### שדות וקלטים

Payload ל-API:

- `PdfRowId` - מזהה שורת PDF.
- `UserName` - המשתמש המבצע מתוך session.
- `Token` - token HandShake.

#### ולידציות

- נדרש `OT_GUID` קיים כדי שהכפתור יוצג.
- נדרש token תקף.
- נדרשת שורת Outbox סאגה שהושלמה בהצלחה (`Status=COMPLETED`, ערך 9).
- נדרש `AdditionalInfo` תקין כדי לדעת נתיב קובץ, דרישה וסטטוס קודם.

#### הרשאות

- המשתמש חייב להיות מחובר ל-`TaharWeb`.
- ה-API מסתמך על token HandShake.
- אין בדיקת הרשאה עסקית נוספת בקוד הביטול מעבר לכך שהכפתור מוצג במסך דרישה עם session פעיל.

#### אינטגרציות חיצוניות

- HandShake.
- SQL Server.
- מערכת הקבצים: החזרת הקובץ לנתיב המקורי אם קיים.

#### שירותים ו-API רלוונטיים

- `POST /RequirementPdf/CancelAssignPdfToRequirement`
- `IRollbackService.ManualRollback`
- `OutBoxRepository.GetLastAssignPdfMsgByPdfRowIdAsync`
- `RollbackService.RollbackAsync`

#### מבנה הנתונים המרכזי

במהלך rollback מתעדכנים:

- `Tbl_PDFlist.PDFStatus` ל-`ToDelete` רק אם `Reason=OT_RetryExceeded`, אחרת ל-`NotHandled`.
- `Tbl_PDFlist.OT_GUID` ל-null.
- `Tbl_PDFlist.PdfFilepath` לנתיב המקורי אם קיים.
- `Tbl_PDFlist.RequirementID` ל-null.
- `Tbl_PDFlist.ClinicCode` לערך שנשמר ב-`AdditionalInfo`.
- `Requirements.InnerStatus` ל-`SentToUnit` דרך `spChangeRequirementStatus`.
- `OutboxMessages.Status` ל-`ROLLED_BACK_COMPLETED` או `ROLLED_BACK_FAILED`.

#### תרחישי שימוש

- ביטול שיוך תקין: הקובץ חוזר, הקישור מוסתר, הדרישות מתרעננות.
- לא נמצאה הודעת Outbox מתאימה: ה-API מחזיר הודעה שהשיוך ייתכן ישן ולא בוצע על ידי המודול; rollback לא מתבצע משום שאין שורת סאגה שממנה ניתן לשחזר את נתוני הפעולה.
- כשל בהחזרת קובץ/DB: ה-Outbox מסומן `ROLLED_BACK_FAILED` ונשמרת הודעת שגיאה.
- כשל API עם response תקין: המסך מנסה לחלץ `message` מגוף התשובה ולהציג אותו למשתמש.
- כשל תקשורת ללא response מה-API: `RequirementInfo.webExSendCancelAssignmentReq` מחזיר `false` ללא הודעת משתמש ייעודית, וה-loader נסגר ב-`finally`.

### 4.4 קריאה והצגת קובץ מ-OpenText

#### מטרת הפיצ'ר

לאפשר צפייה בצרופה שנשמרה ב-OpenText מתוך מסכי דרישה ורשימת דרישות, ללא הורדה ידנית של הקובץ למחשב המשתמש.

#### תהליך העבודה העסקי

1. המסך בודק אם לדרישה/שורת PDF יש `OT_GUID` שאינו ריק ואינו `0`.
2. אם כן, מוצג קישור “הצג”.
3. לחיצה על הקישור מפעילה JavaScript `showAttachments(guid)`.
4. נפתח popup full-screen יחסי עם loader.
5. הדפדפן מבצע `fetch` ל-`OpenTextHandler.ashx?OT_GUID={guid}`.
6. ה-handler בודק session ו-`OT_GUID`.
7. ה-handler קורא מ-OpenText באמצעות `WebClient.DownloadData` עם `UseDefaultCredentials=true`.
8. התוכן מוחזר לדפדפן כ-binary עם `Content-Disposition:inline`.
9. המסך מציג את הקובץ בתוך iframe.

#### מסכים רלוונטיים

- `RequirementInfo.ascx` - פרטי דרישה.
- `RequestRequirementsList.ascx` - גריד דרישות בבקשה.
- `OpenTextHandler.ashx` - handler backend לקריאת הקובץ.

#### שדות וקלטים

- Query string: `OT_GUID`.
- Session: `UserDomain`, `UserName`, `UserMosad`, `ClientIP`.
- Config: `ReadOpenTextFile` מתוך `pdfAutoAttachGeneral`.

#### ולידציות

- אם `OT_GUID` חסר: HTTP 400 והודעה “חסר מידע לאיחזור הקובץ”.
- אם `UserName` חסר ב-session: HTTP 401 והודעה “המשתמש אינו מחובר”.
- אם כתובת OpenText חסרה בקונפיג: HTTP 500.
- WebException מול OpenText: HTTP 500 והודעה “שגיאה באיחזור הקובץ”.

#### הרשאות

- נדרש session פעיל.
- ב-`RequestRequirementsList` קישור צרופות מוצג לפי קיום `OT_GUID`.
- קיימת בדיקת הרשאה `AllowViewMedInfoFromOT` עבור קישור מסוג תיק (`lnkViewMedInfoFromOT`), אך קישור הצרופות החדש מוצג לפי `OT_GUID` בלבד.
- `OpenTextHandler.ashx` בודק session ו-`OT_GUID`, אך אינו מצליב את ה-`OT_GUID` מול הדרישה או מול המשתמש הנוכחי. זהו מודל ההרשאה הממומש בפועל עבור צפייה בצרופות.

#### אינטגרציות חיצוניות

- OpenText read endpoint.
- Windows/default credentials דרך `WebClient.UseDefaultCredentials`.
- לוגים דרך `LogUtilityClass`.

#### שירותים ו-API רלוונטיים

- `GET /MainSite/PdfHandlers/OpenTextHandler.ashx?OT_GUID={id}`

#### מבנה הנתונים המרכזי

- `OT_GUID` מתוך רשומת PDF/דרישה.
- `PageCount` מוצג במסך פרטי דרישה אם קיים. ערך `-1` מוצג כ“לא ידוע”; אם אין `OT_GUID` וגם `PageCount=-1`, שורת מספר העמודים מוסתרת.

#### תרחישי שימוש

- צפייה תקינה בקובץ PDF מתוך popup.
- session פג: JavaScript מזהה 401 ומנסה לנווט לדף הכניסה של המערכת.
- כשל בשרת: alert “שגיאה בטעינת הקובץ”.

## 5. תהליכים עסקיים

### 5.1 שיוך PDF במסלול חדש

1. משתמש בוחר דרישה ל-PDF.
2. המערכת בודקת feature flag וקבוצת מבקש.
3. המערכת מבצעת ולידציה למסך הדרישה.
4. המערכת מקבלת token.
5. המערכת שולחת בקשת שיוך ל-API.
6. השירות מריץ סאגה:
   - יצירת שורת סאגה ב-Outbox.
   - ולידציה.
   - ספירת עמודים ועדכון `PageCount`.
   - קביעת סטטוס PDF.
   - העברת קובץ אם נדרש.
   - עדכון `Tbl_PDFlist`.
   - יצירת הודעת OpenText.
7. המסך מעדכן דרישה ומציג הצלחה.
8. Outbox מעדכן OpenText וסטטוס דרישה ברקע.

### 5.2 ביטול שיוך

1. המשתמש פותח דרישה עם `OT_GUID`.
2. המשתמש לוחץ “בטל שיוך”.
3. נשלח token ו-`PdfRowId` ל-API.
4. השירות מחפש את שורת הסאגה האחרונה שהושלמה.
5. השירות מחזיר קובץ, מאפס `OT_GUID` ו-`RequirementID`, ומחזיר סטטוס דרישה ל-`SentToUnit`.
6. המסך מסתיר את הצרופה ומרענן את הגריד.

### 5.3 צפייה בקובץ OpenText

1. המסך מציג “הצג” אם קיים `OT_GUID`.
2. לחיצה פותחת popup ו-loader.
3. handler קורא מ-OpenText לפי `OT_GUID`.
4. הקובץ מוצג inline ב-iframe.

## 6. API ושירותים

השירותים משתמשים ב-`LogicResult` להעברת סטטוס, הודעה וקוד HTTP לוגי. השדה `success` משמש גם לוגיקת הצגת הודעות למשתמש, ולכן צרכני השירות צריכים לפרש אותו יחד עם `statusCode` והטקסט המוחזר, ולא כמדד יחיד להצלחה טכנית.

### RequirementPdfController.AssignPdfToRequirement

- Method: `POST`
- Route: `/RequirementPdf/AssignPdfToRequirement`
- Body: `PdfRqrmntAssgnmntParams`
- הצלחה: HTTP 200 עם `Message = "PDF {pdfId} assigned to reuirementId {requirementId} successfully"`.
- token לא תקף: HTTP 400 עם `Check token failed`.
- שגיאה פנימית: HTTP 500 עם message מהשכבה הפנימית.

### RequirementPdfController.CancelAssignPdfToRequirement

- Method: `POST`
- Route: `/RequirementPdf/CancelAssignPdfToRequirement`
- Body: `MenualRollbackAssgnmntParams`
- הצלחה: HTTP 200 עם הודעת ביטול.
- token לא תקף: HTTP 400.
- הודעת שיוך לא נמצאה: HTTP 204 לפי מימוש `rb_Msg_Not_Found`.

### RequirementPdfController.CheckServer

- Method: `GET`
- Route: `/RequirementPdf/CheckServer`
- Response: `true`.
- משמש את `TaharWeb` לבדיקת זמינות לוגית, אך אינו חוסם המשך פעולה במקרה כשל.

### OpenTextHandler

- Method: `GET`
- Route: `/MainSite/PdfHandlers/OpenTextHandler.ashx?OT_GUID={id}`
- Response: binary content, לרוב PDF, עם `Content-Disposition:inline`.

### שירותים פנימיים

- `IHandShakeService.CheckToken`
- `IHandShakeService.GetToken`
- `IOpenTextService.UploadFileAsync`
- `ISagaRunner.RunAsync`
- `IRollbackService.RollbackAsync`
- `IOutBoxRepository.GetTop10PendiongRowsAndLock`

## 7. מודל הנתונים

### Requirements

שדות בקוד:

- `RequirementID` - מזהה דרישה.
- `UnitCode` - יחידה נותנת טיפול.
- `PrintOptionCode` - אופן העברה/הדפסה.
- `UpdateUser` - משתמש מעדכן.
- `InnerStatus` - סטטוס פנימי.
- `OrderRowID` - מזהה שורת הזמנה/בקשה.

### Tbl_PDFlist

שדות בקוד:

- `RowID` - מזהה שורת קובץ.
- `PdfFilepath` - נתיב קובץ.
- `PDFStatus` - סטטוס PDF.
- `RequesterType` - קבוצת מבקש.
- `OT_GUID` - מזהה OpenText.
- `OTFileName` - נתיב/שם קובץ עבור OpenText.
- `RequirementID` - הדרישה המקושרת.
- `PageCount` - מספר עמודים.
- `ClinicCode` - קוד מרפאה.

### OutboxMessages

שדות בקוד:

- `Id`
- `CreatedAt`
- `Type`
- `Payload`
- `Processed`
- `ProcessedAt`
- `Status`
- `RetryCount`
- `LastErrorMessage`
- `AdditionalInfo`

סוגי הודעות בפועל:

- `SagaPdfRqrAssgn` - שורת בקרה לתהליך שיוך PDF.
- `OpenTextRequest` - בקשת העלאה ל-OpenText.

### Stored procedures

- `spUpdatePDFListData @RowID, @RequirementID, @PDFStatus`
- `spGetMedDocPDFToOT @DocRowID, @CurrentRequiremntID`
- `spChangeRequirementStatus @RequirementID, @InnerStatus, @UpdateUser`

## 8. הרשאות ואבטחה

- `TaharWeb` בודק session בכל מסכי WebForms שנבדקו.
- `PdfRequirementAssignment` אינו משתמש ב-ASP.NET authorization; בקרת הכניסה נעשית באמצעות HandShake token.
- `OpenTextHandler` מחייב `UserName` ב-session.
- הפעלת המסלול החדש מוגבלת לפי קבוצת מבקש בקונפיג.
- צפייה ב-OpenText דרך קישור סוג תיק קיימת רק אם `blSecurity.IsObjectPermittedForUser("lnkViewMedInfoFromOT", "RequirementsRows", user)` מחזיר true.
- צפייה בצרופות דרך `tblLnkAttachments` מבוססת על קיום `OT_GUID`; ה-handler מחייב session פעיל אך אינו מבצע בדיקת בעלות עסקית של ה-`OT_GUID` מול הדרישה או מול המשתמש הנוכחי.

## 9. תלויות ואינטגרציות

### תלויות קונפיגורציה ב-TaharWeb

- `pdfAutoAttachGeneral/EnablePdfAutoAttach`
- `pdfAutoAttachGeneral/ReadOpenTextFile`
- `pdfAutoAttachGeneral/PdfAssignmentToReqApi`
- `pdfAutoAttachGeneral/CancelPdfAssignmentApi`
- `allowedGroupsNewPdfAttach/*`

### תלויות קונפיגורציה ב-PdfRequirementAssignment

- `ConnectionStrings/DefaultConnection`
- `AppSettings/ApplicationUser`
- `AppSettings/SystemName`
- `AppSettings/UpdatingUser`
- `PdfSettings/SourcePath`
- `PdfSettings/TargetOtPath`
- `PdfSettings/TargetBlPath`
- `OpenTextSettings/DemographyAppCode`
- `OpenTextSettings/OpenTextUrl`
- `OpenTextSettings/MaximumRetryNum`
- `OpenTextSettings/LastUpdateMaximumRetry`
- `HandShakeSettings/GetKeyUrl`
- `HandShakeSettings/CheckKeyUrl`
- `HandShakeSettings/AppId`
- `HandShakeSettings/Hospital`
- `HandShakeSettings/CertificateName`
- `Logging/ClalitGlobal/KafkaParameters/*`

### אינטגרציות

- HandShake: קבלת ובדיקת token עם certificate store.
- OpenText upload: שליחת payload JSON עם קובץ Base64.
- OpenText read: קריאת binary לפי `OT_GUID`.
- SQL Server: EF Core, stored procedures וטבלאות קיימות.
- מערכת קבצים: נתיבי DFS/תיקיות מקור ויעד.
- Logging: ClalitGlobal, EventLog, `LogUtilityClass`.

## 10. סיכום

השינויים מוסיפים שכבת שירות ייעודית לשיוך PDF לדרישה, עם הפרדה בין פעולה סינכרונית מול המשתמש לבין העלאה אסינכרונית ל-OpenText. ב-`TaharWeb` נוספה שליטה בקונפיג, הצגת צרופות, ביטול שיוך ויכולת צפייה בקובץ מ-OpenText.

המסלול החדש אינו מחליף לגמרי את המסלול הישן; הוא מופעל רק לפי feature flag וקבוצת מבקש. לכן תחזוקה עתידית צריכה להתייחס לשני המסלולים במקביל.

מבחינת תחזוקה, יש לשמור על התאמה בין הגדרות `Web.config` לבין קבוצות המבקשים שמיועדות למסלול החדש, משום שכיבוי הדגל או הקבוצה מחזיר את השמירה למסלול `oldSave_Click`. בנוסף, תצוגת הצרופות נשענת על session פעיל ו-`OT_GUID`, ללא אימות בעלות עסקית נוסף ב-handler, ותוצאות השירותים דורשות פירוש משולב של `LogicResult.success`, קוד הסטטוס וההודעה המוחזרת.

</div>
