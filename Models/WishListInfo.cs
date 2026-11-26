namespace PCBuffet.Models
{
    public class WishListInfo
    {
        public List<double> itemPrices = new List<double>();
        public List<string> itemNames = new List<string>();
        public List<string> itemBrands = new List<string>();
        public int itemCount;

        public WishListInfo(double price, string name, string brand) 
        {
            itemPrices.Add(price);
            itemNames.Add(name);
            itemBrands.Add(brand);
            itemCount = Count();
        }

        public WishListInfo()
        {
            itemCount = 0;
        }

        public int Count()
        {
            int totalcount = 0;

            if (totalcount > 0)
            {
                if (itemNames != null)
                {
                    for (int i = 0; i < itemNames.Count(); i++)
                    {
                        totalcount++;
                    }
                }                      
            }
            
            return totalcount;
        }
    }
}
