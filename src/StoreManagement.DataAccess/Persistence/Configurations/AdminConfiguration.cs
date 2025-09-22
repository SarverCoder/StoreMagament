using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreManagement.Domain.Entities;
using StoreManagement.Domain.Enums;
using System.Security.Cryptography;
using System.Text;

namespace StoreManagement.DataAccess.Persistence.Configurations;

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.HasData(GetSeedUser());
    }

    private static string Encrypt(string password, string salt)
    {
        using var algorithm = new Rfc2898DeriveBytes(
            password: password,
            salt: Encoding.UTF8.GetBytes(salt),
            iterations: 10000,
            hashAlgorithm: HashAlgorithmName.SHA256);

        return Convert.ToBase64String(algorithm.GetBytes(32));
    }

    private static Admin GetSeedUser()
    {
        const string seedSalt = "9f7d6dc5-34b4-4b66-a65e-0dc2fc17c0db";
        const string seedPassword = "Admin@123";

        return new Admin
        {
            Id = -1,
            FullName = "Adminjon Adminov",
            UserName = "Admin123",
            PhoneNumber = "+999999999",
            AdminRole = AdminRole.SuperAdmin,
            PasswordSalt = seedSalt,
            PasswordHash = Encrypt(seedPassword, seedSalt),
            CreateAt = DateTime.MinValue
        };


    }
}