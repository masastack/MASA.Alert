// Copyright (c) MASA Stack All rights reserved.
// Licensed under the Apache License. See LICENSE.txt in the project root for license information.

namespace Masa.Alert.EntityFrameworkCore;

public class AlertPostgreSqlDbContextFactory : IDesignTimeDbContextFactory<AlertDbContext>
{
    const string ConnectionStringKey = "MasaAlertPgsqlStaging";

    public AlertDbContext CreateDbContext(string[] args)
    {
        AlertDbContext.RegisterAssembly(typeof(AlertPostgreSqlDbContextFactory).Assembly);
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(typeof(AlertPostgreSqlDbContextFactory).Assembly, optional: true)
            .Build();

        var connectionString = configuration[ConnectionStringKey];
        var optionsBuilder = new MasaDbContextOptionsBuilder<AlertDbContext>();
        optionsBuilder.UseNpgsql(connectionString, b => b.MigrationsAssembly("Masa.Alert.EntityFrameworkCore.PostgreSql"));

        return new AlertDbContext(optionsBuilder.MasaOptions);
    }
}
