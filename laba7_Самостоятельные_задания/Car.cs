namespace laba7_Самостоятельные_задания
{
    internal class Car
    {
        public string Model;
        public int Speed;
        public int MaxSpeed;
        public Car(string model, int maxSpeed)
        {
            this.Model = model;
            this.MaxSpeed = maxSpeed;
            this.Speed = 0;
        }
        public void Accelerate(int delta)
        {
            if (delta > 0)
            {
                this.Speed += delta;
                if (this.Speed > this.MaxSpeed)
                {
                    this.Speed = this.MaxSpeed;
                }
            }
        }
        public void Brake()
        {
            this.Speed = 0;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Модель: {this.Model}, Текущая скорость: {this.Speed} км/ч");
        }
    }
}
