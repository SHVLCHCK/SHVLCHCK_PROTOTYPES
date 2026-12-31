// 261227_code
// 261227_documentation
using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Voices;

namespace Shvlchck.Games.Voices;

/// <summary>Draws the buttons, the face of the speaker and the words.</summary>
/// <param name="plainSquare">One white pixel, which becomes every rectangle.</param>
/// <param name="font">The font of the texts.</param>
internal sealed class DeskPainter(SpriteSheet plainSquare, Font font)
{
    /// <summary>The parts of the face, as shares of its size.</summary>
    private const float EyeSize = 0.12f;

    private const float EyeX = 0.2f;
    private const float EyeY = 0.15f;
    private const float MouthWidth = 0.42f;
    private const float MouthY = -0.2f;
    private const float ClosedMouth = 0.04f;
    private const float OpenMouth = 0.34f;

    public void DrawButtons(Frame frame, LookFile look, DeskLayout layout, DeskButton chosen)
    {
        foreach (DeskHeading heading in layout.Headings)
        {
            frame.Draw(new Text(font, heading.Text())
            {
                LineHeight = look.Buttons.TextHeight,
                Position = new Vector3(heading.Left, heading.Middle + (look.Buttons.TextHeight / 2f), 0f),
                Color = look.Buttons.HeadingColor,
            });
        }

        foreach (DeskButton button in layout.Buttons)
        {
            DrawButton(frame, look.Buttons, button, isChosen: button == chosen);
        }
    }

    public void DrawSpeaker(Frame frame, LookFile look, ListeningDesk desk)
    {
        FaceLook face = look.Face;
        SpeechPlayer speech = desk.Speech;
        Vector2 middle = new(face.X, face.Y);
        Vector2 eye = new(EyeX * face.Size, EyeY * face.Size);
        float mouthHeight = ClosedMouth + ((OpenMouth - ClosedMouth) * speech.MouthOpenness);

        DrawRectangle(frame, middle, new Vector2(face.Size), desk.Speaker.Color);
        DrawRectangle(frame, middle + eye, new Vector2(EyeSize * face.Size), face.DarkColor);
        DrawRectangle(frame, middle + (eye * new Vector2(-1f, 1f)), new Vector2(EyeSize * face.Size), face.DarkColor);
        DrawRectangle(
            frame, middle + new Vector2(0f, MouthY * face.Size), new Vector2(MouthWidth, mouthHeight) * face.Size, face.DarkColor);
        DrawText(frame, look.Words, desk.Text[..Math.Min(speech.CharactersBegun, desk.Text.Length)]);
    }

    public void DrawMistake(Frame frame, LookFile look, string mistake)
    {
        TextLook text = look.Mistake;
        float height = new Text(font, mistake) { LineHeight = text.LineHeight, WrapWidth = text.Width }.Measure().Y;
        DrawRectangle(
            frame, new Vector2(text.Left + (text.Width / 2f), text.Top - (height / 2f)), new Vector2(text.Width, height), look.Background);
        DrawText(frame, text, mistake);
    }

    private void DrawText(Frame frame, TextLook look, string text)
    {
        if (text.Length == 0)
        {
            return;
        }

        frame.Draw(new Text(font, text)
        {
            LineHeight = look.LineHeight,
            WrapWidth = look.Width,
            Position = new Vector3(look.Left, look.Top, 0f),
            Color = look.Color,
        });
    }

    private void DrawButton(Frame frame, ButtonLook look, DeskButton button, bool isChosen)
    {
        if (isChosen)
        {
            DrawRectangle(frame, button.Center, button.Size + new Vector2(2f * look.FrameWidth), look.FrameColor);
        }

        DrawRectangle(frame, button.Center, button.Size, button.IsOn() ? look.OnColor : look.Color);
        Text text = new(font, button.Text)
        {
            LineHeight = look.TextHeight,
            WrapWidth = button.Size.X - (2f * look.TextMargin),
            Color = look.TextColor,
        };
        float left = button.Center.X - (button.Size.X / 2f) + look.TextMargin;
        frame.Draw(text with { Position = new Vector3(left, button.Center.Y + (text.Measure().Y / 2f), 0f) });
    }

    private void DrawRectangle(Frame frame, Vector2 center, Vector2 size, Color color)
    {
        frame.Draw(new Sprite(plainSquare)
        {
            Position = new Vector3(center, 0f),
            Size = size,
            Tint = color,
        });
    }
}
