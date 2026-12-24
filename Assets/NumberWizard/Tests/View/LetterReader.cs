using System.Collections.Generic;
using System.Linq;
using Kit;
using UnityEngine;

/// <summary>One letter as the painter drew it, in field units.</summary>
public readonly struct Letter
{
    public readonly Font Font;
    public readonly Rect Box;
    /// <summary>The size of the font it is written in.</summary>
    public readonly float Size;

    public Letter(Font font, Rect box, float size)
    {
        Font = font;
        Box = box;
        Size = size;
    }
}

/// <summary>Finds the letters in what a painter has drawn, by the part of a font's texture that is on each quad.</summary>
public sealed class LetterReader
{
    private readonly Painter painter;
    private readonly Font[] fonts;

    public LetterReader(Painter painter, params Font[] fonts)
    {
        this.painter = painter;
        this.fonts = fonts;
        // A painter counts its fonts in the order it first writes in them. Its shapes are 0.
        painter.Paint(View.Fit(100f, 100f, 100f, 100f), () =>
        {
            foreach (var font in fonts) painter.Text(font, "1", 50f, 50f, 20f, DialInk.Light);
        });
    }

    public IReadOnlyList<Letter> Read()
    {
        var shapes = painter.Shapes;
        var letters = new List<Letter>();
        foreach (var batch in shapes.Batches.Where(batch => batch.Material > 0))
        {
            var font = fonts[batch.Material - 1];
            var glyphs = font.characterInfo.Where(glyph => glyph.index != ' ' && glyph.glyphHeight > 0)
                .GroupBy(glyph => Key(glyph.uvTopLeft, glyph.uvBottomRight)).ToDictionary(same => same.Key, same => same.First());
            for (var i = batch.Start; i < batch.Start + batch.Count; i += 6)
            {
                // The first and the last corner of the first triangle are across from each other.
                Vertex a = shapes.Vertices[shapes.Triangles[i]], c = shapes.Vertices[shapes.Triangles[i + 2]];
                if (a.Ink.A == 0 || !glyphs.TryGetValue(Key(new Vector2(a.U, a.V), new Vector2(c.U, c.V)), out var glyph)) continue;
                var box = Rect.MinMaxRect(a.X, a.Y, c.X, c.Y);
                letters.Add(new Letter(font, box, box.height / glyph.glyphHeight * glyph.size));
            }
        }
        return letters;
    }

    private static (int, int, int, int) Key(Vector2 from, Vector2 to) => (Round(from.x), Round(from.y), Round(to.x), Round(to.y));

    private static int Round(float share) => Mathf.RoundToInt(share * 16384f);
}
