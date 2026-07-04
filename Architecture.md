مقدمه
این مستند به تشریح معماری نرم‌افزار و ساختار پوشه‌بندی پروژه ERP می‌پردازد. پروژه با رویکرد ماژولار مونولیتیک طراحی شده است که ترکیبی از مزایای معماری مونولیتیک و ماژولار را ارائه می‌دهد.

🎯 هدف این مستند
ثبات معماری: اطمینان از پیروی همه توسعه‌دهندگان از یک معماری واحد
راهنمای توسعه: کمک به توسعه‌دهندگان جدید برای درک سریع ساختار پروژه
داکیومنت زنده: مرجعی برای تصمیم‌گیری‌های معماری در آینده
کاهش هزینه نگهداری: با استانداردسازی ساختار کد


🏗️ معماری کلی پروژه
📊 نمودار معماری
┌─────────────────────────────────────────────────────────────┐

│ Presentation Layer │

│ (Controllers, APIs) │

└───────────────────────────┬──────────────────────────────────┘

│

┌───────────────────────────▼──────────────────────────────────┐

│ Application Layer │

│ (Commands, Queries, Handlers) │

└───────────────────────────┬──────────────────────────────────┘

│

┌───────────────────────────▼──────────────────────────────────┐

│ Domain Layer │

│ (Entities, Value Objects, Business Rules) │

└───────────────────────────┬──────────────────────────────────┘

│

┌───────────────────────────▼──────────────────────────────────┐

│ Infrastructure Layer │

│ (Persistence, External Services, Caching) │

└──────────────────────────────────────────────────────────────┘

🔑 اصول معماری
Clean Architecture: پیروی از قانون وابستگی (Dependency Rule)
Domain-Driven Design (DDD): تمرکز بر دامنه کسب‌وکار
CQRS: جداسازی عملیات خواندن و نوشتن
Event-Driven Architecture: ارتباط غیرهمزمان بین ماژول‌ها


📂 ساختار پوشه‌بندی
🎪 ساختار کلی پروژه
ERP.Solution/

├── 📁 src/ # کدهای منبع

│ ├── 📁 Core/ # هسته مشترک سیستم

│ ├── 📁 Modules/ # ماژول‌های کسب‌وکار

│ └── 📁 Host/ # میزبان اصلی برنامه

├── 📁 tests/ # تست‌های پروژه

├── 📁 docs/ # مستندات پروژه

├── 📁 scripts/ # اسکریپت‌های کمکی

├── 📁 .github/ # تنظیمات GitHub

├── 📄 README.md # معرفی پروژه

├── 📄 ARCHITECTURE.md # این فایل

├── 📄 CONTRIBUTING.md # راهنمای مشارکت

└── 📄 .editorconfig # تنظیمات ادیتور

📦 ساختار هر ماژول
هر ماژول از ۴ پروژه مستقل تشکیل شده است:

📁 Identity/ # ماژول مدیریت هویت

├── 📁 Identity.Domain/ # پروژه کلاس لایبرری (.NET Class Library)

│ ├── 📁 Entities/ # موجودیت‌های دامنه

│ ├── 📁 ValueObjects/ # اشیاء ارزش

│ ├── 📁 DomainEvents/ # رویدادهای دامنه

│ ├── 📁 Specifications/ # الگوی Specification

│ ├── 📁 Interfaces/ # اینترفیس‌های ریپازیتوری

│ ├── 📁 Enums/ # Enumهای دامنه

│ ├── 📁 Services/ # سرویس‌های دامنه

│ ├── 📁 Exceptions/ # Exceptionهای دامنه

│ └── 📄 Identity.Domain.csproj # فایل پروژه

├── 📁 Identity.Application/ # پروژه کلاس لایبرری

│ ├── 📁 Features/ # سازمان‌دهی عمودی بر اساس Feature

│ ├── 📁 Services/ # سرویس‌های کاربرد

│ ├── 📁 DTOs/ # Data Transfer Objects

│ ├── 📁 Behaviors/ # Pipeline Behaviors

│ ├── 📁 EventHandlers/ # Handlerهای رویداد

│ ├── 📁 Mappings/ # مپینگ با AutoMapper

│ └── 📄 Identity.Application.csproj

├── 📁 Identity.Infrastructure/ # پروژه کلاس لایبرری

│ ├── 📁 Persistence/ # دسترسی به داده

│ ├── 📁 Services/ # سرویس‌های زیرساختی

│ ├── 📁 External/ # ارتباط با سرویس‌های خارجی

│ └── 📄 Identity.Infrastructure.csproj

├── 📁 Identity.Presentation/ # پروژه کلاس لایبرری

│ ├── 📁 Controllers/ # کنترلرهای API

│ ├── 📁 Endpoints/ # Endpointهای Minimal API

│ ├── 📁 Middlewares/ # میان‌افزارها

│ ├── 📁 Filters/ # فیلترهای API

│ ├── 📁 Models/ # مدل‌های درخواست/پاسخ

│ └── 📄 Identity.Presentation.csproj

└── 📁 Identity.API/ # پروژه وب API (اختیاری)

└── 📄 Identity.API.csproj

🧩 ماژول‌های پروژه
1️⃣ ماژول Identity (مدیریت هویت)
مسئولیت: مدیریت کاربران، نقش‌ها، دسترسی‌ها و احراز هویت

موجودیت‌های اصلی:
User (Aggregate Root)
Role
Permission
UserLoginHistory
ویژگی‌های کلیدی:
احراز هویت با JWT
مدیریت نقش‌ها و دسترسی‌ها
تاریخچه فعالیت کاربران
بازیابی رمز عبور
2️⃣ ماژول Inventory (کنترل موجودی)
مسئولیت: مدیریت محصولات، انبارها و موجودی کالا

موجودیت‌های اصلی:
Product (Aggregate Root)
Warehouse (Aggregate Root)
StockMovement
Category
ویژگی‌های کلیدی:
مدیریت موجودی لحظه‌ای
انتقال بین انبارها
هشدار کمبود موجودی
گزارش‌گیری پیشرفته