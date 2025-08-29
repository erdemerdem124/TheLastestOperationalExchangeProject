namespace Finrix.Common.Definitions.Finance
{
    public class Ticker
    {
        //public long Id { get; set; }
        public Pair? Pair { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Open { get; set; }
        public decimal Last { get; set; }
        public decimal Bid { get; set; }
        public decimal Ask { get; set; }
        public decimal Volume { get; set; }
        public double Timestamp { get; set; }

        public override string ToString()
        {
            return "Pair: " + Pair!.RawName + "\n" + "Last: " + Last + "\n" + "High: " + High + "\n" +
                   "Low: " + Low + "\n" + "Volume: " + Volume + "\n" +
                   "Bid: " + Bid + "\n" + "Ask: " + Ask + "\n" +
                   "Open: " + Open + "\n" + "Timestamp: " + Timestamp;
        }
    }
}
