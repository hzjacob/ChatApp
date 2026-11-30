using Markdig;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using Microsoft.AspNetCore.Components;

namespace ChatApp.Services;

// Renders chat messages as Markdown (Hermes answers in Markdown) without letting
// anyone inject HTML, scripts or javascript: links into other people's browsers.
public static class MessageMarkdown
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .DisableHtml()                        // raw <script>, <img onerror=...> etc. show up as plain text
        .UseEmphasisExtras()
        .UsePipeTables()
        .UseTaskLists()
        .UseAutoLinks()
        .UseSoftlineBreakAsHardlineBreak()    // a single Enter is a new line, like in any chat
        .Build();

    public static MarkupString ToHtml(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return new MarkupString(string.Empty);

        var doc = Markdown.Parse(text, Pipeline);

        foreach (var link in doc.Descendants<LinkInline>())
        {
            if (!IsSafeUrl(link.Url))
                link.Url = "#";

            // Don't let a message load remote images (tracking pixels etc.); show them as links instead.
            link.IsImage = false;
            OpenInNewTab(link);
        }

        foreach (var autoLink in doc.Descendants<AutolinkInline>())
        {
            if (!IsSafeUrl(autoLink.Url))
                autoLink.Url = "#";
            OpenInNewTab(autoLink);
        }

        using var writer = new StringWriter();
        var renderer = new HtmlRenderer(writer);
        Pipeline.Setup(renderer);
        renderer.Render(doc);
        writer.Flush();

        return new MarkupString(writer.ToString());
    }

    // Only real web and mail links; blocks javascript:, data:, file: and relative paths.
    private static bool IsSafeUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri)
        && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeMailto);

    // Clicking a link must not navigate away from the chat.
    private static void OpenInNewTab(MarkdownObject link)
    {
        var attributes = link.GetAttributes();
        attributes.AddPropertyIfNotExist("target", "_blank");
        attributes.AddPropertyIfNotExist("rel", "noopener noreferrer");
    }
}
