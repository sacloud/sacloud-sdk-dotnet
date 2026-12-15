using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Sacloud.Sdk.CloudHSM.Models;

namespace Sacloud.Sdk.CloudHSM.Tests.Models;

public class ModelValidationTests
{
    [Fact]
    public void ResponseOnlyModels_DoNotHaveInputValidationAttributes()
    {
        var assembly = typeof(CloudHSMRequest).Assembly;
        var modelNamespace = typeof(CloudHSMRequest).Namespace;
        var requestModels = new HashSet<Type>();
        var pending = new Queue<Type>(assembly.GetTypes()
            .Where(t => typeof(Microsoft.Kiota.Abstractions.BaseRequestBuilder).IsAssignableFrom(t))
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .SelectMany(m => m.GetParameters())
            .Where(p => p.Name == "body" && p.ParameterType.Namespace == modelNamespace)
            .Select(p => p.ParameterType));

        while (pending.TryDequeue(out var model))
        {
            if (!requestModels.Add(model))
                continue;

            foreach (var property in model.GetProperties().Where(p => p.SetMethod?.IsPublic == true))
            {
                var propertyType = property.PropertyType;
                if (propertyType.Namespace == modelNamespace)
                    pending.Enqueue(propertyType);
                foreach (var argument in propertyType.GetGenericArguments().Where(t => t.Namespace == modelNamespace))
                    pending.Enqueue(argument);
            }
        }

        Assert.Contains(typeof(CreateCloudHSMRequest), requestModels);
        Assert.DoesNotContain(typeof(CloudHSMInitialData), requestModels);
        foreach (var model in assembly.GetTypes().Where(t => t.IsClass && t.Namespace == modelNamespace && !requestModels.Contains(t)))
        {
            foreach (var property in model.GetProperties())
            {
                Assert.Empty(property.GetCustomAttributes<ValidationAttribute>());
                Assert.Null(property.GetCustomAttribute<DisplayAttribute>());
            }
        }

        foreach (var model in requestModels.Where(t => t.IsClass))
            Assert.Contains(model.GetProperties(), p => p.GetCustomAttributes<ValidationAttribute>().Any());
    }

    [Fact]
    public void ReadOnlyProperties_DoNotHaveValidationAttributes()
    {
        var models = typeof(CloudHSMRequest).Assembly.GetTypes().Where(t => t.Namespace == typeof(CloudHSMRequest).Namespace);
        foreach (var property in models.SelectMany(t => t.GetProperties()).Where(p => p.SetMethod?.IsPrivate == true))
            Assert.Empty(property.GetCustomAttributes<ValidationAttribute>());
    }
}
