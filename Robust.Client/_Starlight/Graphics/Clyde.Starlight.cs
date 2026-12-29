using System;
using System.Numerics;

// ReSharper disable once CheckNamespace
namespace Robust.Client.Graphics.Clyde;

internal sealed partial class Clyde
{
    internal float DrawGetPixelScale()
    {
        var size = _currentRenderTarget.Size;
        if (size.X <= 0 || size.Y <= 0)
            return 1f;

        var m = _currentMatrixModel * _currentMatrixView * _currentMatrixProj;
        var half = new Vector2(size.X, size.Y) / 2;
        var x = new Vector2(m.M11 * half.X, m.M12 * half.Y).Length();
        var y = new Vector2(m.M21 * half.X, m.M22 * half.Y).Length();
        var scale = MathF.Max(x, y);
        return float.IsFinite(scale) && scale > 0 ? scale : 1f;
    }
}
