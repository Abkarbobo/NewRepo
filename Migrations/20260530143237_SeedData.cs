using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TanwirWebsite.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "DescriptionAr", "DescriptionEn", "DisplayOrder", "Icon", "IsActive", "TitleAr", "TitleEn" },
                values: new object[,]
                {
                    { 1, "نتولى كافة معاملاتك الحكومية باحترافية وسرعة", "We handle all your government transactions professionally", 1, "fas fa-file-signature", true, "تخليص المعاملات الحكومية", "Government Transactions" },
                    { 2, "نقدم خدمات التأشيرات لجميع الجنسيات", "We provide visa services for all nationalities", 2, "fas fa-passport", true, "التأشيرات والزيارات الدولية", "International Visas" },
                    { 3, "باقات سياحية متكاملة بأفضل الأسعار", "Integrated tourism packages at best prices", 3, "fas fa-plane-departure", true, "السفر والسياحة", "Travel & Tourism" }
                });

            migrationBuilder.InsertData(
                table: "SiteSettings",
                columns: new[] { "Id", "Description", "Key", "Value" },
                values: new object[,]
                {
                    { 1, "رقم الهاتف الأول", "phone1", "03 736 0315" },
                    { 2, "رقم الهاتف الثاني", "phone2", "055 480 2877" },
                    { 3, "رقم الهاتف الثالث", "phone3", "052 608 0446" },
                    { 4, "البريد الإلكتروني", "email", "info@tanwir-travel.com" },
                    { 5, "العنوان بالعربية", "address_ar", "دولة الإمارات - العين - وسط المدينة - شارع سلطان بن زايد" },
                    { 6, "العنوان بالإنجليزية", "address_en", "UAE, Al Ain - City Center - Sultan Bin Zayed St" }
                });

            migrationBuilder.InsertData(
                table: "Testimonials",
                columns: new[] { "Id", "AvatarUrl", "ClientName", "ClientTitle", "CreatedAt", "IsActive", "QuoteAr", "QuoteEn" },
                values: new object[,]
                {
                    { 1, "https://i.pravatar.cc/150?img=12", "أحمد محمد", "رجل أعمال", new DateTime(2026, 5, 30, 18, 32, 37, 105, DateTimeKind.Local).AddTicks(1938), true, "خدمة ممتازة وسريعة في إنهاء معاملات الإقامة. فريق العمل محترف للغاية.", "Excellent and fast service in completing residency transactions. Very professional team." },
                    { 2, "https://i.pravatar.cc/150?img=5", "سارة علي", "سائحة", new DateTime(2026, 5, 30, 18, 32, 37, 105, DateTimeKind.Local).AddTicks(1952), true, "أفضل باقات شهر العسل. الأسعار كانت تنافسية والتنظيم رائع.", "Best honeymoon packages. Prices were competitive and organization was great." },
                    { 3, "https://i.pravatar.cc/150?img=60", "خالد سالم", "مدير شركة", new DateTime(2026, 5, 30, 18, 32, 37, 105, DateTimeKind.Local).AddTicks(1954), true, "تعامل راقي واحترافية عالية في تخليص معاملات الشركة.", "High-class dealing and professionalism in clearing company transactions." }
                });

            migrationBuilder.InsertData(
                table: "ServiceItems",
                columns: new[] { "Id", "DisplayOrder", "ServiceId", "TextAr", "TextEn" },
                values: new object[,]
                {
                    { 1, 1, 1, "خدمات الشركات ورجال الأعمال (تسهيل)", "Corporate & Business Services (Tashil)" },
                    { 2, 2, 1, "العمالة المساعدة (تدبير)", "Domestic Helper (Tadbeer)" },
                    { 3, 3, 1, "الهوية والجنسية والجمارك", "Identity, Citizenship & Customs" },
                    { 4, 4, 1, "إصدار وتجديد الرخص التجارية", "Trade License Issuance & Renewal" },
                    { 5, 1, 2, "تأشيرات الأشقاء السودانيين", "Sudanese Brothers Visas" },
                    { 6, 2, 2, "تأشيرات المملكة العربية السعودية", "Saudi Arabia Visas" },
                    { 7, 3, 2, "تأشيرات دولية متعددة", "Multiple International Visas" },
                    { 8, 1, 3, "حجوزات الطيران والفنادق", "Flight & Hotel Bookings" },
                    { 9, 2, 3, "باقات شهر العسل", "Honeymoon Packages" },
                    { 10, 3, 3, "رحلات الحج والعمرة", "Hajj & Umrah Trips" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ServiceItems",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SiteSettings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Testimonials",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Testimonials",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Testimonials",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
