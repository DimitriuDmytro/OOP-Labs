namespace ConsoleApp2
{
    public class BlackBoxInt
    {
        private int innerValue;

        private BlackBoxInt()
        {
            innerValue = 0;
        }

        private void Add(int amount) => innerValue += amount;
        private void Subtract(int amount) => innerValue -= amount;
        private void Multiply(int amount) => innerValue *= amount;
        private void Divide(int amount) => innerValue /= amount;
        private void LeftShift(int positions) => innerValue <<= positions;
        private void RightShift(int positions) => innerValue >>= positions;
    }
}
