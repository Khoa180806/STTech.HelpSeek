using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace STTech.HelpSeek.EntityFrameworkCore;

public static class HelpSeekDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<HelpSeekDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<HelpSeekDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
