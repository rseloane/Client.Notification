using Client.Library.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Client.Library.Repository.Configurations
{
    public class UserConfiguration
    {
        public void Configuration(EntityTypeBuilder<Users> builder)
        {
            builder.HasKey(p => p.Id);
            builder.HasIndex(c => c.ClientName).IsUnique();
            builder.Property(c => c.ClientName).IsRequired();
            builder.Property(c=>c.location).IsRequired();
            builder.Property(c => c.RegisteredOn).IsRequired();
        }
    }
}
