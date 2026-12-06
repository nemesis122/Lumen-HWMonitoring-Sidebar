using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Lumen.Core;

namespace Lumen.App;

// 6.1.0: the drawings of the animated full-screen designs (recovered from the compiled build on 2026-12-03).
public sealed class ArtNeonSkyline : ArtMotion
{
	public ArtNeonSkyline()
		: base(Color.Parse("#FF4FA8"), 21, 0)
	{
		base.Tag = "graphic";
		base.IsHitTestVisible = false;
	}

	public override void Render(DrawingContext c)
	{
		double width = base.Bounds.Width;
		double height = base.Bounds.Height;
		if (width < 100.0 || height < 100.0)
		{
			return;
		}
		c.DrawRectangle(BlackDraw.V(Color.Parse("#140828"), Color.Parse("#03020A")), null, new Rect(0.0, 0.0, width, height));
		string[] array = new string[5] { "#3DB8FF", "#FF4FA8", "#C27CFF", "#3DFF9A", "#FFC233" };
		Random random = new Random(7);
		double num2;
		for (double num = 0.0; num < width; num += num2)
		{
			num2 = 60.0 + random.NextDouble() * 120.0;
			double num3 = height * (0.35 + random.NextDouble() * 0.45);
			Color c2 = Color.Parse(array[random.Next(array.Length)]);
			Rect rect = new Rect(num, height - num3, num2 - 6.0, num3);
			c.DrawRectangle(BlackDraw.V(Color.FromArgb(byte.MaxValue, 34, 24, 58), Color.FromArgb(byte.MaxValue, 16, 11, 30)), null, rect);
			double num4 = 0.75 + 0.25 * Math.Sin(Phase * 3.0 + num);
			c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(c2, 0.95 * num4)), 3.0), rect.TopLeft, rect.TopRight);
			c.DrawLine(new Pen(BlackDraw.B(BlackDraw.A(c2, 0.6 * num4)), 2.0), rect.TopLeft, rect.BottomLeft);
			c.DrawRectangle(BlackDraw.B(BlackDraw.A(c2, 0.12 * num4)), null, new Rect(rect.X, rect.Y - 10.0, rect.Width, 10.0));
			for (double num5 = rect.Y + 12.0; num5 < rect.Bottom - 8.0; num5 += 14.0)
			{
				for (double num6 = rect.X + 8.0; num6 < rect.Right - 8.0; num6 += 12.0)
				{
					if (Math.Sin(num6 * 12.9898 + num5 * 78.233 + Math.Floor(Phase * (0.3 + base.Activity)) * 3.1) > 0.55)
					{
						c.DrawRectangle(BlackDraw.B(Color.FromArgb(170, byte.MaxValue, 214, 140)), null, new Rect(num6, num5, 5.0, 6.0));
					}
				}
			}
		}
	}
}

public sealed class ArtCircuitBackdrop : ArtMotion
{
	private List<Point[]>? traces;

	private Size made;

	public ArtCircuitBackdrop()
		: base(Color.Parse("#C9A24A"), 13, 0)
	{
		base.Tag = "graphic";
		base.IsHitTestVisible = false;
	}

	public override void Render(DrawingContext c)
	{
		double width = base.Bounds.Width;
		double height = base.Bounds.Height;
		if (width < 100.0 || height < 100.0)
		{
			return;
		}
		c.DrawRectangle(BlackDraw.B(Color.Parse("#04110C")), null, new Rect(0.0, 0.0, width, height));
		if (traces == null || made != base.Bounds.Size)
		{
			made = base.Bounds.Size;
			traces = new List<Point[]>();
			Random random = new Random(3);
			for (int i = 0; i < 46; i++)
			{
				Point item = new Point(Math.Round(random.NextDouble() * width / 20.0) * 20.0, Math.Round(random.NextDouble() * height / 20.0) * 20.0);
				List<Point> list = new List<Point> { item };
				for (int j = 0; j < 4; j++)
				{
					double num = 40 + random.Next(8) * 20;
					item = ((j % 2 == 0) ? new Point(item.X + ((random.Next(2) == 0) ? (0.0 - num) : num), item.Y) : new Point(item.X, item.Y + ((random.Next(2) == 0) ? (0.0 - num) : num)));
					list.Add(item);
				}
				traces.Add(list.ToArray());
			}
		}
		Pen pen = new Pen(BlackDraw.B(Color.FromArgb(70, 201, 162, 74)), 2.0);
		for (int k = 0; k < traces.Count; k++)
		{
			Point[] array = traces[k];
			for (int l = 1; l < array.Length; l++)
			{
				c.DrawLine(pen, array[l - 1], array[l]);
			}
			c.DrawEllipse(BlackDraw.B(Color.FromArgb(120, 201, 162, 74)), null, array[^1], 3.5, 3.5);
			if (MotionClock.Running)
			{
				WirePulse.Draw(c, array, Color.Parse("#FFD84D"), Phase * 0.3, (double)k * 0.17, 0.25 + 0.5 * base.Activity);
			}
		}
	}
}

