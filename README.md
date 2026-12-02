# To-do List: File Upload and Download

An ASP.NET Core MVC exercise based on the assignment near the end of the .NET 534 session recording. A to-do item has a name, description, deadline, and optional attachment. The task list shows the attachment name and a download link. Editing can replace an attachment; deleting a task also deletes its saved file.

## Run in Visual Studio

1. Open SQL Server Management Studio, connect to `(localdb)\MSSQLLocalDB`, and run `database/setup.sql`.
2. Open `TodoAttachmentTask.sln` in Visual Studio 2022 with the ASP.NET and web development workload.
3. If you use another SQL Server instance, update `ConnectionStrings:TodoDatabase` in `appsettings.json`. For SQL Express, use `Server=.\\SQLEXPRESS`.
4. Restore NuGet packages and press F5.

Attachments are saved under `App_Data/attachments`, outside `wwwroot`. The app accepts PDF, TXT, PNG, JPG, DOCX, and XLSX files up to 10 MB. It stores a generated file name on disk and the original name in SQL Server, then serves downloads through the `Download` action. Uploaded files are excluded from Git.

## Session requirements covered

- Create a task with name, description, deadline, and file.
- Show the uploaded file name on the list and download it from a link.
- Edit a task and optionally replace the file.
- Delete the stored file when deleting its task, following the file-cleanup point the instructor made while discussing brand logos.

