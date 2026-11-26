using Microsoft.EntityFrameworkCore;

namespace PCBuffet.Models
{
    public class PartsContext: DbContext
    {
        public PartsContext(DbContextOptions<PartsContext> options) : base(options) 
        {

        }

        public DbSet<Parts> Parts { get; set; }

        //the labels that will be used for the id are as followed
        //10 for Case
        //20 for CPU
        //30 for GPU
        //40 for MotherBoard
        //50 for CPU_Cooler
        //60 for Power_Supply
        //70 for Ram
        //80 for Storage
        //90 for OS
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Parts>().HasData(
                //Adding all of the parts that will be displayed to the user
                new Parts
                {
                    //PartsID, PartGroup, PartName, PartBrand, PartAmount, ImgName, IsInCart, IsInWishList
                    PartsID = 101,
                    PartGroup = "Case",
                    PartName = "Prime AP304 ARGB Tempered Glass ATX Mid-Tower Computer Case",
                    PartBrand = "ASUS",
                    PartAmount = 120,
                    ImgName = "~/image/Case/Case_ASUS_Prime AP304 ARGB Tempered Glass ATX Mid-Tower Computer Case_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 134.99
                },
                new Parts
                {
                    PartsID = 102,
                    PartGroup = "Case",
                    PartName = "MA-01 Tempered Glass ATX Mini Mid-Tower Case",
                    PartBrand = "CyberpowerPC",
                    PartAmount = 150,
                    ImgName = "~/image/Case/Case_CyberpowerPC_MA-01 Tempered Glass ATX Mini Mid-Tower Case_White.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 149.99
                },
                new Parts
                {
                    PartsID = 103,
                    PartGroup = "Case",
                    PartName = "O11 DYNAMIC MINI V2 Flow Tempered Glass ATX Mid-Tower Computer Case",
                    PartBrand = "Lain Li",
                    PartAmount = 109,
                    ImgName = "~/image/Case/Case_LianLI_O11 DYNAMIC MINI V2 Flow Tempered Glass ATX Mid-Tower Computer Case_black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 99.99
                },
                new Parts
                {
                    PartsID = 104,
                    PartGroup = "Case",
                    PartName = "O11 DYNAMIC MINI V2 Flow Tempered Glass ATX Mid-Tower Computer Case",
                    PartBrand = "Lain Li",
                    PartAmount = 100,
                    ImgName = "~/image/Case/Case_LianLI_O11 DYNAMIC MINI V2 Flow Tempered Glass ATX Mid-Tower Computer Case_White.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 99.99
                },
                new Parts
                {
                    PartsID = 105,
                    PartGroup = "Case",
                    PartName = "O11 Vision Compact Tempered Glass ATX Mid-Tower Computer Case",
                    PartBrand = "Lain Li",
                    PartAmount = 133,
                    ImgName = "~/image/Case/Case_LianLI_O11 Vision Compact Tempered Glass ATX Mid-Tower Computer Case_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 73.99
                },
                new Parts
                {
                    PartsID = 106,
                    PartGroup = "Case",
                    PartName = "O11D EVO RGB Tempered Glass ATX Mid-Tower Computer Case",
                    PartBrand = "Lain Li",
                    PartAmount = 140,
                    ImgName = "~/image/Case/Case_LianLI_O11D EVO RGB Tempered Glass ATX Mid-Tower Computer Case_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 159.99
                },
                new Parts
                {
                    PartsID = 107,
                    PartGroup = "Case",
                    PartName = "Vector V100 RGB Tempered Glass ATX Mid-Tower Computer Case",
                    PartBrand = "Lain Li",
                    PartAmount = 167,
                    ImgName = "~/image/Case/Case_LianLI_Vector V100 RGB Tempered Glass ATX Mid-Tower Computer Case_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 79.99
                },
                new Parts
                {
                    PartsID = 108,
                    PartGroup = "Case",
                    PartName = "XR Tempered Glass ATX Mid-Tower Computer Case",
                    PartBrand = "Montech",
                    PartAmount = 123,
                    ImgName = "~/image/Case/Case_Montech_XR Tempered Glass ATX Mid-Tower Computer Case_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 79.99
                },
                new Parts
                {
                    PartsID = 109,
                    PartGroup = "Case",
                    PartName = "MPG VIXTA 300R PZ Tempered Glass ATX Mid-Tower Case",
                    PartBrand = "MSI",
                    PartAmount = 145,
                    ImgName = "~/image/Case/Case_MSI _MPG VIXTA 300R PZ Tempered Glass ATX Mid-Tower Case_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 109.99
                },
                new Parts
                {
                    PartsID = 110,
                    PartGroup = "Case",
                    PartName = "H6 Compact Dual-Chamber Tempered Glass ATX Mid-Tower PC Case",
                    PartBrand = "NZXT",
                    PartAmount = 122,
                    ImgName = "~/image/Case/Case_NZXT_H6 Compact Dual-Chamber Tempered Glass ATX Mid-Tower PC Case_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 179.99
                },
                new Parts
                {
                    PartsID = 111,
                    PartGroup = "Case",
                    PartName = "Pro Max Mini PC Case",
                    PartBrand = "Pironman",
                    PartAmount = 123,
                    ImgName = "~/image/Case/Case_Pironman_Pro Max Mini PC Case_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 145.99
                },
                new Parts
                {
                    PartsID = 112,
                    PartGroup = "Case",
                    PartName = "Pironman 5 Mini PC Case for Raspberry Pi 5",
                    PartBrand = "SunFounder",
                    PartAmount = 200,
                    ImgName = "~/image/Case/Case_SunFounder_Pironman 5 Mini PC Case for Raspberry Pi 5_Gray.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 145.99
                },
                new Parts
                {
                    PartsID = 113,
                    PartGroup = "Case",
                    PartName = "Pironman 5-MAX Dual NVMe M.2 SSD PCIe PC Case for Raspberry Pi 5",
                    PartBrand = "SunFounder",
                    PartAmount = 200,
                    ImgName = "~/image/Case/Case_SunFounder_Pironman 5-MAX Dual NVMe M.2 SSD PCIe PC Case for Raspberry Pi 5_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 94.99
                },
                new Parts
                {
                    PartsID = 114,
                    PartGroup = "Case",
                    PartName = "Pironman 5-MAX Dual NVMe M.2 SSD PCIe PC Case for Raspberry Pi 5",
                    PartBrand = "Thermaltake",
                    PartAmount = 200,
                    ImgName = "~/image/Case/Case_SunFounder_Pironman 5-MAX Dual NVMe M.2 SSD PCIe PC Case for Raspberry Pi 5_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 94.99
                },
                new Parts
                {
                    PartsID = 115,
                    PartGroup = "Case",
                    PartName = "View 380 ARGB Tempered Glass ATX Mid-Tower Case",
                    PartBrand = "Thermaltake",
                    PartAmount = 200,
                    ImgName = "~/image/Case/Case_Thermaltake_View 380 ARGB Tempered Glass ATX Mid-Tower Case_Bubble Pink.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 79.99
                },
                new Parts
                {
                    PartsID = 201,
                    PartGroup = "CPU",
                    PartName = "Ryzen 5 5600X3D Vermeer AM4 3.3GHz 6-Core Boxed Processor",
                    PartBrand = "AMD",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_AMD_Ryzen 5 5600X3D Vermeer AM4 3.3GHz 6-Core Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 179.99
                },
                new Parts
                {
                    PartsID = 202,
                    PartGroup = "CPU",
                    PartName = "Ryzen 5 7600X3D Raphael AM5 4.1GHz 6-Core Boxed Processor",
                    PartBrand = "AMD",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_AMD_Ryzen 5 7600X3D Raphael AM5 4.1GHz 6-Core Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 199.99
                },
                new Parts
                {
                    PartsID = 203,
                    PartGroup = "CPU",
                    PartName = "Ryzen 7 5800X3D Vermeer AM4 3.40GHz 8-Core Boxed Processor",
                    PartBrand = "AMD",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_AMD_Ryzen 7 5800X3D Vermeer AM4 3.40GHz 8-Core Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 279.99
                },
                new Parts
                {
                    PartsID = 204,
                    PartGroup = "CPU",
                    PartName = "Ryzen 7 7800X3D Raphael AM5 4.2GHz 8-Core Boxed Processor",
                    PartBrand = "AMD",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_AMD_Ryzen 7 7800X3D Raphael AM5 4.2GHz 8-Core Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 319.99
                },
                new Parts
                {
                    PartsID = 205,
                    PartGroup = "CPU",
                    PartName = "Ryzen 7 9800X3D Granite Ridge AM5 4.70GHz 8-Core Boxed Processor",
                    PartBrand = "AMD",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_AMD_Ryzen 7 9800X3D Granite Ridge AM5 4.70GHz 8-Core Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 379.99
                },
                new Parts
                {
                    PartsID = 206,
                    PartGroup = "CPU",
                    PartName = "Ryzen 7 9850X3D Granite Ridge AM5 4.70GHz 8-Core Boxed Processor",
                    PartBrand = "AMD",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_AMD_Ryzen 7 9850X3D Granite Ridge AM5 4.70GHz 8-Core Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 399.99
                },
                new Parts
                {
                    PartsID = 207,
                    PartGroup = "CPU",
                    PartName = "i9-14900K Raptor Lake-S Refresh 3.2GHz Twenty Four-Core LGA 1700 Boxed Processor",
                    PartBrand = "Intel",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_Intel Core_i9-14900K Raptor Lake-S Refresh 3.2GHz Twenty Four-Core LGA 1700 Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 349.99
                },
                new Parts
                {
                    PartsID = 208,
                    PartGroup = "CPU",
                    PartName = "Ultra 5 250K Plus Arrow Lake 4.2GHz Eighteen-Core LGA 1851 Boxed Processor",
                    PartBrand = "Intel",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_Intel Core_Ultra 5 250K Plus Arrow Lake 4.2GHz Eighteen-Core LGA 1851 Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 179.99
                },
                new Parts
                {
                    PartsID = 209,
                    PartGroup = "CPU",
                    PartName = "Ultra 7 270K Plus Arrow Lake 3.7GHz Twenty Four-Core LGA 1851 Boxed Processor",
                    PartBrand = "Intel",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_Intel Core_Ultra 7 270K Plus Arrow Lake 3.7GHz Twenty Four-Core LGA 1851 Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 269.99
                },
                new Parts
                {
                    PartsID = 210,
                    PartGroup = "CPU",
                    PartName = "Ultra 9 285K Arrow Lake Twenty Four-Core LGA 1851 Boxed Processor",
                    PartBrand = "Intel",
                    PartAmount = 200,
                    ImgName = "~/image/CPU/CPU_Intel Core_Ultra 9 285K Arrow Lake Twenty Four-Core LGA 1851 Boxed Processor.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 399.99
                },
                new Parts
                {
                    PartsID = 501,
                    PartGroup = "CPUCOOLER",
                    PartName = "Liquid Freezer III Pro 360mm All in One Liquid CPU Cooling Kit",
                    PartBrand = "ARCTIC",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_ARCTIC_Liquid Freezer III Pro 360mm All in One Liquid CPU Cooling Kit_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 119.99
                },
                new Parts
                {
                    PartsID = 502,
                    PartGroup = "CPUCOOLER",
                    PartName = "PURE ROCK PRO 3 CPU Air Cooler",
                    PartBrand = "be quiet",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_be quiet_PURE ROCK PRO 3 CPU Air Cooler - Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 39.99
                },
                new Parts
                {
                    PartsID = 503,
                    PartGroup = "CPUCOOLER",
                    PartName = "NH-D15 G2 Dual Tower CPU Cooler",
                    PartBrand = "Noctua",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_Noctua_NH-D15 G2 Dual Tower CPU Cooler.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 169.99
                },
                new Parts
                {
                    PartsID = 504,
                    PartGroup = "CPUCOOLER",
                    PartName = "D15 G2 chromax.black CPU Air Cooler",
                    PartBrand = "Noctua",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_NoctuaNH_D15 G2 chromax.black CPU Air Cooler_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 179.99
                },
                new Parts
                {
                    PartsID = 505,
                    PartGroup = "CPUCOOLER",
                    PartName = "Peerless Assassin 120 Digital CPU Air Cooler",
                    PartBrand = "Thermalright",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_Thermalright_Peerless Assassin 120 Digital CPU Air Cooler_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 69.99
                },
                new Parts
                {
                    PartsID = 506,
                    PartGroup = "CPUCOOLER",
                    PartName = "Peerless Assassin 120 SE ARGB CPU Air Cooler",
                    PartBrand = "Thermalright",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_Thermalright_Peerless Assassin 120 SE ARGB CPU Air Cooler.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 54.99
                },
                new Parts
                {
                    PartsID = 507,
                    PartGroup = "CPUCOOLER",
                    PartName = "Peerless Assassin 140 CPU Air Cooler_Black",
                    PartBrand = "Thermalright",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_Thermalright_Peerless Assassin 140 CPU Air Cooler_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 59.99
                },
                new Parts
                {
                    PartsID = 508,
                    PartGroup = "CPUCOOLER",
                    PartName = "Phantom Spirit 120 EVO CPU Cooler_Black",
                    PartBrand = "Thermalright",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_Thermalright_Phantom Spirit 120 EVO CPU Cooler_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 69.99
                },
                new Parts 
                {
                    PartsID = 509,
                    PartGroup = "CPUCOOLER",
                    PartName = "Phantom Spirit 120 SE ARGB CPU Air Cooler",
                    PartBrand = "Thermalright",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_Thermalright_Phantom Spirit 120 SE ARGB CPU Air Cooler.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 59.99
                },
                new Parts
                {
                    PartsID = 510,
                    PartGroup = "CPUCOOLER",
                    PartName = "UX200 SE CPU Cooler",
                    PartBrand = "Thermaltake",
                    PartAmount = 200,
                    ImgName = "~/image/CPU_Cooler/CPUCOOLER_Thermaltake_UX200 SE CPU Cooler.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 29.99
                },
                new Parts
                {
                    PartsID = 301,
                    PartGroup = "GPU",
                    PartName = "Radeon RX 9070 XT Reaper Triple Fan 16GB GDDR6 PCIe 5.0 Graphics Card",
                    PartBrand = "AMD",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_AMD_Radeon RX 9070 XT Reaper Triple Fan 16GB GDDR6 PCIe 5.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 1249.99
                },
                new Parts
                {
                    PartsID = 302,
                    PartGroup = "GPU",
                    PartName = "Radeon RX 9070 XT Sakura Atlantis Overclocked Triple Fan 16GB GDDR6 PCIe 5.0 Graphics Card",
                    PartBrand = "AMD",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_AMD_Radeon RX 9070 XT Sakura Atlantis Overclocked Triple Fan 16GB GDDR6 PCIe 5.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 999.99
                },
                new Parts
                {
                    PartsID = 303,
                    PartGroup = "GPU",
                    PartName = "Intel Arc B580 Challenger Overclocked Dual Fan 12GB GDDR6 PCIe 4.0 Graphics Card",
                    PartBrand = "ASRock",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_ASRock_Intel Arc B580 Challenger Overclocked Dual Fan 12GB GDDR6 PCIe 4.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 359.99
                },
                new Parts
                {
                    PartsID = 304,
                    PartGroup = "GPU",
                    PartName = "NVIDIA GeForce RTX 5070 Ti PRIME Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card",
                    PartBrand = "ASUS",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_ASUS_NVIDIA GeForce RTX 5070 Ti PRIME Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 1549.99
                },
                new Parts
                {
                    PartsID = 305,
                    PartGroup = "GPU",
                    PartName = "NVIDIA GeForce RTX 5090 ROG Astral Overclocked Triple Fan 32GB GDDR7 PCIe 5.0 Graphics Card",
                    PartBrand = "ASUS",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_ASUS_NVIDIA GeForce RTX 5090 ROG Astral Overclocked Triple Fan 32GB GDDR7 PCIe 5.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false
                },
                new Parts
                {
                    PartsID = 306,
                    PartGroup = "GPU",
                    PartName = "GeForce RTX 5070 Ti EAGLE ICE SFF Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card",
                    PartBrand = "Nvidia",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_NVIDIA_GeForce RTX 5070 Ti EAGLE ICE SFF Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 1599.99
                },
                new Parts
                {
                    PartsID = 307,
                    PartGroup = "GPU",
                    PartName = "GeForce RTX 5080 GAMING Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card",
                    PartBrand = "Nvidia",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_NVIDIA_GeForce RTX 5080 GAMING Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 2349.99
                },
                new Parts
                {
                    PartsID = 308,
                    PartGroup = "GPU",
                    PartName = "GeForce RTX 5080 WINDFORCE SFF Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card",
                    PartBrand = "Nvidia",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_NVIDIA_GeForce RTX 5080 WINDFORCE SFF Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 2179.99
                },
                new Parts
                {
                    PartsID = 309,
                    PartGroup = "GPU",
                    PartName = "NVIDIA GeForce RTX 5070 Ti Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card",
                    PartBrand = "PNY",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_PNY_NVIDIA GeForce RTX 5070 Ti Overclocked Triple Fan 16GB GDDR7 PCIe 5.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 1369.99
                },
                new Parts
                {
                    PartsID = 310,
                    PartGroup = "GPU",
                    PartName = "AMD Radeon RX 9070 XT Hellhound Reva Overclocked Triple Fan 16GB GDDR6 PCIe 5.0 Graphics Card",
                    PartBrand = "PoweColor",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_PowerColor_AMD Radeon RX 9070 XT Hellhound Reva Overclocked Triple Fan 16GB GDDR6 PCIe 5.0 Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 1329.99
                },
                new Parts
                {
                    PartsID = 311,
                    PartGroup = "GPU",
                    PartName = "NVIDIA GeForce RTX 3060 Twin Edge Dual-Fan Graphics Card",
                    PartBrand = "Zotac",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_Zotac_NVIDIA GeForce RTX 3060 Twin Edge Dual-Fan Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 399.99
                },
                new Parts
                {
                    PartsID = 312,
                    PartGroup = "GPU",
                    PartName = "NVIDIA GeForce RTX 5060 GAMING AMP CORE Dual-Fan Graphics Card",
                    PartBrand = "Zotac",
                    PartAmount = 200,
                    ImgName = "~/image/GPU/GPU_Zotac_NVIDIA GeForce RTX 5060 GAMING AMP CORE Dual-Fan Graphics Card.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 469.99
                },
                new Parts
                {
                    PartsID = 401,
                    PartGroup = "MotherBoard",
                    PartName = "B650I Lightning WiFi AMD AM5 Mini-ITX Motherboard",
                    PartBrand = "ASRock",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_ASRock_B650I Lightning WiFi AMD AM5 Mini-ITX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 199.99
                },
                new Parts
                {
                    PartsID = 402,
                    PartGroup = "MotherBoard",
                    PartName = "X870E Taichi White AMD AM5 eATX Motherboard",
                    PartBrand = "ASRock",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_ASRock_X870E Taichi White AMD AM5 eATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 439.99
                },
                new Parts
                {
                    PartsID = 403,
                    PartGroup = "MotherBoard",
                    PartName = "X870E-E ROG Strix Gaming R2USBC WiFi AMD AM5 ATX Motherboard",
                    PartBrand = "ASUS",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_ASUS_X870E-E ROG Strix Gaming R2USBC WiFi AMD AM5 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 479.99
                },
                new Parts
                {
                    PartsID = 404,
                    PartGroup = "MotherBoard",
                    PartName = "X870-PRO TUF GAMING WIFI7 W NEO AMD AM5 ATX Motherboard",
                    PartBrand = "ASUS",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_ASUS_X870-PRO TUF GAMING WIFI7 W NEO AMD AM5 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false
                },
                new Parts
                {
                    PartsID = 405,
                    PartGroup = "MotherBoard",
                    PartName = "Z890-Creator ProArt WiFi Intel LGA 1851 ATX Motherboard",
                    PartBrand = "ASUS",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_ASUS_Z890-Creator ProArt WiFi Intel LGA 1851 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 489.99
                },
                new Parts
                {
                    PartsID = 406,
                    PartGroup = "MotherBoard",
                    PartName = "B850 Gaming X WiFi6E AMD AM5 ATX Motherboard",
                    PartBrand = "Gigabyte",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_Gigabyte_B850 Gaming X WiFi6E AMD AM5 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 209.99
                },
                new Parts
                {
                    PartsID = 407,
                    PartGroup = "MotherBoard",
                    PartName = "X870E AERO X3D WOOD AMD AM5 ATX Motherboard",
                    PartBrand = "Gigabyte",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_Gigabyte_X870E AERO X3D WOOD AMD AM5 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 448.99
                },
                new Parts
                {
                    PartsID = 408,
                    PartGroup = "MotherBoard",
                    PartName = "Z890 EAGLE WIFI7 PLUS Intel LGA 1851 ATX Motherboard",
                    PartBrand = "Gigabyte",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_Gigabyte_Z890 EAGLE WIFI7 PLUS Intel LGA 1851 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 239.99
                },
                new Parts
                {
                    PartsID = 409,
                    PartGroup = "MotherBoard",
                    PartName = "B550 GAMING WIFI6E AMD AM4 ATX Motherboard",
                    PartBrand = "MSI",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_MSI_B550 GAMING WIFI6E AMD AM4 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 98.99
                },
                new Parts
                {
                    PartsID = 410,
                    PartGroup = "MotherBoard",
                    PartName = "B850 GAMING PRO WIFI6E AMD AM5 ATX Motherboard",
                    PartBrand = "MSI",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_MSI_B850 GAMING PRO WIFI6E AMD AM5 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 189.99
                },
                new Parts
                {
                    PartsID = 411,
                    PartGroup = "MotherBoard",
                    PartName = "X870E MPG CARBON MAX WIFI AMD AM5 ATX Motherboard",
                    PartBrand = "MSI",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_MSI_X870E MPG CARBON MAX WIFI AMD AM5 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 499.99
                },
                new Parts
                {
                    PartsID = 412,
                    PartGroup = "MotherBoard",
                    PartName = "X870E-P PRO WIFI AMD AM5 ATX Motherboard",
                    PartBrand = "MSI",
                    PartAmount = 200,
                    ImgName = "~/image/MotherBoard/MotherBoard_MSI_X870E-P PRO WIFI AMD AM5 ATX Motherboard.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 249.99
                },
                new Parts
                {
                    PartsID = 901,
                    PartGroup = "OS",
                    PartName = "Arch Linux",
                    PartBrand = "Linux",
                    PartAmount = 200,
                    ImgName = "~/image/OS/OS_Arch_Linux.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 100.00
                },
                new Parts
                {
                    PartsID = 902,
                    PartGroup = "OS",
                    PartName = "Debian Linux",
                    PartBrand = "Linux",
                    PartAmount = 200,
                    ImgName = "~/image/OS/OS_Debian_Linux.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 50.00
                },
                new Parts
                {
                    PartsID = 903,
                    PartGroup = "OS",
                    PartName = "Mint Linux",
                    PartBrand = "Linux",
                    PartAmount = 200,
                    ImgName = "~/image/OS/OS_Mint_Linux.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 40.00
                },
                new Parts
                {
                    PartsID = 904,
                    PartGroup = "OS",
                    PartName = "Ubuntu Linux",
                    PartBrand = "Linux",
                    PartAmount = 200,
                    ImgName = "~/image/OS/OS_Mint_Linux.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 50.00
                },
                new Parts
                {
                    PartsID = 905,
                    PartGroup = "OS",
                    PartName = "Window 11 Home",
                    PartBrand = "Windows",
                    PartAmount = 200,
                    ImgName = "~/image/OS/OS_Window 11_Home.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 139.00
                },
                new Parts
                {
                    PartsID = 906,
                    PartGroup = "OS",
                    PartName = "Window 11 Pro",
                    PartBrand = "Windows",
                    PartAmount = 200,
                    ImgName = "~/image/OS/OS_Window 11_Pro.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 199.99
                },
                new Parts
                {
                    PartsID = 601,
                    PartGroup = "PowerSupply",
                    PartName = "PRO-850G 850 Watt 80 Plus Gold ATX Non-Modular Power Supply - ATX 3.1 Compatible",
                    PartBrand = "ASRock",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_ASRock_PRO-850G 850 Watt 80 Plus Gold ATX Non-Modular Power Supply - ATX 3.1 Compatible.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 64.99
                },
                new Parts
                {
                    PartsID = 602,
                    PartGroup = "PowerSupply",
                    PartName = "TUF Gaming 1000 Watt 80 Plus Gold ATX Fully Modular Power Supply - ATX 3.0 Compatible",
                    PartBrand = "ASUS",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_ASUS_TUF Gaming 1000 Watt 80 Plus Gold ATX Fully Modular Power Supply - ATX 3.0 Compatible.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 179.99
                },
                new Parts
                {
                    PartsID = 603,
                    PartGroup = "PowerSupply",
                    PartName = "RM1000x 1000 Watt Cybenetics Gold ATX Fully Modular Power Supply - ATX 3.1 Compatible",
                    PartBrand = "Corsair",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_Corsair_RM1000x 1000 Watt Cybenetics Gold ATX Fully Modular Power Supply - ATX 3.1 Compatible.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 169.99
                },
                new Parts
                {
                    PartsID = 604,
                    PartGroup = "PowerSupply",
                    PartName = "RM850e 850 Watt Cybenetics Platinum ATX Fully Modular Power Supply - ATX 3.1 Compatible (Black)",
                    PartBrand = "Corsair",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_Corsair_RM850e 850 Watt Cybenetics Platinum ATX Fully Modular Power Supply - ATX 3.1 Compatible (Black).jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 109.99
                },
                new Parts
                {
                    PartsID = 605,
                    PartGroup = "PowerSupply",
                    PartName = "RMe Series RM750e 750 Watt Cybenetics Gold ATX Fully Modular Power Supply - ATX 3.1 Compatible",
                    PartBrand = "Corsair",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_Corsair_RMe Series RM750e 750 Watt Cybenetics Gold ATX Fully Modular Power Supply - ATX 3.1 Compatible.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 89.99
                },
                new Parts
                {
                    PartsID = 606,
                    PartGroup = "PowerSupply",
                    PartName = "RS1000W with Hub 1000 Watt 80 Plus Gold ATX Fully Modular Power Supply (White) - ATX 3.1 Compatible",
                    PartBrand = "Lian Li",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_LianLI_RS1000W with Hub 1000 Watt 80 Plus Gold ATX Fully Modular Power Supply (White) - ATX 3.1 Compatible.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 139.99
                },
                new Parts
                {
                    PartsID = 607,
                    PartGroup = "PowerSupply",
                    PartName = "SP750 V2 Gold 750 Watt 80 Plus Gold SFX Fully Modular Power Supply - ATX 3.1 Compatible (Black)",
                    PartBrand = "Lian Li",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_LianLI_SP750 V2 Gold 750 Watt 80 Plus Gold SFX Fully Modular Power Supply - ATX 3.1 Compatible (Black).jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 89.99
                },
                new Parts
                {
                    PartsID = 608,
                    PartGroup = "PowerSupply",
                    PartName = "SP850 V2 Gold 850 Watt 80 Plus Gold SFX Fully Modular Power Supply - ATX 3.1 Compatible (Black)",
                    PartBrand = "Lian Li",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_LianLI_SP850 V2 Gold 850 Watt 80 Plus Gold SFX Fully Modular Power Supply - ATX 3.1 Compatible (Black).jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 144.00
                },
                new Parts
                {
                    PartsID = 609,
                    PartGroup = "PowerSupply",
                    PartName = "CENTURY II 850 Watt 80 Plus Gold ATX Fully Modular Power Supply - ATX 3.1 Compatible",
                    PartBrand = "Montech",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_Montech_CENTURY II 850 Watt 80 Plus Gold ATX Fully Modular Power Supply - ATX 3.1 Compatible.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 72.90
                },
                new Parts
                {
                    PartsID = 610,
                    PartGroup = "PowerSupply",
                    PartName = "MAG A850GL PCIE5 850 Watt 80 Plus Gold ATX Fully Modular Power Supply - ATX 3.1 Compatible",
                    PartBrand = "MSI",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_MSI_MAG A850GL PCIE5 850 Watt 80 Plus Gold ATX Fully Modular Power Supply - ATX 3.1 Compatible.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 99.99
                },
                new Parts
                {
                    PartsID = 611,
                    PartGroup = "PowerSupply",
                    PartName = "Smart Series 600 Watt 80 Plus ATX Non-Modular Power Supply",
                    PartBrand = "Thermaltake",
                    PartAmount = 200,
                    ImgName = "~/image/Power_Supply/PowerSupply_Thermaltake_Smart Series 600 Watt 80 Plus ATX Non-Modular Power Supply.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 42.99
                },
                new Parts
                {
                    PartsID = 701,
                    PartGroup = "RAM",
                    PartName = "VENGEANCE RGB 32GB (2 x 16GB) DDR5-6000 PC5-48000 CL36 Dual Channel Desktop Memory Kit CMH32GX5M2M6000Z36_Black",
                    PartBrand = "Corsair",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_Corsair_VENGEANCE RGB 32GB (2 x 16GB) DDR5-6000 PC5-48000 CL36 Dual Channel Desktop Memory Kit CMH32GX5M2M6000Z36_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 579.99
                },
                new Parts
                {
                    PartsID = 702,
                    PartGroup = "RAM",
                    PartName = "Vengeance RGB 64GB (2 x 32GB) DDR5-5600 PC5-44800 CL40 Dual Channel Desktop Memory Kit CMH64GX5M2D5600Z40_Black",
                    PartBrand = "Corsair",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_Corsair_Vengeance RGB 64GB (2 x 32GB) DDR5-5600 PC5-44800 CL40 Dual Channel Desktop Memory Kit CMH64GX5M2D5600Z40_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 1029.99
                },
                new Parts
                {
                    PartsID = 703,
                    PartGroup = "RAM",
                    PartName = "VENGEANCE RGB 64GB (2 x 32GB) DDR5-6000 PC5-48000 CL30 Dual Channel Desktop Memory Kit CMH64GX5M2M6000Z30_Gray",
                    PartBrand = "Corsair",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_Corsair_VENGEANCE RGB 64GB (2 x 32GB) DDR5-6000 PC5-48000 CL30 Dual Channel Desktop Memory Kit CMH64GX5M2M6000Z30_Gray.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 1499.99
                },
                new Parts
                {
                    PartsID = 704,
                    PartGroup = "RAM",
                    PartName = "Pro 64GB (2 x 32GB) DDR4-3200 PC4-25600 CL22 Dual Channel Desktop Memory Kit CP2K32G4DFRA32A_Black",
                    PartBrand = "Crucial",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_Crucial_Pro 64GB (2 x 32GB) DDR4-3200 PC4-25600 CL22 Dual Channel Desktop Memory Kit CP2K32G4DFRA32A_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 629.99
                },
                new Parts
                {
                    PartsID = 705,
                    PartGroup = "RAM",
                    PartName = "Pro Overclocking 32GB (2 x 16GB) DDR5-6000 PC5-48000 CL36 Dual Channel Desktop Memory Kit CP2K16G60C36U5W_White",
                    PartBrand = "Crucial",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_Crucial_Pro Overclocking 32GB (2 x 16GB) DDR5-6000 PC5-48000 CL36 Dual Channel Desktop Memory Kit CP2K16G60C36U5W_White.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 439.99
                },
                new Parts
                {
                    PartsID = 706,
                    PartGroup = "RAM",
                    PartName = "Flare X5 16GB (1 x 16GB) DDR5-6000 PC5-48000 CL36 Single Channel Desktop Memory Module F5-6000J3636F16GX1-FX5_Black",
                    PartBrand = "G.Skill",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_G.Skill_Flare X5 16GB (1 x 16GB) DDR5-6000 PC5-48000 CL36 Single Channel Desktop Memory Module F5-6000J3636F16GX1-FX5_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 249.99
                },
                new Parts
                {
                    PartsID = 708,
                    PartGroup = "RAM",
                    PartName = "Trident Z5 Neo RGB 32GB (2 x 16GB) DDR5-6400 PC5-51200 CL32 Dual Channel Desktop Memory Kit F5-6400J3239G16GX2-TZ5NR_Black",
                    PartBrand = "G.Skill",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_G.Skill_Trident Z5 Neo RGB 32GB (2 x 16GB) DDR5-6400 PC5-51200 CL32 Dual Channel Desktop Memory Kit F5-6400J3239G16GX2-TZ5NR_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 549.99
                },
                new Parts
                {
                    PartsID = 709,
                    PartGroup = "RAM",
                    PartName = "Viper Steel 64GB (2 x 32GB) DDR4-3200 PC4-25600 CL16 Dual Channel Desktop Memory Kit PVS464G320C6K_Black",
                    PartBrand = "Patriot",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_Patriot_Viper Steel 64GB (2 x 32GB) DDR4-3200 PC4-25600 CL16 Dual Channel Desktop Memory Kit PVS464G320C6K_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 689.99
                },
                new Parts
                {
                    PartsID = 710,
                    PartGroup = "RAM",
                    PartName = "64GB (2 x 32GB) DDR4-3200 PC4-25600 CL22 Dual Channel Laptop Memory Kit MN64GK2D43200-TB_Black",
                    PartBrand = "PNY",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_PNY_64GB (2 x 32GB) DDR4-3200 PC4-25600 CL22 Dual Channel Laptop Memory Kit MN64GK2D43200-TB_Black.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 449.99
                },
                new Parts
                {
                    PartsID = 711,
                    PartGroup = "RAM",
                    PartName = "T-FORCE DELTA RGB 32GB (2 x 16GB) DDR5-6000 PC5-48000 CL30 Dual Channel Desktop Memory Kit FF4D532G6000HC_White",
                    PartBrand = "TeamGroup",
                    PartAmount = 200,
                    ImgName = "~/image/RAM/RAM_TeamGroup_T-FORCE DELTA RGB 32GB (2 x 16GB) DDR5-6000 PC5-48000 CL30 Dual Channel Desktop Memory Kit FF4D532G6000HC_White.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 639.99
                },
                new Parts
                {
                    PartsID = 801,
                    PartGroup = "Storage",
                    PartName = "P310 4TB SSD 3D NAND NAND PCIe Gen 4 x4 NVMe M.2 Internal Solid State Drive",
                    PartBrand = "Crucial",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_Crucial_P310 4TB SSD 3D NAND NAND PCIe Gen 4 x4 NVMe M.2 Internal Solid State Drive.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 489.99
                },
                new Parts
                {
                    PartsID = 802,
                    PartGroup = "Storage",
                    PartName = "P510 1TB SSD G9 TLC NAND PCIe Gen 5 x4 NVMe M.2 2280 Internal Solid State Drive",
                    PartBrand = "Crucial",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_Crucial_P510 1TB SSD G9 TLC NAND PCIe Gen 5 x4 NVMe M.2 2280 Internal Solid State Drive.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 249.99
                },
                new Parts
                {
                    PartsID = 803,
                    PartGroup = "Storage",
                    PartName = "P510 2TB SSD G9 TLC NAND PCIe Gen 5 x4 NVMe M.2 2280 Internal Solid State Drive",
                    PartBrand = "Crucial",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_Crucial_P510 2TB SSD G9 TLC NAND PCIe Gen 5 x4 NVMe M.2 2280 Internal Solid State Drive.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 349.99
                },
                new Parts
                {
                    PartsID = 804,
                    PartGroup = "Storage",
                    PartName = "TN320 1TB SSD NVMe PCIe Gen 3.0x4 M.2 2280 3D NAND TLC Internal Solid State Drive",
                    PartBrand = "Inland",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_Inland_TN320 1TB SSD NVMe PCIe Gen 3.0x4 M.2 2280 3D NAND TLC Internal Solid State Drive.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 169.99
                },
                new Parts
                {
                    PartsID = 805,
                    PartGroup = "Storage",
                    PartName = "SPATIUM M450 1TB SSD 3D NAND PCIe Gen 4 x4 NVMe M.2 2280 Internal Solid State Drive",
                    PartBrand = "MSI",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_MSI_SPATIUM M450 1TB SSD 3D NAND PCIe Gen 4 x4 NVMe M.2 2280 Internal Solid State Drive.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 189.99
                },
                new Parts
                {
                    PartsID = 806,
                    PartGroup = "Storage",
                    PartName = "SPATIUM M560 1TB SSD 3D NAND PCIe Gen 5 x4 NVMe M.2 Internal Solid State Drive",
                    PartBrand = "MSI",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_MSI_SPATIUM M560 1TB SSD 3D NAND PCIe Gen 5 x4 NVMe M.2 Internal Solid State Drive.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 199.99
                },
                new Parts
                {
                    PartsID = 807,
                    PartGroup = "Storage",
                    PartName = "9100 PRO 2TB Samsung V NAND TLC NAND (V8) PCIe Gen 5 x4 and PCIe Gen 5 x4 NVMe M.2 Internal SSD",
                    PartBrand = "Samsung",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_Samsung_9100 PRO 2TB Samsung V NAND TLC NAND (V8) PCIe Gen 5 x4 and PCIe Gen 5 x4 NVMe M.2 Internal SSD.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 349.99
                },
                new Parts
                {
                    PartsID = 808,
                    PartGroup = "Storage",
                    PartName = "990 1TB Samsung V NAND PCIe Gen 4 x4 NVMe M.2 Internal SSD",
                    PartBrand = "Samsung",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_Samsung_990 1TB Samsung V NAND PCIe Gen 4 x4 NVMe M.2 Internal SSD.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 179.99
                },
                new Parts
                {
                    PartsID = 809,
                    PartGroup = "Storage",
                    PartName = "990 PRO 2TB Samsung V NAND 3-bit MLC PCIe Gen 4 x4 NVMe M.2 Internal SSD",
                    PartBrand = "Samsung",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_Samsung_990 PRO 2TB Samsung V NAND 3-bit MLC PCIe Gen 4 x4 NVMe M.2 Internal SSD.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 409.99
                },
                new Parts
                {
                    PartsID = 810,
                    PartGroup = "Storage",
                    PartName = "T-FORCE G50 512GB 3D NAND PCIe Gen 4 x4 NVMe M.2 Internal SSD",
                    PartBrand = "TeamGroup",
                    PartAmount = 200,
                    ImgName = "~/image/Storage/SSD_TeamGroup_T-FORCE G50 512GB 3D NAND PCIe Gen 4 x4 NVMe M.2 Internal SSD.jpg",
                    IsInCart = false,
                    IsInWishList = false,
                    PartCost = 99.99
                }
            );
        }
    }
}
