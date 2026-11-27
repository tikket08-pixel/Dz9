using System;

interface IFigure
{
    void MoveX(double dx);
    void MoveY(double dy);
    void ChangeColor(string newColor);
    bool IsVisible();
    void Show();
}

abstract class Figure : IFigure
{
    protected string color;
    protected bool visible;

    public Figure(string color, bool visible)
    {
        this.color = color;
        this.visible = visible;
    }

    public void ChangeColor(string newColor)
    {
        color = newColor;
    }

    public bool IsVisible()
    {
        return visible;
    }

    public abstract void MoveX(double dx);
    public abstract void MoveY(double dy);

    public virtual void Show()
    {
        Console.WriteLine("Цвет: " + color);
        Console.WriteLine("Видимость: " + (visible ? "видимая" : "невидимая"));
    }
}

class Point : Figure
{
    protected double x;
    protected double y;

    public Point(string color, bool visible, double x, double y) : base(color, visible)
    {
        this.x = x;
        this.y = y;
    }

    public override void MoveX(double dx)
    {
        x += dx;
    }

    public override void MoveY(double dy)
    {
        y += dy;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine("X: " + x);
        Console.WriteLine("Y: " + y);
    }
}

class Circle : Point
{
    private double radius;

    public Circle(string color, bool visible, double x, double y, double radius) : base(color, visible, x, y)
    {
        this.radius = radius;
    }

    public double Area()
    {
        return Math.PI * radius * radius;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine("Радиус: " + radius);
        Console.WriteLine("Площадь: " + Area());
    }
}

class Rectangle : Point
{
    private double width;
    private double height;

    public Rectangle(string color, bool visible, double x, double y, double width, double height) : base(color, visible, x, y)
    {
        this.width = width;
        this.height = height;
    }

    public double Area()
    {
        return width * height;
    }

    public override void Show()
    {
        base.Show();
        Console.WriteLine("Ширина: " + width);
        Console.WriteLine("Высота: " + height);
        Console.WriteLine("Площадь: " + Area());
    }
}

class Program
{
    static void Main()
    {
        Point p = new Point("красный", true, 1, 2);
        Console.WriteLine("=== Точка ===");
        p.Show();
        p.MoveX(3);
        p.MoveY(4);
        p.ChangeColor("синий");
        Console.WriteLine("--- После изменений ---");
        p.Show();

        Console.WriteLine();
        Console.WriteLine("=== Окружность ===");
        Circle c = new Circle("зелёный", true, 0, 0, 5);
        c.Show();
        c.MoveX(1);
        c.MoveY(2);
        c.ChangeColor("жёлтый");
        Console.WriteLine("--- После изменений ---");
        c.Show();

        Console.WriteLine();
        Console.WriteLine("=== Прямоугольник ===");
        Rectangle r = new Rectangle("жёлтый", false, 2, 3, 4, 5);
        r.Show();
        r.MoveX(2);
        r.MoveY(3);
        r.ChangeColor("зелёный");
        Console.WriteLine("--- После изменений ---");
        r.Show();
    }
}