// Copyright (c) MASA Stack All rights reserved.
// Licensed under the Apache License. See LICENSE.txt in the project root for license information.

namespace Masa.Alert.EntityFrameworkCore;

public class AlertSqlServerDbContextFactory : IDesignTimeDbContextFactory<AlertDbContext>
{
    const string ConnectionStringKey = "MasaAlertSqlServerStaging";

    public AlertDbContext CreateDbContext(string[] args)
    {
        AlertDbContext.RegisterAssembly(typeof(AlertSqlServerDbContextFactory).Assembly);
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets(typeof(AlertSqlServerDbContextFactory).Assembly, optional: true)
            .Build();

        var connectionString = configuration[ConnectionStringKey];
        var optionsBuilder = new MasaDbContextOptionsBuilder<AlertDbContext>();
        optionsBuilder.UseSqlServer(connectionString, b => b.MigrationsAssembly("Masa.Alert.EntityFrameworkCore.SqlServer"));

        return new AlertDbContext(optionsBuilder.MasaOptions);
    }
}
