namespace PCBuffet.Models
{
    public class CartInfo
    {
        public List<double> Costs = new List<double>();
        public List<string> Names = new List<string>();
        public List<string> Brands = new List<string>();
        public int NumbersOfParts;
        public double TotalCost;

        public CartInfo(double cost, string name, string brand) 
        {
            Costs.Add(cost);
            Names.Add(name);
            Brands.Add(brand);
            TotalCost = Total();
            NumbersOfParts = AmountOfParts();
        }

        public CartInfo() 
        {
            TotalCost = 0;
            NumbersOfParts = 0;
        }

        public int AmountOfParts()
        {
            int NumParts = 0;

            if (NumParts > 0)
            {
                if (Names != null)
                {
                    for (int i = 0; i < Names.Count(); i++)
                    {
                        NumParts++;
                    }
                }
            }
            
            return NumParts;
        }

        public double Total()
        {
            double TCost = 0;

            for (int i = 0; i < Costs.Count; i++)
            {
                TCost += Costs[i];
            }

            return TCost;
        }
    }
}