public sealed class ArtSynthwave : ArtMotion
{
	public ArtSynthwave()
		: base(Color.Parse("#FF4FD8"), 17, 0)
	{
		base.Tag = "graphic";
		base.IsHitTestVisible = false;
	}

	public override void Render(DrawingContext c)
	{
		double width = base.Bounds.Width;
		double height = base.Bounds.Height;
		if (width < 100.0 || height < 100.0)
		{
			return;
		}
		double num = height * 0.52;
		c.DrawRectangle(BlackDraw.V(Color.Parse("#1A0530"), Color.Parse("#4A0C58")), null, new Rect(0.0, 0.0, width, num));
		c.DrawRectangle(BlackDraw.B(Color.Parse("#07020E")), null, new Rect(0.0, num, width, height - num));
		double num2 = Math.Min(width, height) * 0.2;
		Point center = new Point(width / 2.0, num - num2 * 0.35);
		// 6.2: the sun and the grid shine through the cards: at half strength the white values on top of them stay readable
		// (at full strength "69 °C" stood white on yellow, 1.3 : 1).
		using (c.PushClip(new Rect(0.0, 0.0, width, num)))
		using (c.PushOpacity(0.5))
		{
			c.DrawEllipse(BlackDraw.V(Color.Parse("#FFD23A"), Color.Parse("#FF3FA8")), null, center, num2, num2);
			for (int i = 0; i < 6; i++)
			{
				double y = center.Y + num2 * (0.1 + (double)i * 0.16);
				c.DrawRectangle(BlackDraw.B(Color.Parse("#4A0C58")), null, new Rect(center.X - num2, y, num2 * 2.0, 3.0 + (double)i * 1.6));
			}
		}
		Pen pen = new Pen(BlackDraw.B(Color.FromArgb(110, byte.MaxValue, 79, 216)), 1.5);
		for (int j = -14; j <= 14; j++)
		{
			c.DrawLine(pen, new Point(width / 2.0 + (double)j * width * 0.02, num), new Point(width / 2.0 + (double)j * width * 0.16, height));
		}
		double num3 = Phase * 0.25 % 1.0;
		for (int k = 0; k < 14; k++)
		{
			double num4 = ((double)k + num3) / 14.0;
			double y2 = num + (height - num) * num4 * num4;
			c.DrawLine(pen, new Point(0.0, y2), new Point(width, y2));
		}
		c.DrawLine(new Pen(BlackDraw.B(Color.Parse("#FF4FD8")), 2.0), new Point(0.0, num), new Point(width, num));
	}
}

public sealed class ArtAquariumTank : ArtMotion
{
	private bool warn;

	public bool Warn
	{
		get
		{
			return warn;
		}
		set
		{
			if (warn != value)
			{
				warn = value;
				InvalidateVisual();
			}
		}
	}

	public ArtAquariumTank(Color colour, int seed = 0)
		: base(colour, seed)
	{
	}

