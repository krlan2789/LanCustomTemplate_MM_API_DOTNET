using Microsoft.AspNetCore.Mvc;

namespace Shared.Attributes;

[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
public class CommaSeparatedBinderAttribute : ModelBinderAttribute
{
    public CommaSeparatedBinderAttribute() : base(typeof(CommaSeparatedArrayBinder)) { }
}