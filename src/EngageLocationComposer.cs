using Umbraco.Engage.Infrastructure.Analytics.Processing.Extractors;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Extensions;
#if NET11_0_OR_GREATER
using EngageComposer = Umbraco.Engage.Infrastructure.UmbracoEngageInfrastructureComposer;
#else
using EngageComposer = Umbraco.Engage.Common.Composing.UmbracoEngageApplicationComposer;
#endif

namespace Umbraco.Community.Engage.LocationHeaders
{
    [ComposeAfter(typeof(EngageComposer))]
    public class EngageLocationComposer : IComposer
    {
        public void Compose(IUmbracoBuilder builder)
        {
            builder.Services.AddUnique<IRawPageviewLocationExtractor, HttpHeaderLocationExtractor>();
        }
    }
}