	public override void Render(DrawingContext c)
	{
		double width = base.Bounds.Width;
		double height = base.Bounds.Height;
		if (width < 20.0 || height < 40.0)
		{
			return;
		}
		Color color = (warn ? ArtEdisonBulb.WarnColour : base.Color);
		Rect rect = new Rect(1.0, 1.0, width - 2.0, height - 2.0);
		c.DrawRectangle(BlackDraw.B(Color.Parse("#0A1A24")), new Pen(BlackDraw.B(Color.FromArgb(110, 154, 216, byte.MaxValue)), 2.0), rect, 8.0, 8.0);
		double num = rect.Bottom - (rect.Height - 6.0) * base.Level;
		using (c.PushClip(new RoundedRect(rect.Deflate(2.0), 7.0)))
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(new Point(0.0, rect.Bottom), isFilled: true);
				for (int i = 0; i <= 24; i++)
				{
					streamGeometryContext.LineTo(new Point(width * (double)i / 24.0, num + Math.Sin(Phase * 1.4 + (double)i * 0.7) * Math.Min(5.0, height * 0.015)));
				}
				streamGeometryContext.LineTo(new Point(width, rect.Bottom));
				streamGeometryContext.EndFigure(isClosed: true);
			}
			c.DrawGeometry(BlackDraw.V(BlackDraw.A(color, 0.85), BlackDraw.A(Palette.Mix(color, Colors.Black, 0.45), 0.9)), null, streamGeometry);
			for (int j = 0; j < 2; j++)
			{
				double num2 = width * (0.22 + (double)j * 0.55);
				double num3 = Math.Sin(Phase * 0.8 + (double)j) * width * 0.04;
				c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(150, 46, 160, 90)), Math.Max(2.0, width * 0.03))
				{
					LineCap = PenLineCap.Round
				}, new Point(num2, rect.Bottom), new Point(num2 + num3, rect.Bottom - height * 0.22));
			}
			Bubble[] bubbles = Bubbles;
			foreach (Bubble bubble in bubbles)
			{
				c.DrawEllipse(null, new Pen(BlackDraw.B(Color.FromArgb(140, byte.MaxValue, byte.MaxValue, byte.MaxValue))), new Point(width * bubble.X, rect.Bottom - (rect.Bottom - num) * bubble.Y), bubble.Radius, bubble.Radius);
			}
		}
	}
}

public sealed class ArtCrystal : ArtMotion
{
	private bool warn;

	public bool Warn
	{
		get
		{
			return warn;
		}
		set
		{
			if (warn != value)
			{
				warn = value;
				InvalidateVisual();
			}
		}
	}

	public ArtCrystal(Color colour, int seed = 0)
		: base(colour, seed, 0)
	{
	}

	public override void Render(DrawingContext c)
	{
		double width = base.Bounds.Width;
		double height = base.Bounds.Height;
		if (width < 16.0 || height < 40.0)
		{
			return;
		}
		Color color = (warn ? ArtEdisonBulb.WarnColour : base.Color);
		double num = height * (0.25 + 0.75 * base.Level);
		double num2 = height - num;
		double num3 = Math.Min(width * 0.5, num * 0.25);
		Geometry geometry = Iso.Poly(new Point(width / 2.0, num2), new Point(width - 2.0, num2 + num3), new Point(width - 2.0, height), new Point(2.0, height), new Point(2.0, num2 + num3));
		c.DrawGeometry(BlackDraw.H(BlackDraw.A(color, 0.55), BlackDraw.A(Palette.Mix(color, Colors.White, 0.25), 0.95)), new Pen(BlackDraw.B(Palette.Mix(color, Colors.White, 0.4)), 1.2), geometry);
		c.DrawLine(new Pen(BlackDraw.B(Color.FromArgb(90, byte.MaxValue, byte.MaxValue, byte.MaxValue))), new Point(width / 2.0, num2), new Point(width / 2.0, height));
		double num4 = (Phase * 0.15 % 1.3 + 1.3) % 1.3;
		if (num4 < 1.0)
		{
			using (c.PushGeometryClip(geometry))
			{
				c.DrawRectangle(BlackDraw.V(Color.FromArgb(0, byte.MaxValue, byte.MaxValue, byte.MaxValue), Color.FromArgb(70, byte.MaxValue, byte.MaxValue, byte.MaxValue)), null, new Rect(0.0, height - num * num4 - 30.0, width, 30.0));
			}
		}
		double num5 = 0.5 + 0.5 * Math.Sin(Phase * 2.3);
		Pen pen = new Pen(BlackDraw.B(Color.FromArgb((byte)(120.0 + 130.0 * num5), byte.MaxValue, byte.MaxValue, byte.MaxValue)), 1.5);
		double num6 = 6.0 + 4.0 * num5;
		c.DrawLine(pen, new Point(width / 2.0 - num6, num2), new Point(width / 2.0 + num6, num2));
		c.DrawLine(pen, new Point(width / 2.0, num2 - num6), new Point(width / 2.0, num2 + num6));
	}
}

