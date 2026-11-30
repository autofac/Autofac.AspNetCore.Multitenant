// Copyright (c) Autofac Project. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Autofac.Integration.AspNetCore.Multitenant.Specification.Test;

public class RequestServicesRegistrationTests
{
    [Fact]
    public void AddAutofacMultitenantRequestServices_AddsHttpContextAccessor()
    {
        var services = new ServiceCollection();

        services.AddAutofacMultitenantRequestServices();

        var serviceProvider = services.BuildServiceProvider();
        var accessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();

        Assert.NotNull(accessor);
    }
}
