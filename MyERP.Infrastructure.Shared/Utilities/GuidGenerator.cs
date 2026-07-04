using MyERP.BuildingBlocks.Application.Abstractions.Utilities;

namespace MyERP.Infrastructure.Shared.Utilites
{
    public sealed class GuidGenerator : IGuidGenerator
    {
        public Guid Create()
        {
            return Guid.CreateVersion7();
        }
    }

    //public sealed class Guid7Generator : IGuidGenerator
    //{
    //	public Guid Create()
    //	{
    //		// 128 بیت یا 16 بایت برای GUID
    //		Span<byte> bytes = stackalloc byte[16];

    //		// 1. دریافت زمان فعلی به میلی‌ثانیه (Unix Epoch) - 48 بیت اول
    //		long timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    //		// قرار دادن 48 بیت زمان در بایت‌های 0 تا 5 به صورت Big-Endian
    //		BinaryPrimitives.WriteInt64BigEndian(bytes, timestamp << 16);

    //		// 2. تولید 10 بایت تصادفی برای بقیه فضا
    //		RandomNumberGenerator.Fill(bytes.Slice(6));

    //		// 3. تنظیم Version (بیت‌های 48 تا 51 باید 0111 باشند که معادل 7 است)
    //		// بایت ششم: نیمه بالا ورژن، نیمه پایین بخشی از رندوم
    //		bytes[6] = (byte)((bytes[6] & 0x0F) | 0x70);

    //		// 4. تنظیم Variant (بیت‌های 64 و 65 باید 10 باشند - استاندارد RFC 4122)
    //		bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80);

    //		// 5. اصلاح Endianness برای .NET Guid
    //		// دات‌نت در سازنده Guid(ReadOnlySpan<byte>) انتظار دارد:
    //		// سه بخش اول (Data1, Data2, Data3) با Endianness سیستم (معمولا Little) باشند.
    //		// بنابراین اگر روی سیستم Little-Endian هستیم، باید بایت‌ها را جابجا کنیم تا
    //		// خاصیت مرتب‌سازی زمانی (Time-Ordered) حفظ شود.

    //		return new Guid(bytes);
    //	}
    //}
}

// وقتی به .NET 9 ارتقا دادید، می‌توانید بدنه GuidGenerator.NewGuid را به Guid.CreateVersion7 تغییر دهید و بقیه کدها بدون تغییر باقی می‌مانند
