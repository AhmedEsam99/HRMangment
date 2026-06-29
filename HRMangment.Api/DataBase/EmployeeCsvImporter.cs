using System;
using System.IO;
using CsvHelper;
using System.Linq;
using System.Text;
using System.Globalization;
using CsvHelper.Configuration;
using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace HRMangment.Api.DataImport
{
    public class EmployeeCsvImporter
    {
        private readonly ApplicationDbContext _context;

        public EmployeeCsvImporter(ApplicationDbContext context)
        {
            _context = context;
        }

        public void ImportEmployeesFromCsv(string filePath)
        {
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = false,
                Encoding = Encoding.UTF8,
                DetectDelimiter = true,
                BadDataFound = null,
                MissingFieldFound = null
            };

            using var reader = new StreamReader(filePath, Encoding.UTF8);
            using var csv = new CsvReader(reader, config);

            // =============== FileNo الموجود ===============
            var existingFileNos = new HashSet<int>(
                _context.Employees
                    .AsNoTracking()
                    .Where(e => e.FileNo.HasValue)
                    .Select(e => e.FileNo!.Value)
                    .ToList()
            );

            // =============== Lookups (in-memory) ===============
            var departmentsByName = _context.Departments
                .AsNoTracking()
                .Where(d => d.IsActive)
                .ToList()
                .ToDictionary(d => Normalize(d.Name), d => d.Id, StringComparer.OrdinalIgnoreCase);

            var companiesByName = _context.Companies
                .AsNoTracking()
                .ToList()
                .ToDictionary(c => Normalize(c.Name), c => c.Id, StringComparer.OrdinalIgnoreCase);

            // Positions ممكن يتكرر عندك (Name + Dept) فنبني dictionary بشكل آمن
            var positionsList = _context.Positions
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Select(p => new { p.Id, p.Name, p.DepartmentId })
                .ToList();

            var positionsByNameAndDept = new Dictionary<(string Name, Guid DeptId), Guid>();
            foreach (var p in positionsList)
            {
                var key = (Name: Normalize(p.Name), DeptId: p.DepartmentId);
                if (!positionsByNameAndDept.ContainsKey(key))
                    positionsByNameAndDept.Add(key, p.Id);
            }

            // =============== Collect missing references ===============
            var missingRefs = new List<MissingRefRow>();

            int imported = 0, skipped = 0, rowIndex = 0;
            string? lastDepartmentRaw = null;

            while (csv.Read())
            {
                rowIndex++;

                // ===== صف فاضي =====
                bool allEmpty = true;
                for (int i = 0; i < 17; i++)
                {
                    if (csv.TryGetField<string>(i, out var v) && !string.IsNullOrWhiteSpace(v))
                    {
                        allEmpty = false;
                        break;
                    }
                }
                if (allEmpty) { skipped++; continue; }

                // ===== Name =====
                var name = csv.TryGetField<string>(2, out var nv) ? nv?.Trim() : null;

                // Skip عناوين/صفوف ملهاش لازمة
                if (string.IsNullOrWhiteSpace(name) ||
                    name.Equals("Name", StringComparison.OrdinalIgnoreCase) ||
                    name.Contains("كشف", StringComparison.OrdinalIgnoreCase) ||
                    int.TryParse(name, out _))
                {
                    skipped++;
                    continue;
                }

                // ===== Read fields =====
                var fileNoStr = csv.TryGetField<string>(1, out var fno) ? fno : null;
                var deptRaw = csv.TryGetField<string>(3, out var d) ? d : null;
                var posRaw = csv.TryGetField<string>(4, out var p) ? p : null;
                var hiringDate = csv.TryGetField<string>(5, out var hd) ? hd : null;
                var basicSalary = csv.TryGetField<string>(6, out var bs) ? bs : null;

                // Docs columns
                var passportNo = csv.TryGetField<string>(7, out var pn) ? pn : null;
                var nationality = csv.TryGetField<string>(8, out var nat) ? nat : null;
                var civilNo = csv.TryGetField<string>(9, out var cn) ? cn : null;
                var compRaw = csv.TryGetField<string>(10, out var c) ? c : null;
                var dob = csv.TryGetField<string>(11, out var dobVal) ? dobVal : null;
                var resExp = csv.TryGetField<string>(12, out var re) ? re : null;
                var passExp = csv.TryGetField<string>(13, out var pe) ? pe : null;
                var passInOut = csv.TryGetField<string>(14, out var pi) ? pi : null;

                var notes = csv.TryGetField<string>(15, out var n) ? n : null;
                var backVac = csv.TryGetField<string>(16, out var bv) ? bv : null;

                var fileNo = ParseInt(fileNoStr);

                // Duplicate FileNo
                if (fileNo.HasValue && existingFileNos.Contains(fileNo.Value))
                {
                    Console.WriteLine($"[SKIP] Duplicate FileNo={fileNo.Value} - {name} | Row={rowIndex}");
                    skipped++;
                    continue;
                }

                // ===== Forward fill Department RAW =====
                var deptClean = NullIfEmpty(deptRaw);
                if (!string.IsNullOrWhiteSpace(deptClean))
                    lastDepartmentRaw = deptClean;
                else
                    deptClean = lastDepartmentRaw; // ممكن تفضل null

                var posClean = NullIfEmpty(posRaw);
                var compClean = NullIfEmpty(compRaw);

                // ===== Lookup IDs (Optional) =====
                Guid? departmentId = null;
                Guid? companyId = null;
                Guid? positionId = null;

                if (!string.IsNullOrWhiteSpace(deptClean))
                {
                    var depKey = Normalize(deptClean);
                    if (departmentsByName.TryGetValue(depKey, out var depId))
                        departmentId = depId;
                }

                if (!string.IsNullOrWhiteSpace(compClean))
                {
                    var compKey = Normalize(compClean);
                    if (companiesByName.TryGetValue(compKey, out var compId))
                        companyId = compId;
                }

                if (!string.IsNullOrWhiteSpace(posClean) && departmentId.HasValue)
                {
                    var posKey = Normalize(posClean);
                    if (positionsByNameAndDept.TryGetValue((posKey, departmentId.Value), out var posId))
                        positionId = posId;
                }

                // ===== Create employee (store docs in Employee columns) =====
                var employee = new Employee
                {
                    Id = Guid.NewGuid(),
                    Name = name.Trim(),
                    FileNo = fileNo,

                    DepartmentId = departmentId,
                    PositionId = positionId,
                    CompanyId = companyId,

                    DepartmentName = deptClean,
                    PositionName = posClean,
                    CompanyName = compClean,

                    HiringDate = ParseDate(hiringDate),
                    BasicSalary = ParseDecimal(basicSalary),

                    Nationality = string.IsNullOrWhiteSpace(nationality) ? "Unknown" : nationality.Trim(),
                    CivilNumber = NullIfEmpty(civilNo),
                    DateOfBirth = ParseDate(dob),

                    // ✅ Docs data saved directly in Employee
                    PassportNumber = NullIfEmpty(passportNo),
                    PassportExpiryDate = ParseDate(passExp),
                    ResidencyExpiryDate = ParseDate(resExp),
                    PassportInOutStatus = NullIfEmpty(passInOut),

                    // MedicalReportNumber / MedicalReportExpiry مش موجودين في CSV الحالي لو أضفت
                    // أعمدتهم في CSV لاحقًا هنوصلهم هنا

                    Notes = NullIfEmpty(notes),
                    BackFromVacationDate = ParseDate(backVac),

                    Status = "Active"
                };

                _context.Employees.Add(employee);

                if (fileNo.HasValue)
                    existingFileNos.Add(fileNo.Value);

                imported++;

                // ===== collect missing IDs rows =====
                if (!departmentId.HasValue || !positionId.HasValue || !companyId.HasValue)
                {
                    missingRefs.Add(new MissingRefRow
                    {
                        Row = rowIndex,
                        Name = employee.Name,
                        DepartmentName = deptClean,
                        PositionName = posClean,
                        CompanyName = compClean,
                        DepartmentId = departmentId,
                        PositionId = positionId,
                        CompanyId = companyId
                    });
                }
            }

            _context.SaveChanges();
            Console.WriteLine($">>> CSV Import finished. Imported = {imported}, Skipped = {skipped}");

            // ===== Export missing refs CSV =====
            if (missingRefs.Count > 0)
            {
                var outPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "employees_missing_ids.csv"
                );

                using var sw = new StreamWriter(outPath, false, Encoding.UTF8);
                sw.WriteLine("Row,Name,DepartmentName,PositionName,CompanyName,DepartmentId,PositionId,CompanyId");

                foreach (var x in missingRefs)
                {
                    sw.WriteLine($"{x.Row},\"{Escape(x.Name)}\",\"{Escape(x.DepartmentName)}\",\"{Escape(x.PositionName)}\",\"{Escape(x.CompanyName)}\",{x.DepartmentId},{x.PositionId},{x.CompanyId}");
                }

                Console.WriteLine($">>> Missing IDs CSV saved: {outPath} | Count={missingRefs.Count}");
            }
        }

        // ================= Helpers =================
        private static string Normalize(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var x = s.Trim();
            x = Regex.Replace(x, @"\s+", " ");
            x = Regex.Replace(x, @"\s*&\s*", "&");
            return x;
        }

        private static string Escape(string? s)
            => (s ?? "").Replace("\"", "\"\"");

        private static string? NullIfEmpty(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static int? ParseInt(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (int.TryParse(value, out var i))
                return i;

            if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
                return (int)d;

            return null;
        }

        private static decimal? ParseDecimal(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
                return d;

            return null;
        }

        private static DateTime? ParseDate(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            string[] formats =
            {
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-dd",
                "dd/MM/yyyy",
                "d/M/yyyy",
                "MM/dd/yyyy",
            };

            if (DateTime.TryParseExact(value, formats, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var dt))
                return dt;

            if (DateTime.TryParse(value, out dt))
                return dt;

            return null;
        }

        // DTO for missing report
        private class MissingRefRow
        {
            public int Row { get; set; }
            public string Name { get; set; } = "";
            public string? DepartmentName { get; set; }
            public string? PositionName { get; set; }
            public string? CompanyName { get; set; }

            public Guid? DepartmentId { get; set; }
            public Guid? PositionId { get; set; }
            public Guid? CompanyId { get; set; }
        }
    }
}