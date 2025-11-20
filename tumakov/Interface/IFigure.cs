namespace tumakov
{
    public interface IFigure
    {
        void MoveHorizontal(int distance);
        void MoveVertical(int distance);
        void ChangeColor(string newColor);
        bool IsVisible();
        void Display();
    }
}
