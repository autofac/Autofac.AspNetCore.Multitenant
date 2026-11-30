// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Autofac.Integration.AspNetCore.Multitenant.Specification.Test;

public class RequestServicesRegistrationTests
{
    [Fact]
    public void AddAutofacMultitenantRequestServicesMakesHttpContextAccessorAvailable()
    {
        var services = new ServiceCollection();

        services.AddAutofacMultitenantRequestServices();

        var serviceProvider = services.BuildServiceProvider();
        var accessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();

        Assert.NotNull(accessor);
    }

    [Fact]
    public void UseAutofacMultitenantRequestServicesMakesHttpContextAccessorAvailable()
    {
        var webHostBuilder = Substitute.For<IWebHostBuilder>();

        var services = new ServiceCollection();
        webHostBuilder.ConfigureServices(Arg.Do<Action<IServiceCollection>>(s => s(services)));
        webHostBuilder.UseAutofacMultitenantRequestServices();

        var serviceProvider = services.BuildServiceProvider();
        var accessor = serviceProvider.GetService<IHttpContextAccessor>();

        Assert.NotNull(accessor);
    }
}
