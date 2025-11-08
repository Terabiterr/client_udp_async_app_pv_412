using client_udp_async_app.Models;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace client_udp_async_app
{
    public partial class ChatDB : DbContext
    {
        public ChatDB()
            : base("name=ChatDB1")
        {
        }


        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

        }
        public DbSet<History> Histories { get; set; }
    }
}
