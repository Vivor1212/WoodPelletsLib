namespace WoodPelletsLib
{
    public class WoodPellet
    {
        private int _Id;
        private string _Brand;
        private int _Price;
        private int _Quality; 

        public int Id { get; set; }
        public string Brand
        {
            get
            {
                return _Brand;
            }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Brand name cannot be null or empty.");
                if (value.Length < 2)
                    throw new ArgumentOutOfRangeException("Brand name must be at least 2 characters long.");
                _Brand = value;
            }
        }
        public int Price
        {
            get
            {
                return _Price;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("Price cannot be negative.");
                _Price = value;
            }
        }
        public int Quality
        {
            get
            {
                return _Quality;
            }
            set
            {
                if (value < 1 || value > 5)
                    throw new ArgumentOutOfRangeException("Quality must be between 1 and 5.");
                _Quality = value;
            }
        }

        public override string ToString()
        {
            return $"Id: {Id}, Brand: {Brand}, Price: {Price}, Quality: {Quality}";
        }

    }
}
