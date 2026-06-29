
        using HRMangment.Api.DataBase;
        using HRMangment.Api.Entities;
        using Microsoft.EntityFrameworkCore;

public static class PositionSeeder
    {
        public static async Task SeedPositionsAsync(ApplicationDbContext context)
        {
            var path = @"C:\Users\Kambosha\Downloads\positions_from_big_file.csv";
        if (!File.Exists(path))
                throw new FileNotFoundException($"CSV file not found: {path}");

            var lines = await File.ReadAllLinesAsync(path);
            if (lines.Length <= 1) return;

            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var cols = line.Split(',');
                // PositionCode,PositionName,DepartmentCode,DepartmentName,IsActive
                if (cols.Length < 4) continue;

                var posCode = cols[0].Trim();
                var posName = cols[1].Trim();
                var depCode = cols[2].Trim();

                var isActive = true;
                if (cols.Length >= 5 && bool.TryParse(cols[4].Trim(), out var parsed))
                    isActive = parsed;

                if (string.IsNullOrWhiteSpace(posName) || string.IsNullOrWhiteSpace(depCode))
                    continue;

                var department = await context.Departments
                    .FirstOrDefaultAsync(d => d.Code == depCode);

                if (department == null)
                    throw new KeyNotFoundException($"Department with code '{depCode}' not found for position '{posName}'");

                var existing = await context.Positions
                    .FirstOrDefaultAsync(p => p.Code == posCode);

                if (existing == null)
                {
                    context.Positions.Add(new Position
                    {
                        Id = Guid.NewGuid(),
                        Code = posCode,
                        Name = posName,
                        DepartmentId = department.Id,
                        IsActive = isActive
                    });
                }
                else
                {
                    existing.Name = posName;
                    existing.DepartmentId = department.Id;
                    existing.IsActive = isActive;
                }
            }

            await context.SaveChangesAsync();
        }
    }