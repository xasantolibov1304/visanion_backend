namespace Visanion.Modules.Interviews.Application.Interviews.Prompts;

using System.Text;
using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed class ConsulReplyText
{
    private readonly StringBuilder _raw = new();
    private int _released;

    public bool IsClosing => ConsulMarkers.IsClosing(_raw.ToString());

    public ConductViolation? Violation => ConsulMarkers.FindViolation(_raw.ToString());

    public string Text => Visible().Trim();

    public string Append(string delta)
    {
        _raw.Append(delta);

        var visible = Visible();
        var releasable = visible.Length - ConsulMarkers.PartialMarkerLength(_raw.ToString());

        return Release(visible, releasable);
    }

    public string Flush()
    {
        var visible = Visible();

        return Release(visible, visible.Length);
    }

    private string Release(string visible, int upTo)
    {
        if (upTo <= _released)
        {
            return string.Empty;
        }

        var text = visible[_released..upTo];
        _released = upTo;

        return text;
    }

    private string Visible() => ConsulMarkers.Strip(_raw.ToString());
}
