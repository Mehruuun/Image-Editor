# Image Editor

برنامه‌ی دسکتاپ `WPF` با ورود و ثبت‌نام کاربر و ویرایش ساده‌ی تصویر.

## Features
- Sign up / sign in (passwords hashed with PBKDF2)
- Open and save images
- Brightness, contrast, sharpening (OpenCV)
- Grayscale histogram (ScottPlot)

## Tech
C#, .NET 7, WPF, MVVM, Entity Framework Core, PostgreSQL, Telerik UI for WPF

## Run
1. Install PostgreSQL and the .NET SDK.
2. Telerik packages need a Telerik account (trial or license) and its NuGet feed.
3. Set the connection string, then restart Visual Studio:

```
setx IMAGEEDITOR_DB "Host=localhost;Database=mydb;Username=postgres;Password=YOUR_PASSWORD"
```
