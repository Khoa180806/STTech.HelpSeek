using Abp.Zero.EntityFrameworkCore;
using STTech.HelpSeek.Authorization.Roles;
using STTech.HelpSeek.Authorization.Users;
using STTech.HelpSeek.MultiTenancy;
using STTech.HelpSeek.SupportTickets;
using Microsoft.EntityFrameworkCore;

namespace STTech.HelpSeek.EntityFrameworkCore;

public class HelpSeekDbContext : AbpZeroDbContext<Tenant, Role, User, HelpSeekDbContext>
{
    /* Define a DbSet for each entity of the application */
    public DbSet<SupportTicket> SupportTickets { get; set; }

    public HelpSeekDbContext(DbContextOptions<HelpSeekDbContext> options)
        : base(options)
    {
    }
}
