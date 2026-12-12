namespace EliteGalactic.Models
{
    public abstract class GameObject
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }

        public GameObject(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        public virtual void Update(float deltaTime)
        {
        }

        public bool Intersects(GameObject other)
        {
            return X < other.X + other.Width
                && X + Width > other.X
                && Y < other.Y + other.Height
                && Y + Height > other.Y;
        }
    }
}
