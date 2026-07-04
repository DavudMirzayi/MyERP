using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Infrastructure.Shared.Files
{

    /// <summary>
    /// اطلاعات فایل آپلودشده.
    /// </summary>
    public sealed record UploadedFile(string FileName, string StoragePath, string PublicUrl, long SizeInBytes, string ContentType);



}
