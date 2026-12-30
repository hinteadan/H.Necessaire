using H.Necessaire.Runtime.UI.Razor.Controls;
using Microsoft.AspNetCore.Components;

namespace H.Necessaire.Runtime.UI.Razor
{
    public static class RazorXtnx
    {
        public static RenderFragment Render(this string value) => value.MorphIfNotEmpty(x => (RenderFragment)(x => x.AddContent(0, value)));

        public static string ToDefaultString(this HProgressIndicator.ProgressInfo value)
            => $"{(value?.ProgressPercent.ToString("0.0").MorphIfNotEmpty(p => $"{p} %")).IfEmpty("0.0 %")} since {TimeSpan.FromTicks((long)(value?.ProgressValue ?? 0)).PrintTimeSpan()} ago";
    }
}
