namespace Losowanie
{
    public class DiceThrow
    {
        public int Id { get; set; }
        public List<int> Pips { get; set; }
        public int Sum { get; set; }

        public DiceThrow(int id, List<int> pips)
        {
            Id = id;
            Pips = pips;
            Sum = Pips
                .GroupBy(x => x)
                .Where(g => g.Count() > 1)
                .Sum(g => g.Key * g.Count());
        }
    }
}
