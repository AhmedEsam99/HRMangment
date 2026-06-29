
using HRMangment.Api.DataBase;
using HRMangment.Api.Entities;
using Microsoft.EntityFrameworkCore;

public static class DepartmentSeeder
{
    public static async Task SeedDepartmentsAsync(ApplicationDbContext context)
    {
        // 🔥 حط المسار بتاعك هنا
        var path = @"C:\Users\Kambosha\Downloads\departments_codes.csv";

        if (!File.Exists(path))
            throw new FileNotFoundException($"CSV file not found: {path}");

        var lines = await File.ReadAllLinesAsync(path);
        if (lines.Length <= 1) return; // header بس

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var cols = line.Split(',');
            if (cols.Length < 2) continue;

            var code = cols[0].Trim();
            var name = cols[1].Trim();

            if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name))
                continue;

            // optional IsActive column
            var isActive = true;
            if (cols.Length >= 3 && bool.TryParse(cols[2].Trim(), out var parsed))
                isActive = parsed;

            // Upsert by Code
            var existing = await context.Departments.FirstOrDefaultAsync(d => d.Code == code);

            if (existing == null)
            {
                context.Departments.Add(new Department
                {
                    Id = Guid.NewGuid(),
                    Code = code,
                    Name = name,
                    IsActive = isActive
                });
            }
            else
            {
                existing.Name = name;
                existing.IsActive = isActive;
            }
        }

        await context.SaveChangesAsync();
    }
}